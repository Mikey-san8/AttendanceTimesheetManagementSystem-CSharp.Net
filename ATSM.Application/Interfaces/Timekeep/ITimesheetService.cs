using ATSM.Application.DTOs.Attendance;
using ATSM.Application.DTOs.Timesheet;
using System;
using System.Collections.Generic;
using System.Text;

namespace ATSM.Application.Interfaces.Timekeep
{
    public interface ITimesheetService
    {
        Task<TimesheetDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<TimesheetDto>> GetByUserAsync(Guid userId, DateTime? fromDate = null, DateTime? toDate = null);
        Task<TimesheetDto> CreateAsync(Guid userId, CreateTimesheetDto dto);
        Task<TimesheetDto> UpdateAsync(Guid id, UpdateTimesheetDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ApproveAsync(Guid id, Guid approvedBy);
        Task<IEnumerable<TimesheetApprovalDto>> GetAllPendingTimesheetsAsync();
        Task<IEnumerable<TimesheetDto>> GetTimesheetsByUserAsync(Guid userId, DateTime? from, DateTime? to);
    }
}
