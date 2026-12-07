using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Spotly.Api.Controllers;
using Spotly.Api.Services;
using Spotly.Auth;
using Spotly.Models;

namespace Spotly.Tests
{
    public class CalendarTests : IDisposable
    {
        private const int StudyRoom1 = 3;
        private const int ProjectorEpson = 7;

        private static readonly DateTime WeekStart = new(2030, 1, 14);
        private static readonly DateTime WeekEnd = new(2030, 1, 21);

        private readonly TestDb _testDb = new();

        public void Dispose() => _testDb.Dispose();

        private static DateTime Day(int day, int hour) => new(2030, 1, day, hour, 0, 0);

        private async Task<int> AddAsync(int resourceId, DateTime start, DateTime end, BookingStatus status, string userId = "member-1")
        {
            using var db = _testDb.NewContext();
            var booking = new Booking
            {
                ResourceId = resourceId,
                UserId = userId,
                Start = start,
                End = end,
                Status = status,
                CreatedAt = new DateTime(2030, 1, 1)
            };
            db.Bookings.Add(booking);
            await db.SaveChangesAsync();
            return booking.BookingId;
        }

        private async Task<List<CalendarBooking>> GetAsync(string? userId, int? resourceId = null, ResourceCategory? category = null)
        {
            using var db = _testDb.NewContext();
            return await new BookingService(db).GetCalendarAsync(WeekStart, WeekEnd, userId, resourceId, category);
        }

        [Fact]
        public async Task Only_bookings_overlapping_the_range_are_returned()
        {
            var inside = await AddAsync(StudyRoom1, Day(15, 10), Day(15, 12), BookingStatus.Approved);
            var startsBefore = await AddAsync(StudyRoom1, Day(13, 22), Day(14, 9), BookingStatus.Approved);
            var endsAfter = await AddAsync(StudyRoom1, Day(20, 22), Day(21, 2), BookingStatus.Pending);
            await AddAsync(StudyRoom1, Day(13, 9), Day(14, 0), BookingStatus.Approved);
            await AddAsync(StudyRoom1, Day(21, 0), Day(21, 3), BookingStatus.Approved);

            var result = await GetAsync(null);

            Assert.Equal(new[] { startsBefore, inside, endsAfter }, result.Select(b => b.BookingId));
        }

        [Fact]
        public async Task Rejected_and_cancelled_bookings_are_hidden()
        {
            var approved = await AddAsync(StudyRoom1, Day(15, 9), Day(15, 10), BookingStatus.Approved);
            var pending = await AddAsync(StudyRoom1, Day(15, 10), Day(15, 11), BookingStatus.Pending);
            await AddAsync(StudyRoom1, Day(15, 11), Day(15, 12), BookingStatus.Rejected);
            await AddAsync(StudyRoom1, Day(15, 12), Day(15, 13), BookingStatus.Cancelled);

            var result = await GetAsync(null);

            Assert.Equal(new[] { approved, pending }, result.Select(b => b.BookingId));
        }

        [Fact]
        public async Task User_filter_returns_only_that_users_bookings()
        {
            var mine = await AddAsync(StudyRoom1, Day(15, 9), Day(15, 10), BookingStatus.Approved, "member-1");
            await AddAsync(StudyRoom1, Day(15, 10), Day(15, 11), BookingStatus.Pending, "member-2");

            var result = await GetAsync("member-1");

            Assert.Equal(new[] { mine }, result.Select(b => b.BookingId));
        }

        [Fact]
        public async Task Resource_and_category_filters_work()
        {
            var room = await AddAsync(StudyRoom1, Day(15, 9), Day(15, 10), BookingStatus.Approved);
            var projector = await AddAsync(ProjectorEpson, Day(15, 9), Day(15, 10), BookingStatus.Approved);

            Assert.Equal(new[] { projector }, (await GetAsync(null, resourceId: ProjectorEpson)).Select(b => b.BookingId));
            Assert.Equal(new[] { room }, (await GetAsync(null, category: ResourceCategory.Room)).Select(b => b.BookingId));
        }

        [Fact]
        public async Task Calendar_booking_has_resource_and_user_name()
        {
            using (var db = _testDb.NewContext())
            {
                db.Users.Add(new ApplicationUser { Id = "member-1", UserName = "member1@spotly.local", Email = "member1@spotly.local", FullName = "Alex Member" });
                await db.SaveChangesAsync();
            }
            await AddAsync(StudyRoom1, Day(15, 9), Day(15, 10), BookingStatus.Approved);

            var booking = Assert.Single(await GetAsync(null));

            Assert.Equal("Study Room 1", booking.ResourceName);
            Assert.Equal("B201", booking.ResourceCode);
            Assert.Equal(ResourceCategory.Room, booking.Category);
            Assert.Equal("Alex Member", booking.UserName);
        }

        private async Task<List<CalendarBooking>> CallEndpointAsync(string userId, params string[] roles)
        {
            using var db = _testDb.NewContext();
            var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, userId) };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
            var controller = new BookingsController(new BookingService(db), db, new ConfigurationBuilder().Build())
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test")) }
                }
            };

            var result = await controller.Calendar(WeekStart, WeekEnd, null, null);

            return Assert.IsType<List<CalendarBooking>>(Assert.IsType<OkObjectResult>(result).Value);
        }

        [Fact]
        public async Task Member_only_sees_own_bookings_and_admin_sees_all()
        {
            var mine = await AddAsync(StudyRoom1, Day(15, 9), Day(15, 10), BookingStatus.Approved, "member-1");
            var other = await AddAsync(StudyRoom1, Day(15, 10), Day(15, 11), BookingStatus.Pending, "member-2");

            var memberView = await CallEndpointAsync("member-1", Roles.Member);
            var adminView = await CallEndpointAsync("admin-1", Roles.Admin, Roles.Member);

            Assert.Equal(new[] { mine }, memberView.Select(b => b.BookingId));
            Assert.Equal(new[] { mine, other }, adminView.Select(b => b.BookingId));
        }

        [Fact]
        public async Task Invalid_range_is_bad_request()
        {
            using var db = _testDb.NewContext();
            var controller = new BookingsController(new BookingService(db), db, new ConfigurationBuilder().Build())
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "member-1") }, "Test")) }
                }
            };

            Assert.IsType<BadRequestObjectResult>(await controller.Calendar(WeekEnd, WeekStart, null, null));
        }
    }
}
