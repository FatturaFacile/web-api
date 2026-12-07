// <copyright file="CalculateWithholdingSettlementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Validates <see cref="CalculateWithholdingSettlementCommand"/> (Laravel "CalculateWithholdingSettlementRequest"): the year is
/// between 2000 and 2100 and the month between 1 and 12; both are required.
/// </summary>
public sealed class CalculateWithholdingSettlementCommandValidator : AbstractValidator<CalculateWithholdingSettlementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CalculateWithholdingSettlementCommandValidator"/> class.
    /// </summary>
    public CalculateWithholdingSettlementCommandValidator()
    {
        _ = RuleFor(c => c.Year)
            .NotNull()
            .WithMessage("The year field is required.")
            .OverridePropertyName("year");
        _ = RuleFor(c => c.Year)
            .InclusiveBetween(CalculateTaxSettlementCommandValidator.MinYear, CalculateTaxSettlementCommandValidator.MaxYear)
            .When(c => c.Year is not null)
            .WithMessage($"The year field must be between {CalculateTaxSettlementCommandValidator.MinYear} and {CalculateTaxSettlementCommandValidator.MaxYear}.")
            .OverridePropertyName("year");
        _ = RuleFor(c => c.Month)
            .NotNull()
            .WithMessage("The month field is required.")
            .OverridePropertyName("month");
        _ = RuleFor(c => c.Month)
            .InclusiveBetween(1, 12)
            .When(c => c.Month is not null)
            .WithMessage("The month field must be between 1 and 12.")
            .OverridePropertyName("month");
    }
}
