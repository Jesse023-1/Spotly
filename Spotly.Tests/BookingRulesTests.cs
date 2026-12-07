using Spotly.Models;
using Spotly.Shared.Models;
using Xunit;

namespace Spotly.Tests
{
    // The 24h cancellation rule on its own, no database needed.
    public class BookingRulesTests
    {
        private static readonly DateTime Now = new DateTime(2026, 12, 10, 12, 0, 0);

        [Theory]
        [InlineData(25 * 60, true)]    // 25h ahead
        [InlineData(24 * 60, true)]    // exactly 24h ahead: still allowed ("24 hours or more")
        [InlineData(24 * 60 - 1, false)] // 23h59m ahead
        [InlineData(23 * 60, false)]   // 23h ahead
        [InlineData(-60, false)]       // already started 1h ago
        public void CanCancel_depends_on_time_left(int minutesUntilStart, bool expected)
        {
            var start = Now.AddMinutes(minutesUntilStart);

            Assert.Equal(expected, BookingRules.CanCancel(BookingStatus.Approved, start, Now));
        }

        [Fact]
        public void Pending_booking_far_enough_ahead_can_be_cancelled()
        {
            Assert.True(BookingRules.CanCancel(BookingStatus.Pending, Now.AddHours(72), Now));
        }

        [Theory]
        [InlineData(BookingStatus.Cancelled)]
        [InlineData(BookingStatus.Rejected)]
        public void Cancelled_or_rejected_booking_can_never_be_cancelled(BookingStatus status)
        {
            Assert.False(BookingRules.CanCancel(status, Now.AddHours(72), Now));
        }
    }
}