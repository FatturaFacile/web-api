// <copyright file="SummarizeHealthExpensesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Validates <see cref="SummarizeHealthExpensesQuery"/>.</summary>
public sealed class SummarizeHealthExpensesQueryValidator : AbstractValidator<SummarizeHealthExpensesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="SummarizeHealthExpensesQueryValidator"/> class.</summary>
    public SummarizeHealthExpensesQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            HealthExpenseChecks.Required(context, "year", query.Year is null);
            HealthExpenseChecks.YearRange(context, query.Year);
        });
    }
}
