using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MyBlazorApp;
using MyBlazorApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Register ApiService with BaseUrl from appsettings.json
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"];
if (string.IsNullOrWhiteSpace(apiBaseUrl))
{
    throw new InvalidOperationException("API base URL is not configured.");
}
builder.Services.AddSingleton(new ApiService(apiBaseUrl));

// Register SessionService for state management
builder.Services.AddSingleton<SessionService>();

// Register AttendanceTrackerService for event participation tracking
builder.Services.AddSingleton<AttendanceTrackerService>();

await builder.Build().RunAsync();




