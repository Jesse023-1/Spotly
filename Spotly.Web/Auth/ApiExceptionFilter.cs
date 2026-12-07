using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Spotly.Auth
{
    public class ApiExceptionFilter : IAsyncExceptionFilter
    {
        private readonly ITempDataDictionaryFactory _tempDataFactory;
        private readonly ILogger<ApiExceptionFilter> _logger;

        public ApiExceptionFilter(ITempDataDictionaryFactory tempDataFactory, ILogger<ApiExceptionFilter> logger)
        {
            _tempDataFactory = tempDataFactory;
            _logger = logger;
        }

        public async Task OnExceptionAsync(ExceptionContext context)
        {
            if (context.Exception is not HttpRequestException exception)
            {
                return;
            }

            var httpContext = context.HttpContext;
            switch (exception.StatusCode)
            {
                case HttpStatusCode.Unauthorized:
                    await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    _tempDataFactory.GetTempData(httpContext)["Error"] = "Your session has expired. Please log in again.";
                    var returnUrl = HttpMethods.IsGet(httpContext.Request.Method)
                        ? httpContext.Request.Path + httpContext.Request.QueryString
                        : null;
                    context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl });
                    break;
                case HttpStatusCode.Forbidden:
                    context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
                    break;
                case HttpStatusCode.NotFound:
                    context.Result = new NotFoundResult();
                    break;
                default:
                    _logger.LogError(exception, "Call to the Spotly API failed");
                    _tempDataFactory.GetTempData(httpContext)["Error"] = "The booking service is not reachable right now. Please try again in a moment.";
                    context.Result = new RedirectToActionResult("Index", "Home", null);
                    break;
            }
            context.ExceptionHandled = true;
        }
    }
}
