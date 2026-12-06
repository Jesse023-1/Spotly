using System.ComponentModel.DataAnnotations;

namespace Spotly.Models.Account
{
    public class TokenRequest
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email is not a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;
    }

    public record TokenResponse(string AccessToken, string TokenType, DateTime ExpiresAtUtc, string UserId, string Email, IList<string> Roles);
}
