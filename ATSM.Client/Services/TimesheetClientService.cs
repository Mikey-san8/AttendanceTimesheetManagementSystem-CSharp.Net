using ATSM.Client.Models.Manage;
using System.Net.Http.Json;

namespace ATSM.Client.Services
{
    public class TimesheetClientService(HttpClient httpClient)
    {
        public async Task<List<TimesheetApprovalModel>> GetAllTimesheetsAsync()
        {
            return await httpClient.GetFromJsonAsync<List<TimesheetApprovalModel>>("admin/timesheet/all") ?? [];
        }
        public async Task<List<TimesheetApprovalModel>> GetPendingTimesheetsAsync()
        {
            return await httpClient.GetFromJsonAsync<List<TimesheetApprovalModel>>("admin/timesheet/pending") ?? [];
        }

        public async Task<List<TimesheetApprovalModel>> GetApprovedTimesheetsAsync()
        {
            return await httpClient.GetFromJsonAsync<List<TimesheetApprovalModel>>("admin/timesheet/approved") ?? [];
        }

        public async Task<List<TimesheetApprovalModel>> GetRejectedTimesheetsAsync()
        {
            return await httpClient.GetFromJsonAsync<List<TimesheetApprovalModel>>("admin/timesheet/rejected") ?? [];
        }

        public async Task<bool> ApproveTimesheetAsync(Guid timesheetId)
        {
            var response = await httpClient.PostAsync($"admin/timesheet/approve/{timesheetId}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RejectTimesheetAsync(Guid timesheetId)
        {
            var response = await httpClient.PostAsync($"admin/timesheet/reject/{timesheetId}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteTimesheetAsync(Guid id)
        {
            var response = await httpClient.DeleteAsync($"admin/timesheet/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}