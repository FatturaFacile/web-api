// <copyright file="ImportTranslationsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Validates <see cref="ImportTranslationsCommand"/>.</summary>
public sealed class ImportTranslationsCommandValidator : AbstractValidator<ImportTranslationsCommand>
{
    /// <summary>The largest sheet accepted.</summary>
    public const int MaxBytes = 5 * 1024 * 1024;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImportTranslationsCommandValidator"/> class.
    /// </summary>
    public ImportTranslationsCommandValidator()
    {
        _ = RuleFor(c => c.FileName)
            .NotEmpty()
            .Must(n => n?.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) != false || n.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            .WithMessage("The file is a csv or xlsx sheet.")
            .OverridePropertyName("file");
        _ = RuleFor(c => c.Content.Length).InclusiveBetween(1, MaxBytes).OverridePropertyName("file");
    }
}
