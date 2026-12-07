using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spotly.Auth;
using Spotly.Models;
using Spotly.Api.Services;

namespace Spotly.Api.Controllers
{
    [ApiController]
    [Authorize(Policy = Policies.AdminOnly)]
    [Route("api/admin")]
    public class AdminBookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly BookingContext _db;
        private readonly ILogger<AdminBookingsController> _logger;

        public AdminBookingsController(
            IBookingService bookingService,
            BookingContext db,
            ILogger<AdminBookingsController> logger)
        {
            _bookingService = bookingService;
            _db = db;
            _logger = logger;
        }

        // GET: api/admin/bookings?status=
        [HttpGet("bookings")]
        public async Task<IActionResult> Get(BookingStatus? status)
        {
            var q = _db.Bookings.AsQueryable();

            if (status != null)
            {
                q = q.Where(b => b.Status == status);
            }

            var bookings = await q
                .Include(b => b.Resource)
                .OrderBy(b => b.Start)
                .ToListAsync();

            return Ok(bookings);
        }

        // POST: api/admin/bookings/{id}/approve
        [HttpPost("bookings/{id:int}/approve")]
        public async Task<IActionResult> Approve(int id)
        {
            var result = await _bookingService.ApproveAsync(id);

            _logger.LogInformation(
    "Admin {AdminId} requested approval of booking {BookingId} with result {Result}",
    User.GetUserId(), id, result);

            return result switch
            {
                BookingResult.Ok =>
                    NoContent(),

                BookingResult.NotFound =>
                    NotFound(),

                BookingResult.Conflict =>
                    Conflict("Slot already taken"),

                _ => StatusCode(500)
            };
        }

        // POST: api/admin/bookings/{id}/reject
        [HttpPost("bookings/{id:int}/reject")]
        public async Task<IActionResult> Reject(int id)
        {
            var result = await _bookingService.RejectAsync(id);

            _logger.LogInformation(
    "Admin {AdminId} requested rejection of booking {BookingId} with result {Result}",
    User.GetUserId(), id, result);

            return result switch
            {
                BookingResult.Ok =>
                    NoContent(),

                BookingResult.NotFound =>
                    NotFound(),

                _ => StatusCode(500)
            };
        }

        // GET: api/admin/calendar?from=&to=
        [HttpGet("calendar")]
        public async Task<IActionResult> Calendar(
            DateTime from, DateTime to)
        {
            if (to <= from)
                return BadRequest("Invalid date range.");

            var bookings = await _db.Bookings
                .Where(b => b.Start < to && from < b.End)
                .Include(b => b.Resource)
                .OrderBy(b => b.Start)
                .ToListAsync();

            return Ok(bookings);
        }
    }
}