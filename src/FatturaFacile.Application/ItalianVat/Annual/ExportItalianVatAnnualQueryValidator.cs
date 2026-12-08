// <copyright file="ExportItalianVatAnnualQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// Rules of the export format.
/// </summary>
public sealed class ExportItalianVatAnnualQueryValidator : AbstractValidator<ExportItalianVatAnnualQuery>
{
    private static readonly string[] Formats = ["xml", "pdf", "json"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportItalianVatAnnualQueryValidator"/> class.
    /// </summary>
    public ExportItalianVatAnnualQueryValidator()
    {
        _ = RuleFor(q => q.Format)
                .Must(format => format is null || Formats.Contains(format, StringComparer.Ordinal))
                .WithMessage("The selected format is invalid.")
                .OverridePropertyName("format");
    }
}
