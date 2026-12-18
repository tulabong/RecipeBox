using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;

namespace RecipeBox.Validations;

public class PositiveIntegerValidation : ValidationAttribute
{
    public bool AllowZero { get; set; } = false;
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is int intValue && intValue > 0)
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(ErrorMessage ?? "Valoarea trebuie să fie un număr întreg pozitiv (mai mare decât 0).");

    }
}

