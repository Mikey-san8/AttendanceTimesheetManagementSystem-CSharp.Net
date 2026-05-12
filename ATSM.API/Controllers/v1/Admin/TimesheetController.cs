using ATSM.Application.DTOs.Timesheet;
using ATSM.Application.Interfaces.Timekeep;
using ATSM.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ATSM.API.Controllers.v1.Admin
{
    [ApiController]
    [Route("admin/[controller]")]
    [Authorize(Roles = "Admin,Manager")]
    public class TimesheetController(ITimesheetService timesheetService) : ControllerBase
    {
        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                              ?? User.FindFirst("sub")?.Value;
            return Guid.Parse(userIdClaim ?? throw new UnauthorizedAccessException());
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllTimesheet()
        {
            var pending = await timesheetService.GetAllTimesheetsAsync();
            return Ok(pending);
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetAllPending()
        {
            var pending = await timesheetService.GetAllPendingTimesheetsAsync();
            return Ok(pending);
        }

        [HttpGet("approved")]
        public async Task<IActionResult> GetAllApproved()
        {
            var pending = await timesheetService.GetAllApprovedTimesheetsAsync();
            return Ok(pending);
        }

        [HttpGet("rejected")]
        public async Task<IActionResult> GetAllRejected()
        {
            var pending = await timesheetService.GetAllRejectedTimesheetsAsync();
            return Ok(pending);
        }

        [HttpPost("approve/{id}")]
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

        [HttpPost("reject/{id}")]
        public async Task<IActionResult> Reject(Guid id)
        {
            try
            {
                var approverId = GetCurrentUserId();
                var success = await timesheetService.RejectAsync(id, approverId);
                return success ? Ok(new { message = "Timesheet rejected" }) : NotFound();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetTimesheetsForUser(Guid userId, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var timesheets = await timesheetService.GetTimesheetsByUserAsync(userId, from, to);
            return Ok(timesheets);
        }
    }
}
