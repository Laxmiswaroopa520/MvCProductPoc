//Entity for Database(3)
using System.ComponentModel.DataAnnotations;
using UserPortalValidationsExample.Validations;
namespace UserPortalValidationsExample.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, MinLength(3)]
        public string Username { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, MinLength(6)]
        public string Password { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}