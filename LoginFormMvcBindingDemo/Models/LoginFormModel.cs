using System.ComponentModel.DataAnnotations;
// Form Post
namespace LoginFormMvcBindingDemo.Models
{
    public class LoginFormModel
    {
        [Required]
        public string? Username { get; set; }

        [Required, MinLength(6)]
        public string? Password { get; set; }
    }
}
