using System.ComponentModel.DataAnnotations;
using UserPortalValidationsExample.Validations;
namespace UserPortalValidationsExample.Models
{
    public class RegistrationModel
    {
        [Required, StringLength(50)]
        [NoAdmin(ErrorMessage ="no admin")]
        public string? FullName { get; set; }

        [Required, StringLength(50)]
        [NoAdmin(ErrorMessage = "no admin")]
        public string Username { get; set; }

        [Required, EmailAddress]
        public string? Email { get; set; }

        [Required, MinLength(6)]
        public string? Password { get; set; }

        [Compare("Password", ErrorMessage = "Passwords must match")]
        public string? ConfirmPassword { get; set; }
    }
}
