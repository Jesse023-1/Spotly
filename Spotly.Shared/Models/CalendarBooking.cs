namespace Spotly.Models
{
    public class CalendarBooking
    {
        public int BookingId { get; set; }
        public int ResourceId { get; set; }
        public string ResourceName { get; set; } = string.Empty;
        public string ResourceCode { get; set; } = string.Empty;
        public ResourceCategory Category { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public BookingStatus Status { get; set; }
    }
}
