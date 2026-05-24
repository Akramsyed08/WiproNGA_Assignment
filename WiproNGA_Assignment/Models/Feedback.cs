using System.ComponentModel.DataAnnotations;

namespace WiproNGA_Assignment.Models
{
    public class Feedback
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public int Rating { get; set; }

        public string? Comments { get; set; }
    }
}