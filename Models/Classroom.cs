using System.ComponentModel.DataAnnotations;

namespace Spotly.Models
{
    
    public class Classroom
    {
        [Key]
        public int ClassroomId { get; set; }

        [Required(ErrorMessage = "Please enter a classroom name.")]
        public string ClassroomName { get; set; }

        [Required(ErrorMessage = "Please enter a classroom number.")]
        public string ClassroomNumber { get; set; }

        [Required(ErrorMessage = "Please choose a classroom type.")]
        public string ClassroomType { get; set; }

    }
}
