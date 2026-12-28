// <copyright file="ExportTranslationsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Validates <see cref="ExportTranslationsQuery"/>.</summary>
public sealed class ExportTranslationsQueryValidator : AbstractValidator<ExportTranslationsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExportTranslationsQueryValidator"/> class.
    /// </summary>
    public ExportTranslationsQueryValidator()
    {
        _ = RuleFor(q => q.Locales)
            .NotEmpty()
            .Must(codes => codes.All(LocaleCodes.IsSupported) && new HashSet<string>(codes, StringComparer.Ordinal).Count == codes.Count)
            .WithMessage("The locales must be supported and distinct.")
            .OverridePropertyName("locales");
        _ = RuleFor(q => q.Format).Must(f => f is null || string.Equals(f, "xlsx", StringComparison.Ordinal) || string.Equals(f, "csv", StringComparison.Ordinal)).WithMessage("The format is xlsx or csv.").OverridePropertyName("format");
    }
}
