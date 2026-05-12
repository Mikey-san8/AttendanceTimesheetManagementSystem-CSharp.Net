using ATSM.Application.DTOs.Attendance;
using ATSM.Application.DTOs.Timesheet;
using ATSM.Application.Interfaces.Timekeep;
using ATSM.Domain.Entities;
using ATSM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ATSM.Infrastructure.Services
{
    public class TimesheetService(ApplicationDbContext context) : ITimesheetService
    {
        public async Task<TimesheetDto?> GetByIdAsync(Guid id)
        {
            var timesheet = await context.Timesheets
                .Include(t => t.User)
                .Include(t => t.Approver)
                .FirstOrDefaultAsync(t => t.Id == id);

            return timesheet == null ? null : MapToDto(timesheet);
        }

        public async Task<IEnumerable<TimesheetDto>> GetByUserAsync(Guid userId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = context.Timesheets
                .Include(t => t.User)
                .Include(t => t.Approver)
                .Where(t => t.UserId == userId);

            if (fromDate.HasValue)
                query = query.Where(t => t.Date >= fromDate.Value.Date);
            if (toDate.HasValue)
                query = query.Where(t => t.Date <= toDate.Value.Date);

            var timesheets = await query.OrderByDescending(t => t.Date).ToListAsync();
            return timesheets.Select(MapToDto);
        }

        public async Task<TimesheetDto> CreateAsync(Guid userId, CreateTimesheetDto dto)
        {
            var timesheet = new Timesheet
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Date = dto.Date,
                TaskName = dto.TaskName,
                TaskDescription = dto.TaskDescription,
                Duration = dto.HoursWorked,
                IsApproved = 0,
                CreatedAt = DateTime.UtcNow
            };

            context.Timesheets.Add(timesheet);
            await context.SaveChangesAsync();

            return await GetByIdAsync(timesheet.Id) ?? throw new Exception("Failed to retrieve created timesheet");
        }

        public async Task<TimesheetDto> UpdateAsync(Guid id, UpdateTimesheetDto dto)
        {
            var timesheet = await context.Timesheets.FindAsync(id);
            if (timesheet == null)
                throw new KeyNotFoundException("Timesheet entry not found");

            if (timesheet.IsApproved == 1)
                throw new InvalidOperationException("Cannot update an approved timesheet entry");

            timesheet.Date = dto.Date;
            timesheet.TaskName = dto.TaskName;
            timesheet.TaskDescription = dto.TaskDescription;
            timesheet.Duration = dto.HoursWorked;
            timesheet.UpdatedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
            return await GetByIdAsync(id) ?? throw new Exception("Failed to retrieve updated timesheet");
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var timesheet = await context.Timesheets.FindAsync(id);
            if (timesheet == null)
                return false;

            if (timesheet.IsApproved == 1)
                throw new InvalidOperationException("Cannot delete an approved timesheet entry");

            timesheet.IsDeleted = true;

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ApproveAsync(Guid id, Guid approvedBy)
        {
            var timesheet = await context.Timesheets.FindAsync(id);
            if (timesheet == null)
                return false;

            timesheet.IsApproved = 1;
            timesheet.ApprovedBy = approvedBy;
            timesheet.ApprovedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejectAsync(Guid id, Guid rejectedBy)
        {
            var timesheet = await context.Timesheets.FindAsync(id);
            if (timesheet == null)
                return false;

            timesheet.IsApproved = -1;
            timesheet.ApprovedBy = rejectedBy;
            timesheet.ApprovedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
            return true;
        }

        private TimesheetDto MapToDto(Timesheet timesheet)
        {
            return new TimesheetDto
            {
                Id = timesheet.Id,
                UserId = timesheet.UserId,
                UserName = timesheet.User?.UserName ?? string.Empty,
                Date = timesheet.Date,
                TaskName = timesheet.TaskName,
                TaskDescription = timesheet.TaskDescription,
                Duration = timesheet.Duration,
                IsApproved = timesheet.IsApproved,
                ApproverName = timesheet.Approver?.UserName,
                ApprovedAt = timesheet.ApprovedAt
            };
        }

        public async Task<IEnumerable<TimesheetApprovalDto>> GetAllTimesheetsAsync(int? approvalStatus = null)
        {
            var query = context.Timesheets
                .Include(t => t.User)
                .AsQueryable();

            if (approvalStatus.HasValue)
            {
                query = query.Where(t => t.IsApproved == approvalStatus.Value);
            }

            var timesheets = await query
                .OrderBy(t => t.Date)
                .Select(t => new TimesheetApprovalDto
                {
                    Id = t.Id,
                    UserName = t.User.UserName ?? "",
                    Date = t.Date,
                    TaskName = t.TaskName,
                    TaskDescription = t.TaskDescription,
                    Duration = t.Duration,
                    CreatedAt = t.CreatedAt
                })
                .ToListAsync();

            return timesheets;
        }

        public async Task<IEnumerable<TimesheetApprovalDto>> GetAllPendingTimesheetsAsync()
        {
            var pending = await GetAllTimesheetsAsync(0);
            return pending;
        }

        public async Task<IEnumerable<TimesheetApprovalDto>> GetAllApprovedTimesheetsAsync()
        {
            var pending = await GetAllTimesheetsAsync(1);
            return pending;
        }

        public async Task<IEnumerable<TimesheetApprovalDto>> GetAllRejectedTimesheetsAsync()
        {
            var pending = await GetAllTimesheetsAsync(-1);
            return pending;
        }

        public async Task<IEnumerable<TimesheetDto>> GetTimesheetsByUserAsync(Guid userId, DateTime? from, DateTime? to)
        {
            var query = context.Timesheets
                .Include(t => t.User)
                .Include(t => t.Approver)
                .Where(t => t.UserId == userId);
            if (from.HasValue) query = query.Where(t => t.Date >= from.Value.Date);
            if (to.HasValue) query = query.Where(t => t.Date <= to.Value.Date);
            var timesheets = await query.OrderByDescending(t => t.Date).ToListAsync();
            return timesheets.Select(MapToDto);
        }
    }
}
