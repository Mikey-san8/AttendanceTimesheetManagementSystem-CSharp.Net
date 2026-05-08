using ATSM.Application.DTOs.Attendance;
using ATSM.Application.Interfaces.Timekeep;
using ATSM.Application.Parameters;
using ATSM.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ATSM.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController(IAttendanceService attendanceService) : ControllerBase
    {
        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                              ?? User.FindFirst("sub")?.Value;
            return Guid.Parse(userIdClaim ?? throw new UnauthorizedAccessException());
        }

        [HttpGet]
        public async Task<IActionResult> GetMyAttendance([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var userId = GetCurrentUserId();
            var attendances = await attendanceService.GetByUserAsync(userId, from, to);
            return Ok(attendances);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var userId = GetCurrentUserId();
            var attendance = await attendanceService.GetByIdAsync(id);

            if (attendance == null)
                return NotFound();

            if (attendance.UserId != userId)
                return Forbid();

            return Ok(attendance);
        }

        [HttpPost("clock-in")]
        public async Task<IActionResult> ClockIn([FromBody] CreateAttendanceDto dto)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await attendanceService.ClockInAsync(userId, dto);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}/clock-out")]
        public async Task<IActionResult> ClockOut(Guid id, [FromQuery] DateTime? clockOutTime)
        {
            try
            {
                var userId = GetCurrentUserId();
                var attendance = await attendanceService.GetByIdAsync(id);

                if (attendance == null)
                    return NotFound();

                if (attendance.UserId != userId)
                    return Forbid();

                var result = await attendanceService.ClockOutAsync(id, clockOutTime ?? DateTime.UtcNow);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPut("{id}/break/start")]
        public async Task<IActionResult> StartBreak(Guid id, [FromQuery] DateTime? breakStart)
        {
            try
            {
                var userId = GetCurrentUserId();
                var attendance = await attendanceService.GetByIdAsync(id);

                if (attendance == null)
                    return NotFound();

                if (attendance.UserId != userId)
                    return Forbid();

                var result = await attendanceService.StartBreakAsync(id, breakStart ?? DateTime.UtcNow);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPut("{id}/break/end")]
        public async Task<IActionResult> EndBreak(Guid id, [FromQuery] DateTime? breakEnd)
        {
            try
            {
                var userId = GetCurrentUserId();
                var attendance = await attendanceService.GetByIdAsync(id);

                if (attendance == null)
                    return NotFound();

                if (attendance.UserId != userId)
                    return Forbid();

                var result = await attendanceService.EndBreakAsync(id, breakEnd ?? DateTime.UtcNow);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = GetCurrentUserId();
            var attendance = await attendanceService.GetByIdAsync(id);

            if (attendance == null)
                return NotFound();

            if (attendance.UserId != userId)
                return Forbid();

            var success = await attendanceService.DeleteAsync(id);
            return success ? NoContent() : BadRequest();
        }

        [HttpGet("admin/all")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetAllAttendance([FromQuery] AttendanceParam param)
        {
            var (items, totalCount) = await attendanceService.GetAllAttendanceAsync(param);
            return Ok(new { totalCount, items });
        }
    }
}
