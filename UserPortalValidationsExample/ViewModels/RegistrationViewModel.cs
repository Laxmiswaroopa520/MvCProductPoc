using System.ComponentModel.DataAnnotations;
using UserPortalValidationsExample.Validations;
namespace UserPortalValidationsExample.ViewModels
{
    public class RegistrationViewModel
    {
        [Required, StringLength(50)]
        [NoAdmin(ErrorMessage ="donot enter admin name")]
        public string? FullName { get; set; }

        [Required, EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        [Required, MinLength(6)]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required]
        [Compare("Password", ErrorMessage = "Passwords must match.")]
        [DataType(DataType.Password)]
        public string? ConfirmPassword { get; set; }
    }
}
