// <copyright file="GetVatAnnualReconciliationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Validates <see cref="GetVatAnnualReconciliationQuery"/>: the year, when given, is a calendar year.
/// </summary>
public sealed class GetVatAnnualReconciliationQueryValidator : AbstractValidator<GetVatAnnualReconciliationQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetVatAnnualReconciliationQueryValidator"/> class.
    /// </summary>
    public GetVatAnnualReconciliationQueryValidator()
    {
        _ = RuleFor(q => q.Year)
            .InclusiveBetween(CalculateTaxSettlementCommandValidator.MinYear, CalculateTaxSettlementCommandValidator.MaxYear)
            .When(q => q.Year is not null)
            .WithMessage($"The year field must be between {CalculateTaxSettlementCommandValidator.MinYear} and {CalculateTaxSettlementCommandValidator.MaxYear}.")
            .OverridePropertyName("year");
    }
}
