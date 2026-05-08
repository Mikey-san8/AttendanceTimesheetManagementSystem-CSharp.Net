using ATSM.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using System.Text.Json;

namespace ATSM.Client.Providers
{
    public class CustomAuthStateProvider(AuthClientService authService) : AuthenticationStateProvider
    {
        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var token = await authService.GetAccessTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                var expiry = GetTokenExpirationDate(token);
                if (expiry.HasValue && expiry.Value > DateTimeOffset.UtcNow)
                {
                    var identity = new ClaimsIdentity(ParseClaimsFromJwt(token), "jwt");
                    return new AuthenticationState(new ClaimsPrincipal(identity));
                }
            }
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        public async Task NotifyUserAuthentication(string token)
        {
            var identity = new ClaimsIdentity(ParseClaimsFromJwt(token), "jwt");
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity))));
        }

        public async Task NotifyUserLogout()
        {
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()))));
        }

        private static DateTimeOffset? GetTokenExpirationDate(string token)
        {
            try
            {
                var tokenParts = token.Split('.');
                if (tokenParts.Length != 3) return null;
                var payloadJson = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(PadBase64(tokenParts[1])));
                var json = JsonSerializer.Deserialize<Dictionary<string, object>>(payloadJson);
                if (json != null && json.TryGetValue("exp", out var expObj) && expObj is JsonElement expElement && expElement.ValueKind == JsonValueKind.Number)
                {
                    var exp = expElement.GetInt64();
                    return DateTimeOffset.FromUnixTimeSeconds(exp);
                }
                return null;
            }
            catch { return null; }
        }

        private static string PadBase64(string base64)
        {
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            return base64;
        }

        private static List<Claim> ParseClaimsFromJwt(string jwt)
        {
            var claims = new List<Claim>();
            if (string.IsNullOrEmpty(jwt)) return claims;

            var payload = jwt.Split('.')[1];
            var jsonBytes = ParseBase64WithoutPadding(payload);
            var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);

            if (keyValuePairs != null)
            {
                foreach (var kvp in keyValuePairs)
                {
                    if (kvp.Value is JsonElement element && element.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in element.EnumerateArray())
                        {
                            claims.Add(new Claim(kvp.Key, item.ToString()));
                        }
                    }
                    else
                    {
                        claims.Add(new Claim(kvp.Key, kvp.Value.ToString()!));
                    }
                }
            }

            // Add standard claims for Identity.Name and NameIdentifier
            var firstNameClaim = claims.FirstOrDefault(c => c.Type == "firstName");
            if (firstNameClaim != null)
                claims.Add(new Claim(ClaimTypes.Name, firstNameClaim.Value));

            var lastNameClaim = claims.FirstOrDefault(c => c.Type == "lastName");
            if (lastNameClaim != null)
                claims.Add(new Claim(ClaimTypes.Surname, lastNameClaim.Value));

            var subClaim = claims.FirstOrDefault(c => c.Type == "sub");
            if (subClaim != null)
                claims.Add(new Claim(ClaimTypes.NameIdentifier, subClaim.Value));

            return claims;
        }

        private static byte[] ParseBase64WithoutPadding(string base64)
        {
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            return Convert.FromBase64String(base64);
        }
    }
}