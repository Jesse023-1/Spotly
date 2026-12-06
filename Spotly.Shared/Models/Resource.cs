using System.ComponentModel.DataAnnotations;

namespace Spotly.Models
{
    public enum ResourceCategory
    {
        Room,
        Lab,
        Equipment
    }

    public class Resource
    {
        [Key]
        public int ResourceId { get; set; }

        [Required(ErrorMessage = "Please enter a name.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a code.")]
        [StringLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose a category.")]
        public ResourceCategory Category { get; set; }

        [StringLength(100)]
        public string? Location { get; set; }

        [Range(1, 500)]
        public int? Capacity { get; set; }

        public bool IsActive { get; set; } = true;
    }
}