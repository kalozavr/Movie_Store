using System.ComponentModel.DataAnnotations;
using Task6.Services;

namespace Task6.Controllers;

public class KnownLocaleAttribute : ValidationAttribute
{
    public KnownLocaleAttribute()
    {
        ErrorMessage = "Unknown locale";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var localeCatalog = validationContext.GetRequiredService<LocaleCatalog>();
        var locale = value as string;

        if (locale != null && !localeCatalog.HasLocale(locale))
        {
            return new ValidationResult(ErrorMessage);
        }

        return ValidationResult.Success;
    }
}
