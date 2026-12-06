using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Spotly.Models
{
    public class ApplicationUser : IdentityUser
    {
        [StringLength(100)]
        public string? FullName { get; set; }
    }
}
