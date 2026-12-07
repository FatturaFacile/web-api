// <copyright file="YearStatementValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// The rule of the statements of a fiscal year: the year is required (an unknown one answers 404 afterwards).
/// </summary>
/// <typeparam name="T">The statement query.</typeparam>
public abstract class YearStatementValidator<T> : AbstractValidator<T>
    where T : IYearStatementQuery
{
    /// <summary>
    /// Initializes a new instance of the <see cref="YearStatementValidator{T}"/> class.
    /// </summary>
    protected YearStatementValidator()
    {
        _ = RuleFor(q => q.FiscalYearId)
            .NotNull()
            .WithMessage("The fiscal year id field is required.")
            .OverridePropertyName("fiscal_year_id");
    }
}
