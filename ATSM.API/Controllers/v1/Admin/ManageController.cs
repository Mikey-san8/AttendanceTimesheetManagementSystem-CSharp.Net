using ATSM.Application.DTOs.Admin;
using ATSM.Application.Parameters;
using ATSM.Domain.Entities;
using ATSM.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ATSM.API.Controllers.v1.Admin
{
    [ApiController]
    [Route("admin/[controller]")]
    [Authorize(Roles = "Admin,Manager")]
    public class ManageController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<Guid>> roleManager, ApplicationDbContext context) : ControllerBase
    {
        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;
            return Guid.Parse(userIdClaim ?? throw new UnauthorizedAccessException());
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsers([FromQuery] FilterParam param)
        {
            var currentUserId = GetCurrentUserId();

            var adminUserIds = (await userManager.GetUsersInRoleAsync("Admin"))
                .Select(u => u.Id)
                .ToList();

            var query = userManager.Users
                .Where(u => u.Id != currentUserId && !adminUserIds.Contains(u.Id));

            if (!string.IsNullOrWhiteSpace(param.SearchTerm))
            {
                query = query.Where(u => u.Email!.Contains(param.SearchTerm) ||
                                         u.FirstName.Contains(param.SearchTerm) ||
                                         u.LastName.Contains(param.SearchTerm) ||
                                         (u.FirstName + " " + u.LastName).Contains(param.SearchTerm));
            }

            if (!string.IsNullOrEmpty(param.SortColumn))
            {
                query = param.SortColumn.ToLower() switch
                {
                    "email" => param.SortDirection == "asc"
                        ? query.OrderBy(u => u.Email)
                        : query.OrderByDescending(u => u.Email),
                    "firstname" => param.SortDirection == "asc"
                        ? query.OrderBy(u => u.FirstName)
                        : query.OrderByDescending(u => u.FirstName),
                    "lastname" => param.SortDirection == "asc"
                        ? query.OrderBy(u => u.LastName)
                        : query.OrderByDescending(u => u.LastName),
                    "createdat" => param.SortDirection == "asc"
                        ? query.OrderBy(u => u.CreatedAt)
                        : query.OrderByDescending(u => u.CreatedAt),
                    "role" => param.SortDirection == "asc"
                        ? query.OrderBy(u => context.UserRoles
                            .Where(ur => ur.UserId == u.Id)
                            .Join(context.Roles, ur => ur.RoleId, r => r.Id, (_, r) => r.Name)
                            .FirstOrDefault() ?? "")
                        : query.OrderByDescending(u => context.UserRoles
                            .Where(ur => ur.UserId == u.Id)
                            .Join(context.Roles, ur => ur.RoleId, r => r.Id, (_, r) => r.Name)
                            .FirstOrDefault() ?? ""),
                    "isactive" => param.SortDirection == "asc"
                        ? query.OrderBy(u => u.IsActive)
                        : query.OrderByDescending(u => u.IsActive),
                    _ => query.OrderBy(u => u.Email)
                };
            }
            else
            {
                query = query.OrderBy(u => u.Email);
            }

            var totalCount = await query.CountAsync();
            var users = await query
                .Skip(param.Skip)
                .Take(param.Take)
                .ToListAsync();

            var userDtos = new List<UserDto>();
            foreach (var user in users)
            {
                var roles = await userManager.GetRolesAsync(user);
                userDtos.Add(new UserDto
                {
                    Id = user.Id.ToString(),
                    Email = user.Email!,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    IsActive = user.IsActive,
                    Roles = [.. roles],
                    CreatedAt = user.CreatedAt,
                });
            }

            return Ok(new { totalCount, items = userDtos });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUserById(Guid id)
        {
            var user = await userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound();

            var roles = await userManager.GetRolesAsync(user);
            return Ok(new UserDto
            {
                Id = user.Id.ToString(),
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName,
                IsActive = user.IsActive,
                Roles = [.. roles]
            });
        }

        [HttpPut("deactivate/{id}")]
        public async Task<IActionResult> DeactivateUser(Guid id)
        {
            var user = await userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound();

            user.IsActive = false;
            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            // Invalidate the user's security stamp (optional)
            await userManager.UpdateSecurityStampAsync(user);
            return Ok();
        }

        [HttpPut("activate/{id}")]
        public async Task<IActionResult> ActivateUser(Guid id)
        {
            var user = await userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound();

            user.IsActive = true;
            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok();
        }

        [HttpGet("roles")]
        public async Task<ActionResult<IEnumerable<string>>> GetAllRoles()
        {
            var roles = await roleManager.Roles.Where(r => r.Name != "Admin").Select(r => r.Name).ToListAsync();
            return Ok(roles);
        }

        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole([FromBody] RoleAssignmentRequest request)
        {
            var user = await userManager.FindByIdAsync(request.UserId);
            if (user == null) return NotFound();

            var result = await userManager.AddToRoleAsync(user, request.Role);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok();
        }

        [HttpPost("remove-role")]
        public async Task<IActionResult> RemoveRole([FromBody] RoleAssignmentRequest request)
        {
            var user = await userManager.FindByIdAsync(request.UserId);
            if (user == null) return NotFound();

            var result = await userManager.RemoveFromRoleAsync(user, request.Role);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok();
        }
    }
}
