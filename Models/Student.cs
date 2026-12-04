using System.ComponentModel.DataAnnotations;

namespace Spotly.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Please enter your first name.")]
        public string StudentFirstName { get; set; }
        [Required(ErrorMessage = "Please enter your last name.")]
        public string StudentLastName { get; set; }
    }
}
