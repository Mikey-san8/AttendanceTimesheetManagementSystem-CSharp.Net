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
                ProjectName = dto.ProjectName,
                TaskDescription = dto.TaskDescription,
                HoursWorked = dto.HoursWorked,
                IsApproved = false,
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

            if (timesheet.IsApproved)
                throw new InvalidOperationException("Cannot update an approved timesheet entry");

            timesheet.Date = dto.Date;
            timesheet.ProjectName = dto.ProjectName;
            timesheet.TaskDescription = dto.TaskDescription;
            timesheet.HoursWorked = dto.HoursWorked;
            timesheet.UpdatedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
            return await GetByIdAsync(id) ?? throw new Exception("Failed to retrieve updated timesheet");
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var timesheet = await context.Timesheets.FindAsync(id);
            if (timesheet == null)
                return false;

            if (timesheet.IsApproved)
                throw new InvalidOperationException("Cannot delete an approved timesheet entry");

            context.Timesheets.Remove(timesheet);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ApproveAsync(Guid id, Guid approvedBy)
        {
            var timesheet = await context.Timesheets.FindAsync(id);
            if (timesheet == null)
                return false;

            timesheet.IsApproved = true;
            timesheet.ApprovedBy = approvedBy;
            timesheet.ApprovedAt = DateTime.UtcNow;
            timesheet.UpdatedAt = DateTime.UtcNow;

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
                ProjectName = timesheet.ProjectName,
                TaskDescription = timesheet.TaskDescription,
                HoursWorked = timesheet.HoursWorked,
                IsApproved = timesheet.IsApproved,
                ApproverName = timesheet.Approver?.UserName,
                ApprovedAt = timesheet.ApprovedAt
            };
        }

        public async Task<IEnumerable<TimesheetApprovalDto>> GetAllPendingTimesheetsAsync()
        {
            var pending = await context.Timesheets
                .Include(t => t.User)
                .Where(t => !t.IsApproved)
                .OrderBy(t => t.Date)
                .Select(t => new TimesheetApprovalDto
                {
                    Id = t.Id,
                    UserName = t.User.UserName ?? "",
                    Date = t.Date,
                    ProjectName = t.ProjectName,
                    TaskDescription = t.TaskDescription,
                    HoursWorked = t.HoursWorked,
                    CreatedAt = t.CreatedAt
                })
                .ToListAsync();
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
