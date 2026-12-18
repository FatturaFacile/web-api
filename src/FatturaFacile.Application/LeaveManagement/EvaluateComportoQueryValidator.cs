// <copyright file="EvaluateComportoQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using FluentValidation;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Validates <see cref="EvaluateComportoQuery"/>.</summary>
public sealed class EvaluateComportoQueryValidator : AbstractValidator<EvaluateComportoQuery>
{
    private const int MinYear = 2000;

    private const int MaxYear = 2100;

    /// <summary>Initializes a new instance of the <see cref="EvaluateComportoQueryValidator"/> class.</summary>
    public EvaluateComportoQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (string.IsNullOrEmpty(query.EmployeeId))
            {
                context.AddFailure("employee_id", "The employee id field is required.");
            }

            if (query.FiscalYear is { } year && (year < MinYear || year > MaxYear))
            {
                context.AddFailure("fiscal_year", "The fiscal year field must be between 2000 and 2100.");
            }

            if (!string.IsNullOrEmpty(query.Country) && !LmCountries.All.Contains(query.Country.ToUpperInvariant(), StringComparer.Ordinal))
            {
                context.AddFailure("country", "The selected country is invalid.");
            }
        });
    }
}
