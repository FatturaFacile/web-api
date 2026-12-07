// <copyright file="GetBalanceSheetReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Validates <see cref="GetBalanceSheetReportQuery"/> (Laravel "BalanceSheetReportRequest"): the date is required and the presentation
/// currency, when given, is a three-letter code.
/// </summary>
public sealed class GetBalanceSheetReportQueryValidator : AbstractValidator<GetBalanceSheetReportQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetBalanceSheetReportQueryValidator"/> class.
    /// </summary>
    public GetBalanceSheetReportQueryValidator()
    {
        _ = RuleFor(q => q.AsOf)
            .NotNull()
            .WithMessage("The as of field is required.")
            .OverridePropertyName("as_of");
        _ = RuleFor(q => q.PresentationCurrency)
            .Must(currency => currency is null || currency.Length == PresentationScale.CurrencyLength)
            .WithMessage("The presentation currency field must be 3 characters.")
            .OverridePropertyName("presentation_currency");
    }
}
