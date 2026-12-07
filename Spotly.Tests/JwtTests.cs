using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Spotly.Auth;
using Spotly.Models;

namespace Spotly.Tests
{
    public class JwtTests
    {
        private const string Key = "test-signing-key-that-is-long-enough-1234";

        private static ServiceProvider BuildServices(string environment = "Development", string key = Key)
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["Jwt:Key"] = key })
                .Build();
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSpotlyAuth(config, new HostingEnvironment { EnvironmentName = environment });
            return services.BuildServiceProvider();
        }

        private static async Task<TokenValidationResult> ValidateAsync(ServiceProvider services, string token)
        {
            var options = services.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>().Get(JwtBearerDefaults.AuthenticationScheme);
            return await options.TokenHandlers.Single().ValidateTokenAsync(token, options.TokenValidationParameters);
        }

        private static AccessToken CreateToken(TimeProvider clock, params string[] roles)
        {
            var options = Options.Create(new JwtOptions { Key = Key });
            var user = new ApplicationUser { Id = "member-1", UserName = "member1@spotly.local", Email = "member1@spotly.local" };
            return new JwtTokenService(options, clock).CreateToken(user, roles);
        }

        [Fact]
        public async Task Token_HasUserIdAndRoles()
        {
            using var services = BuildServices();
            var token = CreateToken(TimeProvider.System, Roles.Member);

            var result = await ValidateAsync(services, token.Token);

            Assert.True(result.IsValid);
            var user = new ClaimsPrincipal(result.ClaimsIdentity);
            Assert.Equal("member-1", user.GetUserId());
            Assert.True(user.IsInRole(Roles.Member));
            Assert.False(user.IsInRole(Roles.Admin));
        }

        [Fact]
        public async Task ExpiredToken_IsRejected()
        {
            using var services = BuildServices();
            var token = CreateToken(new FixedClock(DateTimeOffset.UtcNow.AddHours(-2)), Roles.Member);

            var result = await ValidateAsync(services, token.Token);

            Assert.False(result.IsValid);
            Assert.IsType<SecurityTokenExpiredException>(result.Exception);
        }

        [Fact]
        public async Task TokenSignedWithOtherKey_IsRejected()
        {
            using var services = BuildServices(key: "a-completely-different-signing-key-5678");
            var token = CreateToken(TimeProvider.System, Roles.Admin);

            var result = await ValidateAsync(services, token.Token);

            Assert.False(result.IsValid);
        }

        [Fact]
        public void MissingKey_OutsideDevelopment_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => BuildServices(Environments.Production, key: ""));
        }

        private class FixedClock : TimeProvider
        {
            private readonly DateTimeOffset _now;
            public FixedClock(DateTimeOffset now) => _now = now;
            public override DateTimeOffset GetUtcNow() => _now;
        }
    }
}
