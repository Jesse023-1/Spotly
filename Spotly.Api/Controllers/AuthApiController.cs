using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Spotly.Auth;
using Spotly.Models;
using Spotly.Models.Account;

namespace Spotly.Controllers.Api
{
    [ApiController]
    [Route("api/auth")]
    [Produces("application/json")]
    public class AuthApiController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly ILogger<AuthApiController> _logger;

        public AuthApiController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager,
            ITokenService tokenService, ILogger<AuthApiController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _logger = logger;
        }

        [HttpPost("token")]
        [AllowAnonymous]
        [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Token([FromBody] TokenRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                _logger.LogWarning("API token refused for unknown email {Email}", request.Email);
                return InvalidCredentials();
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
            if (!result.Succeeded)
            {
                _logger.LogWarning("API token refused for user {UserId} (locked out: {LockedOut})", user.Id, result.IsLockedOut);
                return InvalidCredentials();
            }

            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenService.CreateToken(user, roles);
            _logger.LogInformation("API token issued for user {UserId}", user.Id);

            return Ok(new TokenResponse(token.Token, "Bearer", token.ExpiresAtUtc, user.Id, user.Email ?? string.Empty, roles));
        }

        [HttpPost("register")]
        [AllowAnonymous]
        [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName,
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return ValidationProblem(ModelState);
            }

            await _userManager.AddToRoleAsync(user, Roles.Member);
            _logger.LogInformation("New member registered: {UserId}", user.Id);

            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenService.CreateToken(user, roles);
            return Ok(new TokenResponse(token.Token, "Bearer", token.ExpiresAtUtc, user.Id, user.Email ?? string.Empty, roles));
        }

        [HttpGet("me")]
        [Authorize(Policy = Policies.MemberOrAdmin)]
        public IActionResult Me()
        {
            return Ok(new
            {
                userId = User.GetUserId(),
                email = User.Identity?.Name,
                roles = User.Claims.Where(c => c.Type == System.Security.Claims.ClaimTypes.Role).Select(c => c.Value),
            });
        }

        [HttpGet("admin-check")]
        [Authorize(Policy = Policies.AdminOnly)]
        public IActionResult AdminCheck()
        {
            return Ok(new { message = "You are an Admin." });
        }

        private ObjectResult InvalidCredentials() =>
            Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid email or password.");
    }
}
