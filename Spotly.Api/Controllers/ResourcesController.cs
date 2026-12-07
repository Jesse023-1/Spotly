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
            if (!string.IsNullOrWhiteSpace(search)) q = q.Where(r => r.Name.Contains(search) ||
            r.Code.Contains(search));
            if (category != null) q = q.Where(r => r.Category == category);
            if (date != null)
            {
                var day = date.Value.Date;
                var next = day.AddDays(1);
                q = q.Where(r => !_db.Bookings.Any(b => b.ResourceId == r.ResourceId &&
                b.Status == BookingStatus.Approved && b.Start < next && day < b.End));
            } return await q.OrderBy(r => r.Name).ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Resource>> GetOne(int id) => await _db.Resources.FindAsync(id) is { }
        r ? r : NotFound();
    }
}
