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
        Task<IEnumerable<TimesheetDto>> GetTimesheetsByUserAsync(Guid userId, DateTime? from, DateTime? to);
        Task<TimesheetDto> CreateAsync(Guid userId, CreateTimesheetDto dto);
        Task<TimesheetDto> UpdateAsync(Guid id, UpdateTimesheetDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ApproveAsync(Guid id, Guid approvedBy);
        Task<bool> RejectAsync(Guid id, Guid approvedBy);
        Task<IEnumerable<TimesheetApprovalDto>> GetAllTimesheetsAsync(int? approvalStatus = null);
        Task<IEnumerable<TimesheetApprovalDto>> GetAllPendingTimesheetsAsync();
        Task<IEnumerable<TimesheetApprovalDto>> GetAllApprovedTimesheetsAsync();
        Task<IEnumerable<TimesheetApprovalDto>> GetAllRejectedTimesheetsAsync();
    }
}
