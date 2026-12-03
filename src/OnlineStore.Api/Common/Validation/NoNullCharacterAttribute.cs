using System.ComponentModel.DataAnnotations;

namespace OnlineStore.Api.Common.Validation;

/// <summary>
/// PostgreSQL text/varchar не приймають NUL (U+0000). Відхиляємо на API з 400.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class NoNullCharacterAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string text || text.Length == 0)
        {
            return ValidationResult.Success;
        }

        return text.Contains('\0')
            ? new ValidationResult("The field must not contain null characters.")
            : ValidationResult.Success;
    }
}