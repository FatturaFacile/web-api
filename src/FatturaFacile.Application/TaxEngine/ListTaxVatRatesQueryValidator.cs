// <copyright file="ListTaxVatRatesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.TaxEngine;
using FluentValidation;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Validates <see cref="ListTaxVatRatesQuery"/>.</summary>
public sealed class ListTaxVatRatesQueryValidator : AbstractValidator<ListTaxVatRatesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListTaxVatRatesQueryValidator"/> class.</summary>
    public ListTaxVatRatesQueryValidator()
    {
        _ = RuleFor(q => q.Country).MaximumLength(5);
        _ = RuleFor(q => q.Category)
            .Must(v => TaxCategories.All.Contains(v, StringComparer.Ordinal))
            .When(q => !string.IsNullOrEmpty(q.Category))
            .WithMessage("The selected category is invalid.");
        _ = RuleFor(q => q.OnDate)
            .Must(v => DateOnly.TryParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            .When(q => !string.IsNullOrEmpty(q.OnDate))
            .WithMessage("The on date field must match the format Y-m-d.");
        _ = RuleFor(q => q.Search).MaximumLength(80);
    }
}
