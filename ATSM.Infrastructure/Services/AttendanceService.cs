using ATSM.Application.DTOs.Attendance;
using ATSM.Application.Interfaces.Timekeep;
using ATSM.Application.Parameters;
using ATSM.Domain.Entities;
using ATSM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ATSM.Infrastructure.Services
{
    public class AttendanceService(ApplicationDbContext context) : IAttendanceService
    {
        public async Task<AttendanceDto?> GetByIdAsync(Guid id)
        {
            var attendance = await context.Attendances
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.Id == id);

            return attendance == null ? null : MapToDto(attendance);
        }

        public async Task<(IEnumerable<AttendanceDto> Items, int TotalCount)> GetAllAttendanceAsync(AttendanceParam param)
        {
            var query = context.Attendances
                .Include(a => a.User)
                .AsQueryable();

            if (param.From.HasValue)
                query = query.Where(a => a.Date >= param.From.Value.Date);
            if (param.To.HasValue)
                query = query.Where(a => a.Date <= param.To.Value.Date);
            if (!string.IsNullOrWhiteSpace(param.Search))
            {
                query = query.Where(a => a.User.Email!.Contains(param.Search) ||
                                         a.User.FirstName.Contains(param.Search) ||
                                         a.User.LastName.Contains(param.Search) ||
                                         (a.User.FirstName + " " + a.User.LastName).Contains(param.Search));
            }

            // --- Apply dynamic sorting ---
            if (!string.IsNullOrEmpty(param.SortColumn))
            {
                query = (param.SortColumn.ToLower()) switch
                {
                    "employee" => param.SortDirection == "desc"
                        ? query.OrderBy(a => a.User.FirstName).ThenBy(a => a.User.LastName)
                        : query.OrderByDescending(a => a.User.FirstName).ThenByDescending(a => a.User.LastName),
                    "date" => param.SortDirection == "desc"
                        ? query.OrderBy(a => a.Date)
                        : query.OrderByDescending(a => a.Date),
                    "clockin" => param.SortDirection == "desc"
                        ? query.OrderBy(a => a.ClockInTime)
                        : query.OrderByDescending(a => a.ClockInTime),
                    "clockout" => param.SortDirection == "desc"
                        ? query.OrderBy(a => a.ClockOutTime)
                        : query.OrderByDescending(a => a.ClockOutTime),
                    "breakstart" => param.SortDirection == "desc"
                        ? query.OrderBy(a => a.BreakStartTime)
                        : query.OrderByDescending(a => a.BreakStartTime),
                    "breakend" => param.SortDirection == "desc"
                        ? query.OrderBy(a => a.BreakEndTime)
                        : query.OrderByDescending(a => a.BreakEndTime),
                    "status" => param.SortDirection == "desc"
                        ? query.OrderBy(a => a.Status)
                        : query.OrderByDescending(a => a.Status),
                    "duration" => param.SortDirection == "desc"
                        ? query.OrderBy(a =>(a.ClockOutTime.HasValue && a.ClockInTime.HasValue
                            ? EF.Functions.DateDiffMinute(a.ClockInTime, a.ClockOutTime)
                            : 0) - (a.BreakStartTime.HasValue && a.BreakEndTime.HasValue
                            ? EF.Functions.DateDiffMinute(a.BreakStartTime, a.BreakEndTime)
                            : 0))
                        : query.OrderByDescending(a => (a.ClockOutTime.HasValue && a.ClockInTime.HasValue
                            ? EF.Functions.DateDiffMinute(a.ClockInTime, a.ClockOutTime)
                            : 0) - (a.BreakStartTime.HasValue && a.BreakEndTime.HasValue
                            ? EF.Functions.DateDiffMinute(a.BreakStartTime, a.BreakEndTime)
                            : 0)),
                    _ => query.OrderByDescending(a => a.Date)
                };
            }
            else
            {
                query = query.OrderByDescending(a => a.Date);
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip(param.Skip)
                .Take(param.Take)
                .ToListAsync();

            return (items.Select(MapToDto), totalCount);
        }

        public async Task<IEnumerable<AttendanceDto>> GetByUserAsync(Guid userId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = context.Attendances
                .Include(a => a.User)
                .Where(a => a.UserId == userId);

            if (fromDate.HasValue)
                query = query.Where(a => a.Date >= fromDate.Value.Date);
            if (toDate.HasValue)
                query = query.Where(a => a.Date <= toDate.Value.Date);

            var attendances = await query.OrderByDescending(a => a.Date).ToListAsync();
            return attendances.Select(MapToDto);
        }

        public async Task<AttendanceDto> ClockInAsync(Guid userId, CreateAttendanceDto dto)
        {
            // Check if already clocked in today
            var today = dto.Date.Date;
            var existing = await context.Attendances
                .FirstOrDefaultAsync(a => a.UserId == userId && a.Date == today);

            if (existing != null && existing.ClockInTime.HasValue)
                throw new InvalidOperationException("Already clocked in today");

            var attendance = new Attendance
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Date = today,
                ClockInTime = dto.ClockInTime ?? DateTime.UtcNow,
                Notes = dto.Notes,
                Status = DetermineStatus(dto.ClockInTime ?? DateTime.UtcNow)
            };

            context.Attendances.Add(attendance);
            await context.SaveChangesAsync();

            return await GetByIdAsync(attendance.Id) ?? throw new Exception("Failed to retrieve created attendance");
        }

        public async Task<AttendanceDto> ClockOutAsync(Guid id, DateTime clockOutTime)
        {
            var attendance = await context.Attendances.FindAsync(id) ?? throw new KeyNotFoundException("Attendance record not found");
            attendance.ClockOutTime = clockOutTime;
            attendance.UpdatedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
            return await GetByIdAsync(id) ?? throw new Exception("Failed to retrieve updated attendance");
        }

        public async Task<AttendanceDto> StartBreakAsync(Guid id, DateTime breakStart)
        {
            var attendance = await context.Attendances.FindAsync(id) ?? throw new KeyNotFoundException("Attendance record not found");
            attendance.BreakStartTime = breakStart;
            attendance.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();

            return await GetByIdAsync(id) ?? throw new Exception("Failed to retrieve updated attendance");
        }

        public async Task<AttendanceDto> EndBreakAsync(Guid id, DateTime breakEnd)
        {
            var attendance = await context.Attendances.FindAsync(id) ?? throw new KeyNotFoundException("Attendance record not found");
            attendance.BreakEndTime = breakEnd;
            attendance.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();

            return await GetByIdAsync(id) ?? throw new Exception("Failed to retrieve updated attendance");
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var attendance = await context.Attendances.FindAsync(id);
            if (attendance == null)
                return false;

            context.Attendances.Remove(attendance);
            await context.SaveChangesAsync();
            return true;
        }

        private AttendanceDto MapToDto(Attendance attendance)
        {
            decimal totalHours = TotalHours(attendance);

            return new AttendanceDto
            {
                Id = attendance.Id,
                UserId = attendance.UserId,
                Email = attendance.User?.Email ?? string.Empty,
                FirstName = attendance.User?.FirstName ?? string.Empty,
                LastName = attendance.User?.LastName ?? string.Empty,
                Date = attendance.Date,
                ClockInTime = attendance.ClockInTime,
                ClockOutTime = attendance.ClockOutTime,
                BreakStartTime = attendance.BreakStartTime,
                BreakEndTime = attendance.BreakEndTime,
                Status = attendance.Status,
                Notes = attendance.Notes,
                Duration = totalHours
            };
        }

        private static decimal TotalHours(Attendance attendance)
        {
            decimal totalHours = 0;

            if (attendance.ClockInTime.HasValue && attendance.ClockOutTime.HasValue)
            {
                var worked = attendance.ClockOutTime.Value - attendance.ClockInTime.Value;
                if (attendance.BreakStartTime.HasValue && attendance.BreakEndTime.HasValue)
                {
                    var breakDuration = attendance.BreakEndTime.Value - attendance.BreakStartTime.Value;
                    worked -= breakDuration;
                }
                totalHours = (decimal)worked.TotalHours;
            }

            return totalHours;
        }

        private static string DetermineStatus(DateTime clockInTime)
        {
            // This logic can be change depending on the formal late time from a company
            // It may vary also if company has a flexible time setup, therefore remove this logic and change attendance and timesheet logics
            // Example: if clock in after 9:00 AM, mark as Late
            var cutoff = new DateTime(clockInTime.Year, clockInTime.Month, clockInTime.Day, 9, 0, 0);
            return clockInTime > cutoff ? "Late" : "Present";
        }
    }
}
