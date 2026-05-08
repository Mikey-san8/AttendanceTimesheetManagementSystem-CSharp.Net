using ATSM.Client.Models.Attendance;
using ATSM.Client.Models.Parameters;
using ATSM.Client.Models.Table;
using System.Net.Http.Json;

namespace ATSM.Client.Services
{
    public class AttendanceClientService(HttpClient httpClient)
    {
        public async Task<(List<AttendanceModel> Items, int TotalCount)> GetAllAttendanceAsync(AttendanceParam param)
        {
            var url = $"api/attendance/admin/all?skip={param.Skip}&take={param.Take}";

            if (param.From.HasValue)
                url += $"&from={param.From.Value:yyyy-MM-dd}";
            if (param.To.HasValue)
                url += $"&to={param.To.Value:yyyy-MM-dd}";
            if (!string.IsNullOrWhiteSpace(param.Search))
                url += $"&search={Uri.EscapeDataString(param.Search)}";
            if (!string.IsNullOrWhiteSpace(param.SortColumn))
                url += $"&sortColumn={param.SortColumn}&sortDirection={param.SortDirection ?? "desc"}";

            var result = await httpClient.GetFromJsonAsync<PaginatedResponse<AttendanceModel>>(url);
            return (result?.Items ?? [], result?.TotalCount ?? 0);
        }

        public async Task<List<AttendanceModel>> GetMyAttendanceAsync(DateTime? from = null, DateTime? to = null)
        {
            var query = "";
            if (from.HasValue && to.HasValue)
                query = $"?from={from:yyyy-MM-dd}&to={to:yyyy-MM-dd}";
            else if (from.HasValue)
                query = $"?from={from:yyyy-MM-dd}";
            else if (to.HasValue)
                query = $"?to={to:yyyy-MM-dd}";

            return await httpClient.GetFromJsonAsync<List<AttendanceModel>>($"api/attendance{query}") ?? new();
        }

        public async Task<AttendanceModel?> ClockInAsync(DateTime date, DateTime? clockInTime = null, string? notes = null)
        {
            var body = new
            {
                date = date.Date,
                clockInTime = clockInTime ?? DateTime.UtcNow,
                notes = notes ?? ""
            };
            var response = await httpClient.PostAsJsonAsync("api/attendance/clock-in", body);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<AttendanceModel>();
        }

        public async Task<AttendanceModel?> ClockOutAsync(Guid attendanceId, DateTime? clockOutTime = null)
        {
            var query = clockOutTime.HasValue ? $"?clockOutTime={clockOutTime.Value:yyyy-MM-ddTHH:mm:ssZ}" : "";
            var response = await httpClient.PutAsync($"api/attendance/{attendanceId}/clock-out{query}", null);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<AttendanceModel>();
        }

        public async Task<AttendanceModel?> StartBreakAsync(Guid attendanceId, DateTime? breakStart = null)
        {
            var query = breakStart.HasValue ? $"?breakStart={breakStart.Value:yyyy-MM-ddTHH:mm:ssZ}" : "";
            var response = await httpClient.PutAsync($"api/attendance/{attendanceId}/break/start{query}", null);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<AttendanceModel>();
        }

        public async Task<AttendanceModel?> EndBreakAsync(Guid attendanceId, DateTime? breakEnd = null)
        {
            var query = breakEnd.HasValue ? $"?breakEnd={breakEnd.Value:yyyy-MM-ddTHH:mm:ssZ}" : "";
            var response = await httpClient.PutAsync($"api/attendance/{attendanceId}/break/end{query}", null);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<AttendanceModel>();
        }
    }
}