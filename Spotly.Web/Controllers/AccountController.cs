using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spotly.Auth;
using Spotly.Models.Account;
using Spotly.Services;

namespace Spotly.Controllers
{
    public class AccountController : Controller
    {
        private const string ApiUnavailableMessage = "The booking service is not reachable right now. Please try again in a moment.";

        private readonly IAuthApiClient _authApi;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IAuthApiClient authApi, ILogger<AccountController> logger)
        {
            _authApi = authApi;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            TokenResponse? token;
            try
            {
                token = await _authApi.RequestTokenAsync(model.Email, model.Password);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not reach the API to log in");
                ModelState.AddModelError(string.Empty, ApiUnavailableMessage);
                return View(model);
            }

            if (token == null)
            {
                _logger.LogWarning("Login failed for {Email}", model.Email);
                ModelState.AddModelError(string.Empty, "Invalid email or password. After 5 failed attempts the account is locked for a few minutes.");
                return View(model);
            }

            await SignInWithApiTokenAsync(token, model.RememberMe);
            _logger.LogInformation("User {UserId} logged in", token.UserId);
            TempData["Success"] = "Welcome back! You're logged in.";

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return LocalRedirect(model.ReturnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var request = new RegisterRequest
            {
                FullName = model.FullName,
                Email = model.Email,
                Password = model.Password,
            };

            HttpResponseMessage response;
            try
            {
                response = await _authApi.RegisterAsync(request);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not reach the API to register");
                ModelState.AddModelError(string.Empty, ApiUnavailableMessage);
                return View(model);
            }

            using (response)
            {
                if (!response.IsSuccessStatusCode)
                {
                    await ApiErrors.AddToModelStateAsync(response, ModelState, "Your account could not be created.");
                    return View(model);
                }

                var token = await response.Content.ReadFromJsonAsync<TokenResponse>();
                if (token == null)
                {
                    ModelState.AddModelError(string.Empty, "Your account could not be created.");
                    return View(model);
                }

                _logger.LogInformation("New member registered: {UserId}", token.UserId);
                await SignInWithApiTokenAsync(token, isPersistent: false);
            }
            TempData["Success"] = "Welcome to Spotly! Your account is ready, so you can start booking.";
            TempData["SuccessLinkUrl"] = Url.Content("~/Resource");
            TempData["SuccessLinkText"] = "Browse resources";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Success"] = "You've been logged out.";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied(string? returnUrl = null)
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View();
        }

        private async Task SignInWithApiTokenAsync(TokenResponse token, bool isPersistent)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, token.UserId),
                new(ClaimTypes.Name, token.Email),
                new(ClaimTypes.Email, token.Email),
            };
            claims.AddRange(token.Roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);

            var properties = new AuthenticationProperties
            {
                IsPersistent = isPersistent,
                ExpiresUtc = token.ExpiresAtUtc,
            };
            properties.StoreTokens(new[]
            {
                new AuthenticationToken { Name = ApiTokenHandler.AccessTokenName, Value = token.AccessToken },
                new AuthenticationToken { Name = "expires_at", Value = token.ExpiresAtUtc.ToString("o") },
            });

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), properties);
        }
    }
}
