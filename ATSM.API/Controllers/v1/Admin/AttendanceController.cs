using ATSM.Application.DTOs.Attendance;
using ATSM.Application.Interfaces.Timekeep;
using ATSM.Application.Parameters;
using ATSM.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ATSM.API.Controllers.v1.Admin
{
    [ApiController]
    [Route("admin/[controller]")]
    [Authorize(Roles = "Admin,Manager")]
    public class AttendanceController(IAttendanceService attendanceService) : ControllerBase
    {
        [HttpGet("all")]
        public async Task<IActionResult> GetAllAttendance([FromQuery] AttendanceParam param)
        {
            var (items, totalCount) = await attendanceService.GetAllAttendanceAsync(param);

            return Ok(new { totalCount, items });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await attendanceService.GetByIdAsync(id);

            if (result is null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("user/{id}")]
        public async Task<IActionResult> GetByUser(Guid id, [FromQuery] AttendanceParam param)
        {
            var (items, totalCount) = await attendanceService.GetByUserAsync(id, param);

            return Ok(new { totalCount, items });
        }
    }
}
