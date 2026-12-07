using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spotly.Auth;
using Spotly.Models;
using Spotly.Api.Services;

namespace Spotly.Api.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    [Authorize(Policy = Policies.MemberOrAdmin)]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly BookingContext _db;
        private readonly IConfiguration _configuration;

        public BookingsController(
            IBookingService bookingService,
            BookingContext db,
            IConfiguration configuration)
        {
            _bookingService = bookingService;
            _db = db;
            _configuration = configuration;
        }

        private DateTime CampusNow => CampusTime.Now(_configuration[CampusTime.ConfigKey]);

        // POST: api/bookings
        [HttpPost]
        public async Task<IActionResult> Create(Booking booking)
        {
            var userId = User.GetUserId();

            if (userId == null)
                return Unauthorized();

            booking.BookingId = 0;
            booking.UserId = userId;
            booking.Resource = null;
            booking.CreatedAt = CampusNow;

            var (result, createdBooking) =
                await _bookingService.CreateAsync(booking);

            return result switch
            {
                BookingResult.Ok =>
                    StatusCode(201, createdBooking),

                BookingResult.Invalid =>
                    BadRequest("Invalid booking."),

                BookingResult.NotFound =>
                    BadRequest("Resource not found or inactive."),

                BookingResult.Conflict =>
                    Conflict("Slot already taken"),

                _ => StatusCode(500)
            };
        }

        // GET: api/bookings/mine
        [HttpGet("mine")]
        public async Task<IActionResult> GetMine()
        {
            var userId = User.GetUserId();

            if (userId == null)
                return Unauthorized();

            var bookings = await _db.Bookings
                .Where(b => b.UserId == userId)
                .Include(b => b.Resource)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return Ok(bookings);
        }

        // GET: api/bookings/calendar?from=&to=
        [HttpGet("calendar")]
        public async Task<IActionResult> Calendar(DateTime from, DateTime to, int? resourceId, ResourceCategory? category)
        {
            var userId = User.GetUserId();

            if (userId == null)
                return Unauthorized();

            if (to <= from || (to - from).TotalDays > 62)
                return BadRequest("Invalid date range.");

            var ownerId = User.IsInRole(Roles.Admin) ? null : userId;

            var bookings = await _bookingService.GetCalendarAsync(
                from, to, ownerId, resourceId, category);

            return Ok(bookings);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOne(int id)
        {
            var userId = User.GetUserId();

            if (userId == null)
                return Unauthorized();

            var booking = await _db.Bookings
                .Include(b => b.Resource)
                .SingleOrDefaultAsync(b => b.BookingId == id);

            if (booking == null)
                return NotFound();

            if (booking.UserId != userId && !User.IsInRole(Roles.Admin))
                return Forbid();

            return Ok(booking);
        }

        // DELETE: api/bookings/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.GetUserId();

            if (userId == null)
                return Unauthorized();

            var result = await _bookingService.CancelAsync(
                id, userId, CampusNow);

            return result switch
            {
                BookingResult.Ok =>
                    NoContent(),

                BookingResult.NotFound =>
                    NotFound(),

                BookingResult.Forbidden =>
                    Forbid(),

                BookingResult.TooLate =>
                    Conflict("Bookings can only be cancelled 24 hours or more before they start."),

                BookingResult.Invalid =>
                    Conflict("This booking is already cancelled or rejected."),

                _ => StatusCode(500)
            };
        }
    }
}