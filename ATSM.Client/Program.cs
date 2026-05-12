using ATSM.Client;
using ATSM.Client.Handlers;
using ATSM.Client.Providers;
using ATSM.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;
using Soenneker.Blazor.Floating.Tooltips.Registrars;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");

// Register Auth handler (transient)
builder.Services.AddTransient<AuthTokenHandler>();

// Register Authentication state provider
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<CustomAuthStateProvider>());

// Register Theme service
builder.Services.AddScoped<ThemeClientService>();

// Register Tooltip service
builder.Services.AddFloatingTooltipAsScoped();

// Plain client for authentication (no handler)
builder.Services.AddHttpClient("AuthClient", client =>
{
    client.BaseAddress = new Uri("http://localhost:5026");
});

// Authenticated client for all API calls (with token handler)
builder.Services.AddHttpClient("AuthenticatedClient", client =>
{
    client.BaseAddress = new Uri("http://localhost:5026");
})
.AddHttpMessageHandler<AuthTokenHandler>();

// Register AuthService using the plain client (no handler, avoids recursion)
builder.Services.AddScoped<AuthClientService>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    var client = factory.CreateClient("AuthClient");
    var jsRuntime = sp.GetRequiredService<IJSRuntime>();
    return new AuthClientService(client, jsRuntime);
});

// Register admin service using the authenticated client
builder.Services.AddScoped<ManageClientService>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return new ManageClientService(factory.CreateClient("AuthenticatedClient"));
});

// Register other services using the authenticated client
builder.Services.AddScoped<AttendanceClientService>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return new AttendanceClientService(factory.CreateClient("AuthenticatedClient"));
});
builder.Services.AddScoped<TimesheetClientService>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return new TimesheetClientService(factory.CreateClient("AuthenticatedClient"));
});

builder.Services.AddAuthorizationCore();

await builder.Build().RunAsync();