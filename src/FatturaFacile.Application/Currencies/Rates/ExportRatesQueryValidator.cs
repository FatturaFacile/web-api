// <copyright file="ExportRatesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>Validates an export.</summary>
public sealed class ExportRatesQueryValidator : AbstractValidator<ExportRatesQuery>
{
    private static readonly string[] Formats = ["csv", "xlsx"];

    /// <summary>Initializes a new instance of the <see cref="ExportRatesQueryValidator"/> class.</summary>
    public ExportRatesQueryValidator()
    {
        _ = RuleFor(q => q.From).NotEmpty().IsoDay().OverridePropertyName("from");
        _ = RuleFor(q => q.To)
            .NotEmpty()
            .IsoDay()
            .Must((q, to) => to is null || q.From is null || string.CompareOrdinal(to, q.From) >= 0)
            .WithMessage("The to date must be a date after or equal to from.")
            .OverridePropertyName("to");
        _ = RuleFor(q => q.Format).Must(f => f is null || Formats.Contains(f, StringComparer.Ordinal)).WithMessage("The format is csv or xlsx.").OverridePropertyName("format");
    }
}
