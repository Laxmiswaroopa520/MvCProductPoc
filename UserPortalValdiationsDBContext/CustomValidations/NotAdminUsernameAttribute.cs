using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace UserPortalValdiationsDBContext.CustomValidations
{
    public class NotAdminUsernameAttribute : ValidationAttribute, IClientModelValidator
    {
        public NotAdminUsernameAttribute()
        {
            ErrorMessage = "Username cannot be admin, root, or system.";
        }

        public override bool IsValid(object value)
        {
            if (value == null) return true;

            string val = value.ToString().ToLower();

            return val != "admin" && val != "root" && val != "system";
        }

        // -----------------------------
        // CLIENT-SIDE VALIDATION SUPPORT
        // -----------------------------
        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes["data-val"] = "true";
            context.Attributes["data-val-notadmin"] = ErrorMessage;
        }
    }
}
