using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Spotly.Models;

namespace Spotly.Auth
{
    public static class AuthSetup
    {
        public const string SmartScheme = "CookieOrJwt";

        public static IServiceCollection AddSpotlyAuth(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
        {
            services
                .AddIdentity<ApplicationUser, IdentityRole>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                    options.Password.RequiredLength = 8;
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                    options.SignIn.RequireConfirmedAccount = false;
                })
                .AddEntityFrameworkStores<BookingContext>()
                .AddDefaultTokenProviders();

            var jwtSection = configuration.GetSection(JwtOptions.SectionName);
            var jwt = jwtSection.Get<JwtOptions>() ?? new JwtOptions();
            if (string.IsNullOrWhiteSpace(jwt.Key))
            {
                if (!environment.IsDevelopment())
                {
                    throw new InvalidOperationException(
                        "Jwt:Key is not configured. Set it in Azure Key Vault (secret 'Jwt--Key') or as the App Service setting 'Jwt__Key'.");
                }
                jwt.Key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
            }
            if (Encoding.UTF8.GetByteCount(jwt.Key) < 32)
            {
                throw new InvalidOperationException("Jwt:Key must be at least 32 characters long.");
            }
            services.Configure<JwtOptions>(o =>
            {
                jwtSection.Bind(o);
                o.Key = jwt.Key;
            });

            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.Cookie.Name = "Spotly.Auth";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.ExpireTimeSpan = TimeSpan.FromMinutes(jwt.ExpiryMinutes);
                options.SlidingExpiration = false;

                options.Events.OnRedirectToLogin = context => RedirectOrStatus(context, StatusCodes.Status401Unauthorized);
                options.Events.OnRedirectToAccessDenied = context => RedirectOrStatus(context, StatusCodes.Status403Forbidden);
            });

            services
                .AddAuthentication(options =>
                {
                    options.DefaultScheme = SmartScheme;
                    options.DefaultAuthenticateScheme = SmartScheme;
                    options.DefaultChallengeScheme = SmartScheme;
                    options.DefaultForbidScheme = SmartScheme;
                })
                .AddPolicyScheme(SmartScheme, "Cookie or JWT", options =>
                {
                    options.ForwardDefaultSelector = context =>
                    {
                        var authHeader = context.Request.Headers.Authorization.ToString();
                        if (authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                            || context.Request.Path.StartsWithSegments("/api"))
                        {
                            return JwtBearerDefaults.AuthenticationScheme;
                        }
                        return IdentityConstants.ApplicationScheme;
                    };
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwt.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwt.Audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromSeconds(30),
                    };
                });

            services.AddAuthorizationBuilder()
                .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
                .AddPolicy(Policies.MemberOrAdmin, p => p.RequireAuthenticatedUser().RequireRole(Roles.Member, Roles.Admin))
                .AddPolicy(Policies.AdminOnly, p => p.RequireAuthenticatedUser().RequireRole(Roles.Admin));

            services.AddSingleton(TimeProvider.System);
            services.AddScoped<ITokenService, JwtTokenService>();
            services.AddScoped<IdentitySeeder>();

            services.AddHttpContextAccessor();
            services.AddTransient<ApiTokenHandler>();
            services.AddHttpClient("SpotlyApi", (sp, client) =>
                {
                    var baseUrl = configuration["Api:BaseUrl"];
                    if (!string.IsNullOrWhiteSpace(baseUrl))
                    {
                        client.BaseAddress = new Uri(baseUrl);
                    }
                })
                .AddHttpMessageHandler<ApiTokenHandler>();

            return services;
        }

        private static Task RedirectOrStatus(RedirectContext<CookieAuthenticationOptions> context, int statusCode)
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = statusCode;
            }
            else
            {
                context.Response.Redirect(context.RedirectUri);
            }
            return Task.CompletedTask;
        }

        public static async Task InitializeDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var seeder = scope.ServiceProvider.GetRequiredService<IdentitySeeder>();
            await seeder.SeedAsync();
        }
    }
}
