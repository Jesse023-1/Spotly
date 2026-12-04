using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace Spotly.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }

        public Student Student{ get; set; }

        [ForeignKey("Classroom")]
        public int ClassroomId { get; set; }

        public Classroom Classroom { get; set; }

        public string? Equipment { get; set; }

        [Required(ErrorMessage = "Please enter a booking date.")]
        public DateTime BookedDate { get; set; }

    }
}
