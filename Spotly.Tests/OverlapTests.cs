using Spotly.Api.Services;

namespace Spotly.Tests
{
    public class OverlapTests
    {
        private static DateTime At(int hour, int minute = 0) => new(2030, 1, 15, hour, minute, 0);

        [Fact]
        public void Overlapping_ranges_overlap()
        {
            Assert.True(BookingService.Overlaps(At(10), At(12), At(11), At(13)));
        }

        [Fact]
        public void Touching_edges_do_not_overlap()
        {
            Assert.False(BookingService.Overlaps(At(10), At(11), At(11), At(12)));
            Assert.False(BookingService.Overlaps(At(11), At(12), At(10), At(11)));
        }

        [Fact]
        public void Separate_ranges_do_not_overlap()
        {
            Assert.False(BookingService.Overlaps(At(8), At(9), At(14), At(15)));
        }

        [Fact]
        public void Range_inside_another_overlaps()
        {
            Assert.True(BookingService.Overlaps(At(9), At(17), At(10), At(11)));
            Assert.True(BookingService.Overlaps(At(10), At(11), At(9), At(17)));
        }

        [Fact]
        public void Same_range_overlaps()
        {
            Assert.True(BookingService.Overlaps(At(10), At(11), At(10), At(11)));
        }
    }
}
