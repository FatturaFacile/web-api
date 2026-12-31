// <copyright file="UpdateLocaleSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Validates <see cref="UpdateLocaleSettingsCommand"/>.</summary>
public sealed class UpdateLocaleSettingsCommandValidator : AbstractValidator<UpdateLocaleSettingsCommand>
{
    private static readonly string[] DecimalSeparators = [".", ","];
    private static readonly string[] ThousandsSeparators = ["'", ".", ",", " ", string.Empty];
    private static readonly string[] DatePatterns = ["dd.MM.yyyy", "dd/MM/yyyy", "yyyy-MM-dd"];

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateLocaleSettingsCommandValidator"/> class.
    /// </summary>
    public UpdateLocaleSettingsCommandValidator()
    {
        _ = RuleFor(c => c.ActiveLocales)
            .NotEmpty()
            .Must(codes => codes is null || (codes.All(LocaleCodes.IsSupported) && new HashSet<string>(codes, StringComparer.Ordinal).Count == codes.Count))
            .WithMessage("The locales must be supported and distinct.")
            .OverridePropertyName("active_locales");
        _ = RuleFor(c => c.DefaultLocale)
            .NotEmpty()
            .Must((c, code) => c.ActiveLocales?.Contains(code, StringComparer.Ordinal) != false)
            .WithMessage("The default locale must be one of the active locales.")
            .OverridePropertyName("default_locale");
        _ = RuleFor(c => c.DateFormat).Must(f => f is null || DatePatterns.Contains(f, StringComparer.Ordinal)).WithMessage("The date format is not supported.").OverridePropertyName("date_format");
        _ = RuleFor(c => c.NumberFormat)
            .Must(f => f is null || (DecimalSeparators.Contains(f.DecimalSeparator, StringComparer.Ordinal)
                && ThousandsSeparators.Contains(f.ThousandsSeparator, StringComparer.Ordinal)
                && !string.Equals(f.DecimalSeparator, f.ThousandsSeparator, StringComparison.Ordinal)))
            .WithMessage("The separators are not supported or equal.")
            .OverridePropertyName("number_format");
    }
}
