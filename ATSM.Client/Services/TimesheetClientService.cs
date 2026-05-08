using System.Net.Http.Json;
using ATSM.Client.Models.Timesheet;

namespace ATSM.Client.Services
{
    public class TimesheetClientService(HttpClient httpClient)
    {
        public async Task<List<TimesheetModel>> GetMyTimesheetsAsync(DateTime? from = null, DateTime? to = null)
        {
            var query = "";
            if (from.HasValue && to.HasValue)
                query = $"?from={from:yyyy-MM-dd}&to={to:yyyy-MM-dd}";
            else if (from.HasValue)
                query = $"?from={from:yyyy-MM-dd}";
            else if (to.HasValue)
                query = $"?to={to:yyyy-MM-dd}";

            return await httpClient.GetFromJsonAsync<List<TimesheetModel>>($"api/timesheet{query}") ?? [];
        }

        public async Task<TimesheetModel?> CreateTimesheetAsync(CreateTimesheetModel dto)
        {
            var response = await httpClient.PostAsJsonAsync("api/timesheet", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<TimesheetModel>();
        }

        public async Task<TimesheetModel?> UpdateTimesheetAsync(Guid id, UpdateTimesheetModel dto)
        {
            var response = await httpClient.PutAsJsonAsync($"api/timesheet/{id}", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<TimesheetModel>();
        }

        public async Task<bool> DeleteTimesheetAsync(Guid id)
        {
            var response = await httpClient.DeleteAsync($"api/timesheet/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}