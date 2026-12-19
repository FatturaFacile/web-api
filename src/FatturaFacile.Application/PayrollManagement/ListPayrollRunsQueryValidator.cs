// <copyright file="ListPayrollRunsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="ListPayrollRunsQuery"/>.</summary>
public sealed class ListPayrollRunsQueryValidator : AbstractValidator<ListPayrollRunsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPayrollRunsQueryValidator"/> class.</summary>
    public ListPayrollRunsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.Year is < PayrollPeriodRules.MinimumYear or > PayrollPeriodRules.MaximumYear)
            {
                context.AddFailure("year", "The year field must be between 2000 and 2100.");
            }
        });
    }
}
