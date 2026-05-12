using ATSM.Client.Models.Manage;
using ATSM.Client.Models.Parameters;
using ATSM.Client.Models.Table;
using System.Net.Http.Json;

namespace ATSM.Client.Services
{
    public class ManageClientService(HttpClient httpClient)
    {
        // Get all users
        public async Task<(List<UserModel> Items, int TotalCount)> GetAllUsersAsync(FilterParam param)
        {
            var url = $"admin/manage/all?skip={param.Skip}&take={param.Take}";
            if (!string.IsNullOrEmpty(param.SearchTerm))
                url += $"&searchterm={Uri.EscapeDataString(param.SearchTerm)}";
            if (!string.IsNullOrEmpty(param.SortColumn))
                url += $"&sortColumn={param.SortColumn}&sortDirection={param.SortDirection ?? "asc"}";

            var result = await httpClient.GetFromJsonAsync<PaginatedResponse<UserModel>>(url);
            return (result?.Items ?? [], result?.TotalCount ?? 0);
        }

        // Get all roles
        public async Task<List<string>> GetAllRolesAsync()
        {
            return await httpClient.GetFromJsonAsync<List<string>>("admin/manage/roles") ?? [];
        }

        // Assign a role to a user
        public async Task<bool> AssignRoleAsync(string userId, string role)
        {
            var request = new RoleAssignmentModel { UserId = userId, Role = role };
            var response = await httpClient.PostAsJsonAsync("admin/manage/assign-role", request);
            return response.IsSuccessStatusCode;
        }

        // Remove a role from a user
        public async Task<bool> RemoveRoleAsync(string userId, string role)
        {
            var request = new RoleAssignmentModel { UserId = userId, Role = role };
            var response = await httpClient.PostAsJsonAsync("admin/manage/remove-role", request);
            return response.IsSuccessStatusCode;
        }

        // Activate a user
        public async Task<bool> ActivateUserAsync(Guid userId)
        {
            var response = await httpClient.PutAsync($"admin/manage/activate/{userId}", null);
            return response.IsSuccessStatusCode;
        }

        // Deactivate a user
        public async Task<bool> DeactivateUserAsync(Guid userId)
        {
            var response = await httpClient.PutAsync($"admin/manage/deactivate/{userId}", null);
            return response.IsSuccessStatusCode;
        }
    }
}