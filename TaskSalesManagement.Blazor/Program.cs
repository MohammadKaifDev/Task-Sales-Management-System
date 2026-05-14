// Program.cs – Verified working Blazor Server .NET 8 setup

using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Syncfusion.Blazor;
using TaskSalesManagement.Blazor.Configuration;
using TaskSalesManagement.Blazor.Helpers;
using TaskSalesManagement.Blazor.Pages.Auth;
using TaskSalesManagement.Blazor.Services;
using TaskSalesManagement.Blazor.Services.Interfaces;
using TaskSalesManagement.Blazor.State;

var builder = WebApplication.CreateBuilder(args);

// ── 1. RAZOR PAGES + BLAZOR SERVER ────────────────────────────
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// ── 2. CONFIGURATION BINDING ───────────────────────────────────
builder.Services.Configure<ApiSettings>(
    builder.Configuration.GetSection("ApiSettings"));

builder.Services.Configure<AppSettings>(
    builder.Configuration.GetSection("AppSettings"));

builder.Services.Configure<SyncfusionSettings>(
    builder.Configuration.GetSection("SyncfusionSettings"));

// ── 3. SYNCFUSION LICENSE ──────────────────────────────────────
var syncfusionKey = builder.Configuration["Syncfusion:LicenseKey"];

Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(syncfusionKey);

builder.Services.AddSyncfusionBlazor();


// Replace this line in Program.cs:
builder.Services.AddScoped<HttpService>();

Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1JGaF5cXGpCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdlWXxfc3VRQ2BfVEB0WkVWYEs=");

// ── 4. HTTP CLIENT ─────────────────────────────────────────────
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]
    ?? "https://localhost:7021/api/";

builder.Services.AddHttpClient("TaskSalesApiClient", client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback =
        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
});

// ── 5. PROTECTED BROWSER STORAGE ──────────────────────────────
//builder.Services.AddProtectedBrowserStorage();

// ── 6. AUTHENTICATION ──────────────────────────────────────────
builder.Services.AddAuthorizationCore(options =>
{
    options.AddPolicy("AdminOnly",
        p => p.RequireRole("Admin"));
    options.AddPolicy("AdminOrUser",
        p => p.RequireRole("Admin", "User"));
});

builder.Services.AddScoped<AppAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(
    sp => sp.GetRequiredService<AppAuthStateProvider>());

// ── 7. APPLICATION STATE ───────────────────────────────────────
builder.Services.AddScoped<AppState>();

// ── 8. HELPERS ─────────────────────────────────────────────────
builder.Services.AddScoped<TokenHelper>();
builder.Services.AddScoped<HttpService>();

// ── 9. SERVICES ────────────────────────────────────────────────
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddScoped<IFeedbackService, FeedbackService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// ── 10. LOGGING ────────────────────────────────────────────────
builder.Logging.AddConsole();

var app = builder.Build();

// ── 11. MIDDLEWARE PIPELINE ────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();       // Serves wwwroot (css, js, images)
app.UseRouting();

// ── 12. ENDPOINTS ──────────────────────────────────────────────
app.MapBlazorHub();                      // SignalR hub for Blazor
app.MapFallbackToPage("/_Host");         // All routes → _Host.cshtml

app.Run();