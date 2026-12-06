using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace Spotly.Models

{
    public enum BookingStatus
    {
        Pending,
        Approved,
        Rejected,
        Cancelled
    }
    public class Booking

    {

        [Key]
        public int BookingId { get; set; }

        [Required]
        [StringLength(450)]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int ResourceId { get; set; }

        public Resource? Resource { get; set; }

        [Required(ErrorMessage = "Please enter a start time.")]
        public DateTime Start { get; set; }

        [Required(ErrorMessage = "Please enter an end time.")]
        public DateTime End { get; set; }

        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public DateTime CreatedAt { get; set; }

        public bool BlocksSlot => Status == BookingStatus.Pending || Status == BookingStatus.Approved;

    }
}
