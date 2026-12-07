using Microsoft.AspNetCore.Authentication.Cookies;
using Spotly.Auth;
using Spotly.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options => options.Filters.Add<ApiExceptionFilter>());
builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.SlidingExpiration = false;
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.MemberOrAdmin, p => p.RequireAuthenticatedUser().RequireRole(Roles.Member, Roles.Admin))
    .AddPolicy(Policies.AdminOnly, p => p.RequireAuthenticatedUser().RequireRole(Roles.Admin));

var apiBaseUrl = new Uri(builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("ApiBaseUrl is not configured."));

builder.Services.AddTransient<ApiTokenHandler>();
builder.Services.AddHttpClient<IAuthApiClient, AuthApiClient>(c => c.BaseAddress = apiBaseUrl);
builder.Services.AddHttpClient<IResourceApiClient, ResourceApiClient>(c => c.BaseAddress = apiBaseUrl)
    .AddHttpMessageHandler<ApiTokenHandler>();
builder.Services.AddHttpClient<IBookingApiClient, BookingApiClient>(c => c.BaseAddress = apiBaseUrl)
    .AddHttpMessageHandler<ApiTokenHandler>();

// Only on Azure, where APPLICATIONINSIGHTS_CONNECTION_STRING is set
if (!string.IsNullOrEmpty(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
{
    builder.Services.AddApplicationInsightsTelemetry();
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStatusCodePagesWithReExecute("/Home/Status/{0}");

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
