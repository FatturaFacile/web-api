// <copyright file="CalculateMonthlyAccrualsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using FluentValidation;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Validates <see cref="CalculateMonthlyAccrualsCommand"/>.</summary>
public sealed class CalculateMonthlyAccrualsCommandValidator : AbstractValidator<CalculateMonthlyAccrualsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CalculateMonthlyAccrualsCommandValidator"/> class.</summary>
    public CalculateMonthlyAccrualsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((c, context) =>
        {
            LmFieldRules.Range(context, "fiscal_year", c.FiscalYear, 2000m, 2100m, required: true);
            LmFieldRules.Range(context, "month", c.Month, 1m, 12m, required: true);
            LmFieldRules.OneOf(context, "country", c.Country, LmCountries.All, required: false);
        });
    }
}
