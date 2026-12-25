// <copyright file="ListHealthExpensesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Validates <see cref="ListHealthExpensesQuery"/>.</summary>
public sealed class ListHealthExpensesQueryValidator : AbstractValidator<ListHealthExpensesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListHealthExpensesQueryValidator"/> class.</summary>
    public ListHealthExpensesQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            HealthExpenseChecks.YearRange(context, query.Year);
            if (query.PerPage is < 1 or > 100)
            {
                context.AddFailure("per_page", "The per page field must be between 1 and 100.");
            }
        });
    }
}
