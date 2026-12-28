// <copyright file="GetTaxCreditDrawerQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="GetTaxCreditDrawerQuery"/>.</summary>
public sealed class GetTaxCreditDrawerQueryValidator : AbstractValidator<GetTaxCreditDrawerQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetTaxCreditDrawerQueryValidator"/> class.</summary>
    public GetTaxCreditDrawerQueryValidator()
    {
        _ = RuleFor(q => q.On)
            .Must(value => string.IsNullOrEmpty(value) || DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            .OverridePropertyName("on")
            .WithMessage("The on field must match the format Y-m-d.");
    }
}
