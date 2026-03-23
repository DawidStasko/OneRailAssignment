using System.ComponentModel.DataAnnotations;

namespace SharedUtilities.CustomValidationAttributes;


public class NotNullOrWhiteSpaceAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
        {
            return new ValidationResult(ErrorMessage ?? "This field cannot be null, empty, or just whitespaces.");
        }

        return ValidationResult.Success;
    }
}