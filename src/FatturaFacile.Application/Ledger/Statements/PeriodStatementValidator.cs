// <copyright file="PeriodStatementValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// The rules of the statements of a fiscal period: the period is required (an unknown one answers 404 afterwards) and the
/// presentation currency is a three-letter code.
/// </summary>
/// <typeparam name="T">The statement query.</typeparam>
public abstract class PeriodStatementValidator<T> : AbstractValidator<T>
    where T : IPeriodStatementQuery
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PeriodStatementValidator{T}"/> class.
    /// </summary>
    protected PeriodStatementValidator()
    {
        _ = RuleFor(q => q.FiscalPeriodId)
            .NotNull()
            .WithMessage("The fiscal period id field is required.")
            .OverridePropertyName("fiscal_period_id");
        _ = RuleFor(q => q.PresentationCurrency)
            .Must(currency => currency is null || currency.Length == PresentationScale.CurrencyLength)
            .WithMessage("The presentation currency field must be 3 characters.")
            .OverridePropertyName("presentation_currency");
    }
}
