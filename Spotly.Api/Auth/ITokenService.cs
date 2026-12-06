using Spotly.Models;

namespace Spotly.Auth
{
    public record AccessToken(string Token, DateTime ExpiresAtUtc);

    public interface ITokenService
    {
        AccessToken CreateToken(ApplicationUser user, IEnumerable<string> roles);
    }
}
