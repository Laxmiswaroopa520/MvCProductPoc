//uses MinWords Custom validations
using System.ComponentModel.DataAnnotations;
using UserPortalValidationsExample.Validations;
namespace UserPortalValidationsExample.Models
{
    public class ContactModel
    {
        [Required]
        public string? FullName { get; set; }

        [Required,EmailAddress]             //specifies a data field that must contain a valid email address for a user or record.
        public string? Email { get; set; }

        [Required]
        [MinWords(5)]       //custom
        public string Message { get; set; }

    }
}
