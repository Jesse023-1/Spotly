using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Spotly.Api.Services;
using Spotly.Models;

namespace Spotly.Tests
{
    public class ConcurrencyTests : IDisposable
    {
        private readonly string _path = Path.Combine(Path.GetTempPath(), $"spotly-{Guid.NewGuid():N}.db");

        private BookingContext NewContext() =>
            new(new DbContextOptionsBuilder<BookingContext>()
                .UseSqlite($"Data Source={_path};Pooling=False;Default Timeout=30")
                .Options);

        public void Dispose()
        {
            SqliteConnection.ClearAllPools();
            File.Delete(_path);
        }

        [Fact]
        public async Task Two_requests_for_the_same_slot_at_once_only_one_wins()
        {
            using (var setup = NewContext())
                setup.Database.EnsureCreated();

            var start = new DateTime(2030, 2, 1, 10, 0, 0);

            async Task<BookingResult> BookAsync(string userId)
            {
                await Task.Yield();
                using var db = NewContext();
                var (result, _) = await new BookingService(db).CreateAsync(new Booking
                {
                    ResourceId = 3,
                    UserId = userId,
                    Start = start,
                    End = start.AddHours(1)
                });
                return result;
            }

            var results = await Task.WhenAll(BookAsync("member-1"), BookAsync("member-2"));

            Assert.Single(results, r => r == BookingResult.Ok);
            Assert.Single(results, r => r == BookingResult.Conflict);

            using var check = NewContext();
            Assert.Equal(1, await check.Bookings.CountAsync(b => b.ResourceId == 3 && b.Start == start));
        }
    }
}
