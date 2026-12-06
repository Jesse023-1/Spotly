using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Spotly.Models;

namespace Spotly.Auth
{
    public static class AuthSetup
    {
        public static IServiceCollection AddSpotlyAuth(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
        {
            // Identity without cookies: users, roles, password checks
            services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.SignIn.RequireConfirmedAccount = false;
            })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<BookingContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders();

            var jwtSection = configuration.GetSection(JwtOptions.SectionName);
            var jwt = jwtSection.Get<JwtOptions>() ?? new JwtOptions();
            if (string.IsNullOrWhiteSpace(jwt.Key))
            {
                if (!environment.IsDevelopment())
                    throw new InvalidOperationException("Jwt:Key is not configured. Set the App Service setting 'Jwt__Key' (Key Vault reference).");
                jwt.Key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
            }
            if (Encoding.UTF8.GetByteCount(jwt.Key) < 32)
                throw new InvalidOperationException("Jwt:Key must be at least 32 characters long.");

            services.Configure<JwtOptions>(o => { jwtSection.Bind(o); o.Key = jwt.Key; });

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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
            return services;
        }

        public static async Task InitializeDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<IdentitySeeder>().SeedAsync();
        }
    }
}