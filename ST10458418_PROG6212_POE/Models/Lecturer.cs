using System.ComponentModel.DataAnnotations;

namespace ST10458418_PROG6212_POE.Models
{
    public class Lecturer
    {
        [Key]
        public int LecturerId { get; set; }

        [Required, MaxLength(200)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Role: Lecturer, Coordinator, Admin
        public string Role { get; set; } = "Lecturer";
    }
}
