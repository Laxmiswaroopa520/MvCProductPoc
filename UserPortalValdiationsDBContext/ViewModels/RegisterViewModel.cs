//use new custom validations
using System.ComponentModel.DataAnnotations;
using UserPortalValdiationsDBContext.CustomValidations;
namespace UserPortalValdiationsDBContext.ViewModels
{
    public class RegisterViewModel
    {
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
