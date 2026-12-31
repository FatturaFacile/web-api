// <copyright file="ImportOverridesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Validates <see cref="ImportOverridesCommand"/>.</summary>
public sealed class ImportOverridesCommandValidator : AbstractValidator<ImportOverridesCommand>
{
    private static readonly string[] Formats = ["json", "csv", "xliff"];
    private static readonly string[] Extensions = [".json", ".xlf", ".xliff", ".xml", ".csv", ".txt"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ImportOverridesCommandValidator"/> class.
    /// </summary>
    public ImportOverridesCommandValidator()
    {
        _ = RuleFor(c => c.FileName)
            .NotEmpty()
            .Must(n => n is null || Extensions.Contains(Path.GetExtension(n), StringComparer.OrdinalIgnoreCase))
            .WithMessage("The file is a json, xliff or csv file.")
            .OverridePropertyName("file");
        _ = RuleFor(c => c.Content.Length).InclusiveBetween(1, ImportTranslationsCommandValidator.MaxBytes).OverridePropertyName("file");
        _ = RuleFor(c => c.Format).Must(f => f is null || Formats.Contains(f, StringComparer.Ordinal)).WithMessage("The format is json, csv or xliff.");
    }
}
