namespace Spotly.Models
{
    public static class ResourceAvailability
    {
        public static bool IsFullyBooked(DateTime day, IEnumerable<Booking> bookings)
        {
            var free = day.Date;
            var end = free.AddDays(1);

            foreach (var booking in bookings.Where(b => b.BlocksSlot).OrderBy(b => b.Start))
            {
                if (booking.Start > free) return false;
                if (booking.End > free) free = booking.End;
                if (free >= end) return true;
            }

            return free >= end;
        }
    }
}
