using ATSM.Application.DTOs.Timesheet;
using ATSM.Application.Interfaces.Timekeep;
using ATSM.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ATSM.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TimesheetController(ITimesheetService timesheetService) : ControllerBase
    {
        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                              ?? User.FindFirst("sub")?.Value;
            return Guid.Parse(userIdClaim ?? throw new UnauthorizedAccessException());
        }

        [HttpGet]
        public async Task<IActionResult> GetMyTimesheets([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var userId = GetCurrentUserId();
            var timesheets = await timesheetService.GetByUserAsync(userId, from, to);
            return Ok(timesheets);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var userId = GetCurrentUserId();
            var timesheet = await timesheetService.GetByIdAsync(id);

            if (timesheet == null)
                return NotFound();

            if (timesheet.UserId != userId)
                return Forbid();

            return Ok(timesheet);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTimesheetDto dto)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await timesheetService.CreateAsync(userId, dto);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTimesheetDto dto)
        {
            try
            {
                var userId = GetCurrentUserId();
                var existing = await timesheetService.GetByIdAsync(id);

                if (existing == null)
                    return NotFound();

                if (existing.UserId != userId)
                    return Forbid();

                var result = await timesheetService.UpdateAsync(id, dto);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var userId = GetCurrentUserId();
                var existing = await timesheetService.GetByIdAsync(id);

                if (existing == null)
                    return NotFound();

                if (existing.UserId != userId)
                    return Forbid();

                var success = await timesheetService.DeleteAsync(id);
                return success ? NoContent() : BadRequest();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{id}/approve")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Approve(Guid id)
        {
            try
            {
                var approverId = GetCurrentUserId();
                var success = await timesheetService.ApproveAsync(id, approverId);
                return success ? Ok(new { message = "Timesheet approved" }) : NotFound();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("admin/pending")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetAllPending()
        {
            var pending = await timesheetService.GetAllPendingTimesheetsAsync();
            return Ok(pending);
        }

        [HttpGet("admin/user/{userId}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetTimesheetsForUser(Guid userId, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var timesheets = await timesheetService.GetTimesheetsByUserAsync(userId, from, to);
            return Ok(timesheets);
        }
    }
}
