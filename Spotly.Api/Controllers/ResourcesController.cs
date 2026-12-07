using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spotly.Models;

namespace Spotly.Api.Controllers
{
    [Route("api/resources")]
    [ApiController]
    [AllowAnonymous]
    public class ResourcesController : ControllerBase
    {
        private readonly BookingContext _db;
        public ResourcesController(BookingContext db) => _db = db;

        [HttpGet]
        public async Task<ActionResult<List<Resource>>> Get(string? search, ResourceCategory? category, DateTime? date)
        {
            var q = _db.Resources.Where(r => r.IsActive);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                q = q.Where(r => r.Name.ToLower().Contains(term) ||
                    r.Code.ToLower().Contains(term) ||
                    (r.Location != null && r.Location.ToLower().Contains(term)));
            }

            if (category != null) q = q.Where(r => r.Category == category);

            var resources = await q.OrderBy(r => r.Name).ToListAsync();
            if (date == null || resources.Count == 0) return resources;

            var day = date.Value.Date;
            var next = day.AddDays(1);
            var ids = resources.Select(r => r.ResourceId).ToList();
            var bookings = await _db.Bookings
                .Where(b => ids.Contains(b.ResourceId) &&
                    (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Approved) &&
                    b.Start < next && day < b.End)
                .ToListAsync();

            return resources
                .Where(r => !ResourceAvailability.IsFullyBooked(day, bookings.Where(b => b.ResourceId == r.ResourceId)))
                .ToList();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Resource>> GetOne(int id) => await _db.Resources.FindAsync(id) is { }
        r ? r : NotFound();
    }
}
