using System.ComponentModel.DataAnnotations;

namespace Niezken.Models
{
    public class User
    {
        public int Id { get; set; } // Primary Key (VERY IMPORTANT)

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }
    }
}
