using ATSM.Client.Models.Manage;
using ATSM.Client.Models.Table;
using System.Net.Http.Json;

namespace ATSM.Client.Services
{
    public class ManageClientService(HttpClient httpClient)
    {
        public async Task<List<PendingTimesheetModel>> GetPendingTimesheetsAsync()
        {
            return await httpClient.GetFromJsonAsync<List<PendingTimesheetModel>>("api/timesheet/admin/pending") ?? [];
        }

        public async Task<bool> ApproveTimesheetAsync(Guid timesheetId)
        {
            var response = await httpClient.PostAsync($"api/timesheet/{timesheetId}/approve", null);
            return response.IsSuccessStatusCode;
        }

        // Get all users
        public async Task<(List<UserModel> Items, int TotalCount)> GetAllUsersAsync(string? search, int skip, int take)
        {
            var url = $"api/adminusers?skip={skip}&take={take}";
            if (!string.IsNullOrEmpty(search))
                url += $"&search={Uri.EscapeDataString(search)}";

            var result = await httpClient.GetFromJsonAsync<PaginatedResponse<UserModel>>(url);
            return (result?.Items ?? [], result?.TotalCount ?? 0);
        }

        // Get all roles
        public async Task<List<string>> GetAllRolesAsync()
        {
            return await httpClient.GetFromJsonAsync<List<string>>("api/adminusers/roles") ?? [];
        }

        // Assign a role to a user
        public async Task<bool> AssignRoleAsync(string userId, string role)
        {
            var request = new RoleAssignmentRequestModel { UserId = userId, Role = role };
            var response = await httpClient.PostAsJsonAsync("api/adminusers/assign-role", request);
            return response.IsSuccessStatusCode;
        }

        // Remove a role from a user
        public async Task<bool> RemoveRoleAsync(string userId, string role)
        {
            var request = new RoleAssignmentRequestModel { UserId = userId, Role = role };
            var response = await httpClient.PostAsJsonAsync("api/adminusers/remove-role", request);
            return response.IsSuccessStatusCode;
        }

        // Activate a user
        public async Task<bool> ActivateUserAsync(Guid userId)
        {
            var response = await httpClient.PutAsync($"api/adminusers/activate/{userId}", null);
            return response.IsSuccessStatusCode;
        }

        // Deactivate a user
        public async Task<bool> DeactivateUserAsync(Guid userId)
        {
            var response = await httpClient.PutAsync($"api/adminusers/deactivate/{userId}", null);
            return response.IsSuccessStatusCode;
        }
    }
}