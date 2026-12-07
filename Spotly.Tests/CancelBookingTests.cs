using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Spotly.Api.Services;
using Spotly.Models;
using Xunit;

namespace Spotly.Tests
{
    // BookingService.CancelAsync against a real (SQLite, in-memory) database.
    // SQLite instead of the EF InMemory provider, because InMemory has no transactions.
    public class CancelBookingTests : IDisposable
    {
        private static readonly DateTime Now = new DateTime(2026, 12, 10, 12, 0, 0);
        private const string Owner = "member-1";

        private readonly SqliteConnection _conn;
        private readonly BookingContext _db;
        private readonly BookingService _service;

        public CancelBookingTests()
        {
            _conn = new SqliteConnection("DataSource=:memory:");
            _conn.Open(); // the database only lives while this connection is open
            var options = new DbContextOptionsBuilder<BookingContext>().UseSqlite(_conn).Options;
            _db = new BookingContext(options);
            _db.Database.EnsureCreated(); // also inserts the seed resources and bookings
            _service = new BookingService(_db);
        }

        public void Dispose()
        {
            _db.Dispose();
            _conn.Dispose();
        }

        private async Task<int> AddBookingAsync(TimeSpan startsIn, BookingStatus status = BookingStatus.Approved)
        {
            var booking = new Booking
            {
                UserId = Owner,
                ResourceId = 1, // "Computer Lab" from the seed
                Start = Now + startsIn,
                End = Now + startsIn + TimeSpan.FromHours(2),
                Status = status,
                CreatedAt = Now.AddDays(-1),
            };
            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();
            _db.ChangeTracker.Clear(); // make the service read it back from the database
            return booking.BookingId;
        }

        private async Task<BookingStatus> StatusOfAsync(int id)
        {
            _db.ChangeTracker.Clear();
            return (await _db.Bookings.AsNoTracking().SingleAsync(b => b.BookingId == id)).Status;
        }

        [Fact]
        public async Task Owner_cancels_25h_before_ok_and_saved_as_cancelled()
        {
            var id = await AddBookingAsync(TimeSpan.FromHours(25));

            var result = await _service.CancelAsync(id, Owner, Now);

            Assert.Equal(BookingResult.Ok, result);
            Assert.Equal(BookingStatus.Cancelled, await StatusOfAsync(id));
        }

        [Fact]
        public async Task Owner_cancels_exactly_24h_before_ok()
        {
            var id = await AddBookingAsync(TimeSpan.FromHours(24));

            Assert.Equal(BookingResult.Ok, await _service.CancelAsync(id, Owner, Now));
        }

        [Fact]
        public async Task Owner_cancels_23h_before_too_late_and_unchanged()
        {
            var id = await AddBookingAsync(TimeSpan.FromHours(23));

            var result = await _service.CancelAsync(id, Owner, Now);

            Assert.Equal(BookingResult.TooLate, result);
            Assert.Equal(BookingStatus.Approved, await StatusOfAsync(id));
        }

        [Fact]
        public async Task Another_user_is_forbidden()
        {
            var id = await AddBookingAsync(TimeSpan.FromHours(48));

            var result = await _service.CancelAsync(id, "member-2", Now);

            Assert.Equal(BookingResult.Forbidden, result);
            Assert.Equal(BookingStatus.Approved, await StatusOfAsync(id));
        }

        [Fact]
        public async Task Unknown_id_is_not_found()
        {
            Assert.Equal(BookingResult.NotFound, await _service.CancelAsync(99999, Owner, Now));
        }

        [Theory]
        [InlineData(BookingStatus.Cancelled)]
        [InlineData(BookingStatus.Rejected)]
        public async Task Cancelled_or_rejected_booking_is_invalid(BookingStatus status)
        {
            var id = await AddBookingAsync(TimeSpan.FromHours(48), status);

            var result = await _service.CancelAsync(id, Owner, Now);

            Assert.Equal(BookingResult.Invalid, result);
            Assert.Equal(status, await StatusOfAsync(id));
        }
    }
}