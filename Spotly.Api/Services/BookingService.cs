using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Spotly.Models;
using Spotly.Shared.Models;
using System.Data;
using System.Security.Cryptography.X509Certificates;


namespace Spotly.Api.Services
{
    public enum BookingResult { Ok, NotFound, Conflict, Invalid, TooLate, Forbidden }
    
    public interface IBookingService
    {
        Task<(BookingResult, Booking?)> CreateAsync(Booking booking);
        Task<BookingResult> CancelAsync(int bookingId, string userId, DateTime now);
        Task<BookingResult> ApproveAsync(int bookingId);
        Task<BookingResult> RejectAsync(int bookingId);
        Task<List<CalendarBooking>> GetCalendarAsync(DateTime from, DateTime to, string? userId, int? resourceId = null, ResourceCategory? category = null);
    }
    public class BookingService: IBookingService
    {


        private readonly BookingContext _db;
        private readonly ILogger<BookingService> _logger;

        public BookingService(BookingContext db, ILogger<BookingService>? logger = null)
        {
            _db = db;
            _logger = logger ?? NullLogger<BookingService>.Instance;
        }

        //Two bookings overlap when each starts before the other ends.
        // Touching edges (10:00-11:00 and 11:00-12:00) do NOT overlap.
        public static bool Overlaps(DateTime aStart, DateTime aEnd, DateTime bStart, DateTime bEnd) => 
            aStart < bEnd && bStart < aEnd;

        private Task<bool> HasConflictAsync(int resourceId, DateTime start, DateTime end, int? ignoreId = null) =>
            _db.Bookings.AnyAsync(b =>
            b.ResourceId == resourceId &&
            b.BookingId != ignoreId &&
            (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Approved) &&
            b.Start < end && start < b.End);

        public async Task<(BookingResult, Booking?)> CreateAsync(Booking booking)
        {
            if (booking.End <= booking.Start)
            {
                _logger.LogWarning(
                    "Booking refused for user {UserId} on resource {ResourceId}: end {End} is not after start {Start}",
                    booking.UserId, booking.ResourceId, booking.End, booking.Start);
                return (BookingResult.Invalid, null);
            }

            if (!await _db.Resources.AnyAsync(r => r.ResourceId == booking.ResourceId && r.IsActive))
            {
                _logger.LogWarning(
                    "Booking refused for user {UserId}: resource {ResourceId} is missing or inactive",
                    booking.UserId, booking.ResourceId);
                return (BookingResult.NotFound, null);
            }

            // Serializable isolation protects the overlap check and insert.
            await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                if (await HasConflictAsync(booking.ResourceId, booking.Start, booking.End))
                {
                    _logger.LogWarning(
                        "Double booking blocked for user {UserId} on resource {ResourceId} from {Start} to {End}",
                        booking.UserId, booking.ResourceId, booking.Start, booking.End);
                    return (BookingResult.Conflict, null);
                }

                booking.Status = BookingStatus.Pending;
                if (booking.CreatedAt == default) booking.CreatedAt = DateTime.UtcNow;

                _db.Bookings.Add(booking);
                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                _logger.LogInformation(
                    "Booking {BookingId} created by user {UserId} for resource {ResourceId} from {Start} to {End}",
                    booking.BookingId, booking.UserId, booking.ResourceId, booking.Start, booking.End);
                return (BookingResult.Ok, booking);
            }
            catch (Exception ex) when (ex is DbUpdateException || ex is Microsoft.Data.SqlClient.SqlException)
            {
                _logger.LogError(ex,
                    "Database error while creating a booking for user {UserId} on resource {ResourceId}",
                    booking.UserId, booking.ResourceId);
                return (BookingResult.Conflict, null);
            }
        }

        public async Task<BookingResult> CancelAsync(int bookingId, string userId, DateTime now)
        {
            var booking = await _db.Bookings.FindAsync(bookingId);

            if (booking == null)
            {
                _logger.LogWarning(
                    "Cancellation failed: booking {BookingId} was not found for user {UserId}",
                    bookingId, userId);
                return BookingResult.NotFound;
            }

            if (booking.UserId != userId)
            {
                _logger.LogWarning(
                    "User {UserId} attempted to cancel booking {BookingId} owned by another user",
                    userId, bookingId);
                return BookingResult.Forbidden;
            }

            if (!booking.BlocksSlot)
            {
                _logger.LogInformation(
                    "Cancellation refused for booking {BookingId} with status {Status}",
                    bookingId, booking.Status);
                return BookingResult.Invalid;
            }

            if (!BookingRules.CanCancel(booking.Status, booking.Start, now))
            {
                _logger.LogInformation(
                    "Cancellation deadline passed for booking {BookingId} starting at {Start}",
                    bookingId, booking.Start);
                return BookingResult.TooLate;
            }

            booking.Status = BookingStatus.Cancelled;
            await _db.SaveChangesAsync();

            _logger.LogInformation(
                "Booking {BookingId} cancelled by user {UserId} for resource {ResourceId}",
                bookingId, userId, booking.ResourceId);
            return BookingResult.Ok;
        }

        public async Task<BookingResult> ApproveAsync(int bookingId)
        {
            var booking = await _db.Bookings.FindAsync(bookingId);

            if (booking == null)
            {
                _logger.LogWarning(
                    "Approval failed because booking {BookingId} was not found",
                    bookingId);
                return BookingResult.NotFound;
            }

            var clash = await _db.Bookings.AnyAsync(other =>
                other.ResourceId == booking.ResourceId &&
                other.BookingId != booking.BookingId &&
                other.Status == BookingStatus.Approved &&
                other.Start < booking.End && booking.Start < other.End);

            if (clash)
            {
                _logger.LogWarning(
                    "Approval blocked for booking {BookingId} on resource {ResourceId} because it overlaps an approved booking",
                    bookingId, booking.ResourceId);
                return BookingResult.Conflict;
            }

            booking.Status = BookingStatus.Approved;
            await _db.SaveChangesAsync();

            _logger.LogInformation(
                "Booking {BookingId} approved for user {UserId} on resource {ResourceId} from {Start} to {End}",
                bookingId, booking.UserId, booking.ResourceId, booking.Start, booking.End);
            return BookingResult.Ok;
        }

        public async Task<BookingResult> RejectAsync(int bookingId)
        {
            var booking = await _db.Bookings.FindAsync(bookingId);

            if (booking == null)
            {
                _logger.LogWarning(
                    "Rejection failed because booking {BookingId} was not found",
                    bookingId);
                return BookingResult.NotFound;
            }

            booking.Status = BookingStatus.Rejected;
            await _db.SaveChangesAsync();

            _logger.LogInformation(
                "Booking {BookingId} rejected for user {UserId} on resource {ResourceId}",
                bookingId, booking.UserId, booking.ResourceId);
            return BookingResult.Ok;
        }

        public async Task<List<CalendarBooking>> GetCalendarAsync(DateTime from, DateTime to, string? userId, int? resourceId = null, ResourceCategory? category = null)
        {
            var q = _db.Bookings.Where(b =>
                (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Approved) &&
                b.Start < to && from < b.End);

            if (userId != null) q = q.Where(b => b.UserId == userId);
            if (resourceId != null) q = q.Where(b => b.ResourceId == resourceId);
            if (category != null) q = q.Where(b => b.Resource!.Category == category);

            return await q
                .OrderBy(b => b.Start)
                .Select(b => new CalendarBooking
                {
                    BookingId = b.BookingId,
                    ResourceId = b.ResourceId,
                    ResourceName = b.Resource!.Name,
                    ResourceCode = b.Resource!.Code,
                    Category = b.Resource!.Category,
                    UserId = b.UserId,
                    UserName = _db.Users.Where(u => u.Id == b.UserId).Select(u => u.FullName ?? u.Email).FirstOrDefault(),
                    Start = b.Start,
                    End = b.End,
                    Status = b.Status
                })
                .ToListAsync();
        }
    }
}
