using ATSM.Application.DTOs.Attendance;
using ATSM.Application.Parameters;

namespace ATSM.Application.Interfaces.Timekeep
{
    public interface IAttendanceService
    {
        Task<(IEnumerable<AttendanceDto> Items, int TotalCount)> GetDataAsync(Guid? userId, AttendanceParam param);
        Task<(IEnumerable<AttendanceDto> Items, int TotalCount)> GetAllAttendanceAsync(AttendanceParam param);
        Task<(IEnumerable<AttendanceDto> Items, int TotalCount)> GetByUserAsync(Guid userId, AttendanceParam param);
        Task<AttendanceDto?> GetByIdAsync(Guid id);
        Task<AttendanceDto> ClockInAsync(Guid userId, CreateAttendanceDto dto);
        Task<AttendanceDto> ClockOutAsync(Guid id, DateTime clockOutTime);
        Task<AttendanceDto> StartBreakAsync(Guid id, DateTime breakStart);
        Task<AttendanceDto> EndBreakAsync(Guid id, DateTime breakEnd);
        Task<bool> DeleteAsync(Guid id);
    }
}
