// <copyright file="GetPayrollSummaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using FluentValidation;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Validates <see cref="GetPayrollSummaryQuery"/>.</summary>
public sealed class GetPayrollSummaryQueryValidator : AbstractValidator<GetPayrollSummaryQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetPayrollSummaryQueryValidator"/> class.</summary>
    public GetPayrollSummaryQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            LmFieldRules.Range(context, "year", query.Year, 2000m, 2100m, required: false);
            LmFieldRules.Range(context, "month", query.Month, 1m, 12m, required: false);
            if (!string.IsNullOrEmpty(query.Country) && !LmCountries.All.Contains(query.Country.ToUpperInvariant(), StringComparer.Ordinal))
            {
                context.AddFailure("country", "The selected country is invalid.");
            }
        });
    }
}
