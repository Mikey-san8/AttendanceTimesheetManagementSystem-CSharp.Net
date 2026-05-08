using ATSM.Application.DTOs.Attendance;
using ATSM.Application.Parameters;
using System;
using System.Collections.Generic;
using System.Text;

namespace ATSM.Application.Interfaces.Timekeep
{
    public interface IAttendanceService
    {
        Task<AttendanceDto?> GetByIdAsync(Guid id);
        Task<(IEnumerable<AttendanceDto> Items, int TotalCount)> GetAllAttendanceAsync(AttendanceParam param);
        Task<IEnumerable<AttendanceDto>> GetByUserAsync(Guid userId, DateTime? fromDate = null, DateTime? toDate = null);
        Task<AttendanceDto> ClockInAsync(Guid userId, CreateAttendanceDto dto);
        Task<AttendanceDto> ClockOutAsync(Guid id, DateTime clockOutTime);
        Task<AttendanceDto> StartBreakAsync(Guid id, DateTime breakStart);
        Task<AttendanceDto> EndBreakAsync(Guid id, DateTime breakEnd);
        Task<bool> DeleteAsync(Guid id);
    }
}
