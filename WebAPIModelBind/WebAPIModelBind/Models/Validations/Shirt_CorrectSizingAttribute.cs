using System.ComponentModel.DataAnnotations;

namespace WebAPIModelBind.Models.Validations
{
    public class Shirt_CorrectSizingAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var shirt = validationContext.ObjectInstance as Shirt;

            if(shirt != null && !string.IsNullOrWhiteSpace(shirt.Gender))
            {
                if(shirt.Gender.Equals("men", StringComparison.OrdinalIgnoreCase) && shirt.size < 8)
                {
                    return new ValidationResult("For men's shirts, the size must be 8 or above.");
                }
                else if(shirt.Gender.Equals("women", StringComparison.OrdinalIgnoreCase) && shirt.size < 6)
                {
                    return new ValidationResult("For women's shirts, the size must be 6 or above");
                }
            }

            return ValidationResult.Success;
        }
    }
}
