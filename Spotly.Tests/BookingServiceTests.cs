using Microsoft.EntityFrameworkCore;
using Spotly.Api.Services;
using Spotly.Models;

namespace Spotly.Tests
{
    public class BookingServiceTests : IDisposable
    {
        private const int StudyRoom1 = 3;
        private const int StudyRoom2 = 4;
        private const int InactiveRoom = 12;

        private readonly TestDb _testDb = new();

        public void Dispose() => _testDb.Dispose();

        private static DateTime At(int hour, int minute = 0) => new(2030, 1, 15, hour, minute, 0);

        private static Booking NewBooking(int resourceId, DateTime start, DateTime end, string userId = "member-1") =>
            new() { ResourceId = resourceId, UserId = userId, Start = start, End = end };

        private async Task<Booking> AddAsync(Booking booking, BookingStatus status)
        {
            using var db = _testDb.NewContext();
            booking.Status = status;
            booking.CreatedAt = new DateTime(2030, 1, 1);
            db.Bookings.Add(booking);
            await db.SaveChangesAsync();
            return booking;
        }

        private async Task<BookingStatus> StatusOfAsync(int bookingId)
        {
            using var db = _testDb.NewContext();
            return (await db.Bookings.SingleAsync(b => b.BookingId == bookingId)).Status;
        }

        [Fact]
        public async Task Create_free_slot_is_ok_and_pending()
        {
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            var (result, booking) = await service.CreateAsync(NewBooking(StudyRoom1, At(10), At(11)));

            Assert.Equal(BookingResult.Ok, result);
            Assert.NotNull(booking);
            Assert.Equal(BookingStatus.Pending, await StatusOfAsync(booking!.BookingId));
        }

        [Theory]
        [InlineData(BookingStatus.Pending)]
        [InlineData(BookingStatus.Approved)]
        public async Task Create_overlapping_same_resource_is_conflict(BookingStatus existingStatus)
        {
            await AddAsync(NewBooking(StudyRoom1, At(10), At(12), "member-2"), existingStatus);
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            var (result, booking) = await service.CreateAsync(NewBooking(StudyRoom1, At(11), At(13)));

            Assert.Equal(BookingResult.Conflict, result);
            Assert.Null(booking);
        }

        [Fact]
        public async Task Create_same_time_other_resource_is_ok()
        {
            await AddAsync(NewBooking(StudyRoom1, At(10), At(12), "member-2"), BookingStatus.Approved);
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            var (result, _) = await service.CreateAsync(NewBooking(StudyRoom2, At(10), At(12)));

            Assert.Equal(BookingResult.Ok, result);
        }

        [Fact]
        public async Task Create_touching_existing_booking_is_ok()
        {
            await AddAsync(NewBooking(StudyRoom1, At(10), At(11), "member-2"), BookingStatus.Approved);
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            var (result, _) = await service.CreateAsync(NewBooking(StudyRoom1, At(11), At(12)));

            Assert.Equal(BookingResult.Ok, result);
        }

        [Theory]
        [InlineData(BookingStatus.Cancelled)]
        [InlineData(BookingStatus.Rejected)]
        public async Task Create_over_cancelled_or_rejected_booking_is_ok(BookingStatus existingStatus)
        {
            await AddAsync(NewBooking(StudyRoom1, At(10), At(12), "member-2"), existingStatus);
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            var (result, _) = await service.CreateAsync(NewBooking(StudyRoom1, At(10), At(12)));

            Assert.Equal(BookingResult.Ok, result);
        }

        [Fact]
        public async Task Create_end_before_start_is_invalid()
        {
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            var (result, booking) = await service.CreateAsync(NewBooking(StudyRoom1, At(12), At(10)));

            Assert.Equal(BookingResult.Invalid, result);
            Assert.Null(booking);
        }

        [Fact]
        public async Task Create_end_equal_to_start_is_invalid()
        {
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            var (result, _) = await service.CreateAsync(NewBooking(StudyRoom1, At(10), At(10)));

            Assert.Equal(BookingResult.Invalid, result);
        }

        [Fact]
        public async Task Create_on_inactive_resource_is_not_found()
        {
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            var (result, _) = await service.CreateAsync(NewBooking(InactiveRoom, At(10), At(11)));

            Assert.Equal(BookingResult.NotFound, result);
        }

        [Fact]
        public async Task Cancel_25h_before_is_ok()
        {
            var now = At(9);
            var booking = await AddAsync(NewBooking(StudyRoom1, now.AddHours(25), now.AddHours(26)), BookingStatus.Approved);
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            var result = await service.CancelAsync(booking.BookingId, "member-1", now);

            Assert.Equal(BookingResult.Ok, result);
            Assert.Equal(BookingStatus.Cancelled, await StatusOfAsync(booking.BookingId));
        }

        [Fact]
        public async Task Cancel_23h_before_is_too_late()
        {
            var now = At(9);
            var booking = await AddAsync(NewBooking(StudyRoom1, now.AddHours(23), now.AddHours(24)), BookingStatus.Approved);
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            var result = await service.CancelAsync(booking.BookingId, "member-1", now);

            Assert.Equal(BookingResult.TooLate, result);
            Assert.Equal(BookingStatus.Approved, await StatusOfAsync(booking.BookingId));
        }

        [Fact]
        public async Task Cancel_exactly_24h_before_is_ok()
        {
            var now = At(9);
            var booking = await AddAsync(NewBooking(StudyRoom1, now.AddHours(24), now.AddHours(25)), BookingStatus.Pending);
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            var result = await service.CancelAsync(booking.BookingId, "member-1", now);

            Assert.Equal(BookingResult.Ok, result);
        }

        [Theory]
        [InlineData("2030-01-14T12:00:00Z", BookingResult.Ok)]
        [InlineData("2030-01-14T15:00:00Z", BookingResult.TooLate)]
        public async Task Cancel_uses_campus_time_not_utc(string utcNow, BookingResult expected)
        {
            var booking = await AddAsync(NewBooking(StudyRoom1, At(9), At(10)), BookingStatus.Approved);
            var campusNow = CampusTime.FromUtc(DateTime.Parse(utcNow).ToUniversalTime(), "America/Toronto");
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            var result = await service.CancelAsync(booking.BookingId, "member-1", campusNow);

            Assert.Equal(expected, result);
        }

        [Fact]
        public async Task Cancel_someone_elses_booking_is_forbidden()
        {
            var now = At(9);
            var booking = await AddAsync(NewBooking(StudyRoom1, now.AddDays(3), now.AddDays(3).AddHours(1), "member-2"), BookingStatus.Approved);
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            var result = await service.CancelAsync(booking.BookingId, "member-1", now);

            Assert.Equal(BookingResult.Forbidden, result);
            Assert.Equal(BookingStatus.Approved, await StatusOfAsync(booking.BookingId));
        }

        [Fact]
        public async Task Cancel_unknown_booking_is_not_found()
        {
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            var result = await service.CancelAsync(99999, "member-1", At(9));

            Assert.Equal(BookingResult.NotFound, result);
        }

        [Fact]
        public async Task Approve_overlapping_an_approved_booking_is_conflict()
        {
            await AddAsync(NewBooking(StudyRoom1, At(10), At(12), "member-2"), BookingStatus.Approved);
            var pending = await AddAsync(NewBooking(StudyRoom1, At(11), At(13)), BookingStatus.Pending);
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            var result = await service.ApproveAsync(pending.BookingId);

            Assert.Equal(BookingResult.Conflict, result);
            Assert.Equal(BookingStatus.Pending, await StatusOfAsync(pending.BookingId));
        }

        [Fact]
        public async Task Approve_without_overlap_is_ok()
        {
            await AddAsync(NewBooking(StudyRoom1, At(8), At(10), "member-2"), BookingStatus.Approved);
            await AddAsync(NewBooking(StudyRoom2, At(10), At(12), "member-2"), BookingStatus.Approved);
            var pending = await AddAsync(NewBooking(StudyRoom1, At(10), At(12)), BookingStatus.Pending);
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            var result = await service.ApproveAsync(pending.BookingId);

            Assert.Equal(BookingResult.Ok, result);
            Assert.Equal(BookingStatus.Approved, await StatusOfAsync(pending.BookingId));
        }

        [Fact]
        public async Task Approve_unknown_booking_is_not_found()
        {
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            Assert.Equal(BookingResult.NotFound, await service.ApproveAsync(99999));
        }

        [Fact]
        public async Task Reject_sets_status_to_rejected()
        {
            var pending = await AddAsync(NewBooking(StudyRoom1, At(10), At(12)), BookingStatus.Pending);
            using var db = _testDb.NewContext();
            var service = new BookingService(db);

            Assert.Equal(BookingResult.Ok, await service.RejectAsync(pending.BookingId));
            Assert.Equal(BookingStatus.Rejected, await StatusOfAsync(pending.BookingId));
        }
    }
}
