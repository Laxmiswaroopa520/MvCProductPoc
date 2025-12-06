using System.ComponentModel.DataAnnotations;
using UserPortalValidationsExample.Validations;
namespace UserPortalValidationsExample.ViewModels
{
        public class SignupViewModel
        {
            [Required]
            [NoAdmin]
            public string? Username { get; set; }

            [Required, EmailAddress]
            public string? Email { get; set; }

            [Required, MinLength(6)]
            public string? Password { get; set; }
        }
 }
