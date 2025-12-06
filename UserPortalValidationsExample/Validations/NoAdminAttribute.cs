//custom server-side
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace UserPortalValidationsExample.Validations
{
    public class NoAdminAttribute : ValidationAttribute, IClientModelValidator
    {
        public override bool IsValid(object value)
        {
            if (value == null)
                return true;        ////if valueis null also it returns true because we are only checking for no admit attribute.

            string username = value.ToString().ToLower();

            if (username.Contains("admin"))
                return false;

            return true;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} cannot contain the word 'admin'.";
        }

        // Client-side validation
        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes["data-val"] = "true";
            context.Attributes["data-val-noadmin"] = FormatErrorMessage(context.ModelMetadata.GetDisplayName());
        }
    }
}
