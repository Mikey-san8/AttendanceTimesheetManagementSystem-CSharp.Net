using ATSM.Application.DTOs.Admin;
using ATSM.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ATSM.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Manager")]
    public class AdminUsersController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<Guid>> roleManager) : ControllerBase
    {
        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                              ?? User.FindFirst("sub")?.Value;
            return Guid.Parse(userIdClaim ?? throw new UnauthorizedAccessException());
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers([FromQuery] string? search, [FromQuery] int skip = 0, [FromQuery] int take = 20)
        {
            var currentUserId = GetCurrentUserId();

            var adminUserIds = (await userManager.GetUsersInRoleAsync("Admin"))
                .Select(u => u.Id)
                .ToList();

            var query = userManager.Users
                .Where(u => u.Id != currentUserId && !adminUserIds.Contains(u.Id));

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(u => u.Email!.Contains(search) ||
                                         u.FirstName.Contains(search) ||
                                         u.LastName.Contains(search) ||
                                         (u.FirstName + " " + u.LastName).Contains(search));
            }

            var totalCount = await query.CountAsync();
            var users = await query
                .OrderBy(u => u.Email)
                .Skip(skip)
                .Take(take)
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
