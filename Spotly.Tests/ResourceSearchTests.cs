using Spotly.Api.Controllers;
using Spotly.Models;

namespace Spotly.Tests
{
    public class ResourceSearchTests : IDisposable
    {
        private const int StudyRoom1 = 3;
        private const int StudyRoom2 = 4;
        private const int ConferenceRoom = 12;

        private static readonly DateTime Day = new(2030, 1, 15);

        private readonly TestDb _testDb = new();

        public void Dispose() => _testDb.Dispose();

        private static DateTime At(int hour, int day = 15) => new(2030, 1, day, hour, 0, 0);

        private async Task AddAsync(int resourceId, DateTime start, DateTime end, BookingStatus status)
        {
            using var db = _testDb.NewContext();
            db.Bookings.Add(new Booking
            {
                ResourceId = resourceId,
                UserId = "member-1",
                Start = start,
                End = end,
                Status = status,
                CreatedAt = new DateTime(2030, 1, 1)
            });
            await db.SaveChangesAsync();
        }

        private async Task<List<Resource>> SearchAsync(string? search = null, ResourceCategory? category = null, DateTime? date = null)
        {
            using var db = _testDb.NewContext();
            var result = await new ResourcesController(db).Get(search, category, date);
            return result.Value!;
        }

        [Fact]
        public async Task No_filters_returns_every_active_resource_sorted_by_name()
        {
            var result = await SearchAsync();

            Assert.Equal(21, result.Count);
            Assert.DoesNotContain(result, r => r.ResourceId == ConferenceRoom);
            Assert.Equal(result.Select(r => r.Name).OrderBy(n => n), result.Select(r => r.Name));
        }

        [Theory]
        [InlineData("study room", new[] { "Study Room 1", "Study Room 2", "Study Room 3" })]
        [InlineData("LAP-0", new[] { "Laptop Dell Latitude", "Laptop MacBook Air" })]
        [InlineData("prj-02", new[] { "Projector BenQ" })]
        [InlineData("  library  ", new[] { "Study Room 1", "Study Room 2", "Study Room 3" })]
        public async Task Search_matches_name_code_or_location_ignoring_case(string search, string[] expected)
        {
            var result = await SearchAsync(search);

            Assert.Equal(expected, result.Select(r => r.Name));
        }

        [Fact]
        public async Task Search_never_returns_inactive_resources()
        {
            var result = await SearchAsync("conference");

            Assert.Empty(result);
        }

        [Fact]
        public async Task Search_with_no_match_returns_empty_list()
        {
            var result = await SearchAsync("swimming pool");

            Assert.Empty(result);
        }

        [Fact]
        public async Task Category_filter_only_returns_that_category()
        {
            var result = await SearchAsync(category: ResourceCategory.Lab);

            Assert.Equal(
                new[] { "Biology Lab", "Chemistry Lab", "Computer Lab", "Media Lab", "Networking Lab", "Physics Lab" },
                result.Select(r => r.Name));
        }

        [Fact]
        public async Task Search_and_category_are_combined()
        {
            var result = await SearchAsync("building c", ResourceCategory.Lab);

            Assert.Equal(new[] { "Biology Lab", "Chemistry Lab", "Media Lab", "Physics Lab" }, result.Select(r => r.Name));
        }

        [Fact]
        public async Task Resource_with_a_short_booking_is_still_available_that_day()
        {
            await AddAsync(StudyRoom1, At(10), At(12), BookingStatus.Approved);

            var result = await SearchAsync(category: ResourceCategory.Room, date: Day);

            Assert.Contains(result, r => r.ResourceId == StudyRoom1);
        }

        [Fact]
        public async Task Resource_booked_for_the_whole_day_is_hidden()
        {
            await AddAsync(StudyRoom1, At(0), At(0, 16), BookingStatus.Approved);

            var result = await SearchAsync(category: ResourceCategory.Room, date: Day);

            Assert.DoesNotContain(result, r => r.ResourceId == StudyRoom1);
            Assert.Contains(result, r => r.ResourceId == StudyRoom2);
        }

        [Fact]
        public async Task Back_to_back_bookings_that_cover_the_day_hide_the_resource()
        {
            await AddAsync(StudyRoom1, At(20, 14), At(9), BookingStatus.Approved);
            await AddAsync(StudyRoom1, At(9), At(15), BookingStatus.Pending);
            await AddAsync(StudyRoom1, At(15), At(8, 16), BookingStatus.Approved);

            var result = await SearchAsync(date: Day);

            Assert.DoesNotContain(result, r => r.ResourceId == StudyRoom1);
        }

        [Fact]
        public async Task A_gap_between_bookings_keeps_the_resource_available()
        {
            await AddAsync(StudyRoom1, At(0), At(12), BookingStatus.Approved);
            await AddAsync(StudyRoom1, At(13), At(0, 16), BookingStatus.Approved);

            var result = await SearchAsync(date: Day);

            Assert.Contains(result, r => r.ResourceId == StudyRoom1);
        }

        [Theory]
        [InlineData(BookingStatus.Rejected)]
        [InlineData(BookingStatus.Cancelled)]
        public async Task Rejected_and_cancelled_bookings_do_not_block_the_day(BookingStatus status)
        {
            await AddAsync(StudyRoom1, At(0), At(0, 16), status);

            var result = await SearchAsync(date: Day);

            Assert.Contains(result, r => r.ResourceId == StudyRoom1);
        }

        [Fact]
        public async Task Full_day_booking_on_another_day_does_not_hide_the_resource()
        {
            await AddAsync(StudyRoom1, At(0, 14), At(0), BookingStatus.Approved);
            await AddAsync(StudyRoom1, At(0, 16), At(0, 17), BookingStatus.Approved);

            var result = await SearchAsync(date: Day);

            Assert.Contains(result, r => r.ResourceId == StudyRoom1);
        }

        [Fact]
        public async Task All_filters_work_together()
        {
            await AddAsync(StudyRoom2, At(0), At(0, 16), BookingStatus.Approved);

            var result = await SearchAsync("study", ResourceCategory.Room, Day.AddHours(14));

            Assert.Equal(new[] { "Study Room 1", "Study Room 3" }, result.Select(r => r.Name));
        }

        [Fact]
        public void Overlapping_bookings_that_leave_no_gap_count_as_fully_booked()
        {
            var bookings = new[]
            {
                new Booking { Start = At(6), End = At(0, 16), Status = BookingStatus.Approved },
                new Booking { Start = At(0), End = At(8), Status = BookingStatus.Pending }
            };

            Assert.True(ResourceAvailability.IsFullyBooked(Day, bookings));
        }

        [Fact]
        public void A_day_with_no_bookings_is_not_fully_booked()
        {
            Assert.False(ResourceAvailability.IsFullyBooked(Day, Array.Empty<Booking>()));
        }
    }
}