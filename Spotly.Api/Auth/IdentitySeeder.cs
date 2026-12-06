using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Spotly.Models;

namespace Spotly.Auth
{
    public class IdentitySeeder
    {
        public record SeedUser(string Id, string Email, string FullName, string[] Roles);

        public static readonly SeedUser[] Users =
        {
            new("admin-1", "admin@spotly.local", "Spotly Admin", new[] { Auth.Roles.Admin, Auth.Roles.Member }),
            new("member-1", "member1@spotly.local", "Alex Member", new[] { Auth.Roles.Member }),
            new("member-2", "member2@spotly.local", "Sam Member", new[] { Auth.Roles.Member }),
            new("member-3", "member3@spotly.local", "Jordan Member", new[] { Auth.Roles.Member }),
        };

        private readonly BookingContext _db;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly ILogger<IdentitySeeder> _logger;

        public IdentitySeeder(BookingContext db, RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager,
            IConfiguration configuration, ILogger<IdentitySeeder> logger)
        {
            _db = db;
            _roleManager = roleManager;
            _userManager = userManager;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            if (_db.Database.IsRelational())
            {
                await _db.Database.MigrateAsync();
            }
            else
            {
                await _db.Database.EnsureCreatedAsync();
            }

            foreach (var role in Auth.Roles.All)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(role));
                    _logger.LogInformation("Created role {Role}", role);
                }
            }

            var password = _configuration["SeedUsers:Password"];
            if (string.IsNullOrWhiteSpace(password))
            {
                _logger.LogWarning("SeedUsers:Password is not set, so the demo users were not created.");
                return;
            }

            foreach (var seed in Users)
            {
                var user = await _userManager.FindByIdAsync(seed.Id);
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        Id = seed.Id,
                        UserName = seed.Email,
                        Email = seed.Email,
                        EmailConfirmed = true,
                        FullName = seed.FullName,
                    };
                    var result = await _userManager.CreateAsync(user, password);
                    if (!result.Succeeded)
                    {
                        _logger.LogError("Could not seed user {Email}: {Errors}", seed.Email,
                            string.Join("; ", result.Errors.Select(e => e.Description)));
                        continue;
                    }
                    _logger.LogInformation("Seeded user {Email}", seed.Email);
                }

                foreach (var role in seed.Roles)
                {
                    if (!await _userManager.IsInRoleAsync(user, role))
                    {
                        await _userManager.AddToRoleAsync(user, role);
                    }
                }
            }
        }
    }
}
