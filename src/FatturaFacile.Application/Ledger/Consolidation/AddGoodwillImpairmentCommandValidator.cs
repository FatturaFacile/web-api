// <copyright file="AddGoodwillImpairmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Validates <see cref="AddGoodwillImpairmentCommand"/> (Laravel "StoreGoodwillImpairmentRequest"): the fiscal year is from 1900 to 2200
/// and the amount is above 0 with at most four decimals.
/// </summary>
public sealed class AddGoodwillImpairmentCommandValidator : AbstractValidator<AddGoodwillImpairmentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddGoodwillImpairmentCommandValidator"/> class.
    /// </summary>
    public AddGoodwillImpairmentCommandValidator()
    {
        _ = RuleFor(c => c.FiscalYear)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The fiscal year field is required.")
            .InclusiveBetween(ConsolidationGoodwillImpairment.MinYear, ConsolidationGoodwillImpairment.MaxYear)
            .WithMessage("The fiscal year field must be between 1900 and 2200.")
            .OverridePropertyName("fiscal_year");
        _ = RuleFor(c => c.Amount)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The amount field is required.")
            .Must(value => value > 0)
            .WithMessage("The amount field must be greater than 0.")
            .Must(value => decimal.Round(value!.Value, ConsolidationAcquisition.Decimals, MidpointRounding.AwayFromZero) == value)
            .WithMessage("The amount field must have 0-4 decimal places.")
            .OverridePropertyName("amount");
    }
}
