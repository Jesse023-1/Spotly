using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spotly.Auth;
using Spotly.Models;
using Spotly.Services;

namespace Spotly.Controllers
{
    [Route("/[controller]")]
    [Authorize(Policy = Policies.MemberOrAdmin)]
    public class CalendarController : Controller
    {
        private readonly IBookingApiClient _bookings;
        private readonly IResourceApiClient _resources;
        private readonly IConfiguration _configuration;

        public CalendarController(IBookingApiClient bookings, IResourceApiClient resources, IConfiguration configuration)
        {
            _bookings = bookings;
            _resources = resources;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? view, DateTime? date, ResourceCategory? category, int? resourceId)
        {
            var today = CampusTime.Now(_configuration[CampusTime.ConfigKey]).Date;
            var model = CalendarViewModel.ForRange(view == "month", date ?? today, today);

            model.Category = category;
            model.ResourceId = resourceId;
            model.IsAdmin = User.IsInRole(Roles.Admin);
            model.Resources = await _resources.GetAllAsync(category: category);
            model.Bookings = await _bookings.GetCalendarAsync(model.From, model.To, resourceId, category);
            model.BuildDays();

            return View(model);
        }
    }
}
