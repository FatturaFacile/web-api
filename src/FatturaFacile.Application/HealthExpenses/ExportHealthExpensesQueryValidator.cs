// <copyright file="ExportHealthExpensesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Validates <see cref="ExportHealthExpensesQuery"/>.</summary>
public sealed class ExportHealthExpensesQueryValidator : AbstractValidator<ExportHealthExpensesQuery>
{
    private static readonly string[] Formats = ["json", "csv"];

    /// <summary>Initializes a new instance of the <see cref="ExportHealthExpensesQueryValidator"/> class.</summary>
    public ExportHealthExpensesQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            HealthExpenseChecks.Required(context, "year", query.Year is null);
            HealthExpenseChecks.YearRange(context, query.Year);
            HealthExpenseChecks.OneOf(context, "format", query.Format, Formats);
        });
    }
}
