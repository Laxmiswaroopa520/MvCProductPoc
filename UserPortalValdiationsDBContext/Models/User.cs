using System.ComponentModel.DataAnnotations;
using UserPortalValdiationsDBContext.CustomValidations;

namespace UserPortalValdiationsDBContext.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [NotAdminUsername]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [MinAge(18)]
        public int Age { get; set; }

        [PhoneNumber]
        [NoSequentialDigits]
        public string Phone { get; set; }
    }
}
