//Uses custom NoAdmin Validation(server-side validation)
using System.ComponentModel.DataAnnotations;
using UserPortalValidationsExample.Validations;
namespace UserPortalValidationsExample.Models
{
    public class SignupModel
    {
        [Required, StringLength(40)]
        [NoAdmin]       //custom server-side validation
        public string? Username { get; set; }

        [Required, EmailAddress]
        public string? Email { get; set; }

        [Required, MinLength(6)]
        public string? Password { get; set; }

        [Required, Compare("Password")]
        public string? ConfirmPassword { get; set; }
    }
}