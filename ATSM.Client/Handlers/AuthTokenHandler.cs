using ATSM.Client.Providers;
using ATSM.Client.Services;
using Microsoft.AspNetCore.Components;
using System.Net;
using System.Net.Http.Headers;

namespace ATSM.Client.Handlers
{
    public class AuthTokenHandler(AuthClientService authService, ILogger<AuthTokenHandler> logger) : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // Clone the request so we can retry with a new token
            var originalRequest = await CloneHttpRequestMessageAsync(request);

            // Attach current token (if any)
            var token = await authService.GetAccessTokenAsync();
            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await base.SendAsync(request, cancellationToken);

            // If 401 and not already a refresh endpoint (avoid infinite loop)
            if (response.StatusCode == HttpStatusCode.Unauthorized &&
                !request.RequestUri!.AbsolutePath.Contains("/auth/refresh"))
            {
                logger.LogInformation("Access token expired. Refreshing...");
                var newToken = await authService.RefreshTokenAsync();
                if (!string.IsNullOrEmpty(newToken))
                {
                    // Retry with the cloned request, attaching new token
                    originalRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newToken);
                    response = await base.SendAsync(originalRequest, cancellationToken);
                }
                else
                {
                    logger.LogWarning("Refresh failed. Redirect to login.");

                    await authService.LogoutAsync();

                    throw new HttpRequestException("Unauthorized and token refresh failed.", null, HttpStatusCode.Unauthorized);
                }
            }

            return response;
        }

        // Extension method to clone HttpRequestMessage
        private static async Task<HttpRequestMessage> CloneHttpRequestMessageAsync(HttpRequestMessage original)
        {
            var clone = new HttpRequestMessage(original.Method, original.RequestUri);
            foreach (var header in original.Headers)
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
            if (original.Content != null)
            {
                var contentStream = new MemoryStream();
                await original.Content.CopyToAsync(contentStream);
                contentStream.Position = 0;
                clone.Content = new StreamContent(contentStream);
                foreach (var header in original.Content.Headers)
                    clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
            return clone;
        }
    }
}