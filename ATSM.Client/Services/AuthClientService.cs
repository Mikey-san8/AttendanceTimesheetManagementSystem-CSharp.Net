using ATSM.Client.Models.Auth;
using Microsoft.JSInterop;
using System.Net.Http.Json;
using System.Text.Json;

namespace ATSM.Client.Services
{
    public class AuthClientService(HttpClient httpClient, IJSRuntime jsRuntime)
    {
        private string? _cachedAccessToken;
        private DateTime _cachedExpiry = DateTime.MinValue;
        public async Task<AuthResponseModel> LoginAsync(LoginModel loginModel)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/login", loginModel);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AuthResponseModel>();
                if (result != null && result.Success)
                {
                    await SetItemAsync("accessToken", result.AccessToken);
                    await SetItemAsync("refreshToken", result.RefreshToken);
                    await SetItemAsync("expiry", result.AccessTokenExpiry);
                }
                return result!;
            }
            return new AuthResponseModel { Success = false, Message = "Login failed" };
        }

        public async Task<AuthResponseModel> RegisterAsync(RegisterModel registerModel)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/register", registerModel);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AuthResponseModel>();
                if (result != null && result.Success)
                {
                    await SetItemAsync("accessToken", result.AccessToken);
                    await SetItemAsync("refreshToken", result.RefreshToken);
                    await SetItemAsync("expiry", result.AccessTokenExpiry);
                }
                return result!;
            }
            return new AuthResponseModel { Success = false, Message = "Registration failed" };
        }

        public async Task LogoutAsync()
        {
            var refreshToken = await GetItemAsync<string>("refreshToken");
            if (!string.IsNullOrEmpty(refreshToken))
            {
                await httpClient.PostAsJsonAsync("api/auth/revoke?reason=logout", refreshToken);
            }

            await RemoveItemAsync("accessToken");
            await RemoveItemAsync("refreshToken");
            await RemoveItemAsync("expiry");
        }

        public async Task<string?> GetAccessTokenAsync(bool forceRefresh = false)
        {
            if (!forceRefresh && _cachedAccessToken != null && _cachedExpiry > DateTime.UtcNow.AddMinutes(1))
                return _cachedAccessToken;

            var token = await GetItemAsync<string>("accessToken");
            var expiry = await GetItemAsync<DateTime>("expiry");
            if (!string.IsNullOrEmpty(token) && expiry > DateTime.UtcNow)
            {
                _cachedAccessToken = token;
                _cachedExpiry = expiry;
                return token;
            }
            return null;
        }

        public async Task<bool> IsAuthenticatedAsync()
        {
            var token = await GetAccessTokenAsync();
            var expiry = await GetItemAsync<DateTime>("expiry");
            return !string.IsNullOrEmpty(token) && expiry > DateTime.UtcNow;
        }

        public async Task<string?> RefreshTokenAsync()
        {
            var refreshToken = await GetItemAsync<string>("refreshToken");
            if (string.IsNullOrEmpty(refreshToken)) return null;

            var response = await httpClient.PostAsJsonAsync("api/auth/refresh", refreshToken);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AuthResponseModel>();
                if (result != null && result.Success)
                {
                    await SetItemAsync("accessToken", result.AccessToken);
                    await SetItemAsync("refreshToken", result.RefreshToken);
                    await SetItemAsync("expiry", result.AccessTokenExpiry);

                    _cachedAccessToken = result.AccessToken;
                    _cachedExpiry = result.AccessTokenExpiry;
                    return result.AccessToken;
                }
            }
            return null;
        }

        // Private helper methods using IJSRuntime
        private async Task SetItemAsync<T>(string key, T value)
        {
            var serialized = JsonSerializer.Serialize(value);
            await jsRuntime.InvokeVoidAsync("localStorage.setItem", key, serialized);
        }

        private async Task<T?> GetItemAsync<T>(string key)
        {
            var raw = await jsRuntime.InvokeAsync<string>("localStorage.getItem", key);
            if (string.IsNullOrEmpty(raw)) return default;
            return JsonSerializer.Deserialize<T>(raw);
        }

        private async Task RemoveItemAsync(string key) =>
            await jsRuntime.InvokeVoidAsync("localStorage.removeItem", key);
    }
}