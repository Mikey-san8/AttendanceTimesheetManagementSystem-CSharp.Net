using ATSM.Client.Models.Manage;
using ATSM.Client.Models.Parameters;
using ATSM.Client.Models.Table;
using System.Net.Http.Json;

namespace ATSM.Client.Services
{
    public class AttendanceClientService(HttpClient httpClient)
    {
        public async Task<(List<AttendanceModel> Items, int TotalCount)> GetAllAttendanceAsync(AttendanceParam param)
        {
            var url = $"admin/attendance/all?skip={param.Skip}&take={param.Take}";

            if (param.From.HasValue)
                url += $"&from={param.From.Value:yyyy-MM-dd}";
            if (param.To.HasValue)
                url += $"&to={param.To.Value:yyyy-MM-dd}";

            if (!string.IsNullOrWhiteSpace(param.SearchTerm))
                url += $"&searchterm={Uri.EscapeDataString(param.SearchTerm)}";

            if (!string.IsNullOrWhiteSpace(param.SortColumn))
            {
                url += $"&sortColumn={param.SortColumn}";
                url += $"&sortDirection={param.SortDirection ?? "asc"}";
            }

            if (param.ClockInFrom.HasValue)
                url += $"&clockInFrom={param.ClockInFrom.Value}";

            if (param.ClockInTo.HasValue)
                url += $"&clockInTo={param.ClockInTo.Value}";

            if (param.ClockOutFrom.HasValue)
                url += $"&clockOutFrom={param.ClockOutFrom.Value}";

            if (param.ClockOutTo.HasValue)
                url += $"&clockOutTo={param.ClockOutTo.Value}";

            if (param.BreakStartFrom.HasValue)
                url += $"&breakStartFrom={param.BreakStartFrom.Value}";

            if (param.BreakStartTo.HasValue)
                url += $"&breakStartTo={param.BreakStartTo.Value}";

            if (param.BreakEndFrom.HasValue)
                url += $"&breakEndFrom={param.BreakEndFrom.Value}";

            if (param.BreakEndTo.HasValue)
                url += $"&breakEndTo={param.BreakEndTo.Value}";

            if (param.MinDuration.HasValue)
                url += $"&minDuration={param.MinDuration}";

            if (param.MaxDuration.HasValue)
                url += $"&maxDuration={param.MaxDuration}";

            if (!string.IsNullOrWhiteSpace(param.Status))
                url += $"&status={Uri.EscapeDataString(param.Status)}";

            var result = await httpClient.GetFromJsonAsync<PaginatedResponse<AttendanceModel>>(url);

            return (result?.Items ?? [], result?.TotalCount ?? 0);
        }

        public async Task<(List<AttendanceModel> Items, int TotalCount)> GetByUserAsync(Guid id, AttendanceParam param)
        {
            var url = $"admin/attendance/user/{id}?skip={param.Skip}&take={param.Take}";

            if (param.From.HasValue)
                url += $"&from={param.From.Value:yyyy-MM-dd}";
            if (param.To.HasValue)
                url += $"&to={param.To.Value:yyyy-MM-dd}";
            if (!string.IsNullOrWhiteSpace(param.SearchTerm))
                url += $"&searchterm={Uri.EscapeDataString(param.SearchTerm)}";
            if (!string.IsNullOrWhiteSpace(param.SortColumn))
                url += $"&sortColumn={param.SortColumn}&sortDirection={param.SortDirection ?? "asc"}";

            var result = await httpClient.GetFromJsonAsync<PaginatedResponse<AttendanceModel>>(url);

            return (result?.Items ?? [], result?.TotalCount ?? 0);
        }

        public async Task<AttendanceModel?> GetByIdAsync(Guid id)
        {
            return await httpClient.GetFromJsonAsync<AttendanceModel>($"admin/attendance/{id}");
        }
    }
}