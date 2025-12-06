//server-side validations
using System.ComponentModel.DataAnnotations;
using static System.Collections.Specialized.BitVector32;
namespace UserPortalValidationsExample.Validations
{
    public class MinWordsAttribute : ValidationAttribute
    {
        private readonly int _wordCount;

        public MinWordsAttribute(int count)
        {
            _wordCount = count;
        }

        protected override ValidationResult IsValid(object value, ValidationContext context)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            int words = value.ToString().Split(' ').Length;

            if (words < _wordCount)
                return new ValidationResult($"Message must contain at least {_wordCount} words.");

            return ValidationResult.Success;

        }

    }

}
