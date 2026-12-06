using Microsoft.EntityFrameworkCore;
using Spotly.Auth;
using Spotly.Models;
using Spotly.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<BookingContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("BookingDB")));
builder.Services.AddScoped<IBookingService, BookingService>();

builder.Services.AddSpotlyAuth(builder.Configuration, builder.Environment);

if (!string.IsNullOrEmpty(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
    builder.Services.AddApplicationInsightsTelemetry();

var app = builder.Build();

// Migrates the DB + creates roles and demo users (replaces the old Migrate() block)
await app.InitializeDatabaseAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();