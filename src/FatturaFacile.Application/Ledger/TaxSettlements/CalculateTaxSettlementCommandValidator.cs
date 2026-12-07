// <copyright file="CalculateTaxSettlementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Validates <see cref="CalculateTaxSettlementCommand"/> (Laravel "CalculateTaxSettlementRequest"): a fiscal period, or a year and a
/// period number; the period type is one of the three periodicities and the number fits it.
/// </summary>
public sealed class CalculateTaxSettlementCommandValidator : AbstractValidator<CalculateTaxSettlementCommand>
{
    /// <summary>
    /// The first accepted year.
    /// </summary>
    public const int MinYear = 2000;

    /// <summary>
    /// The last accepted year.
    /// </summary>
    public const int MaxYear = 2100;

    /// <summary>
    /// Initializes a new instance of the <see cref="CalculateTaxSettlementCommandValidator"/> class.
    /// </summary>
    public CalculateTaxSettlementCommandValidator()
    {
        _ = RuleFor(c => c.PeriodType)
            .Must(type => type is null || VatPeriodicities.All.Contains(type, StringComparer.Ordinal))
            .WithMessage("The selected period type is invalid.")
            .OverridePropertyName("period_type");
        _ = RuleFor(c => c.FiscalPeriodId)
            .NotNull()
            .When(c => c.Year is null && c.Period is null)
            .WithMessage("The fiscal period id field is required when year / period is not present.")
            .OverridePropertyName("fiscal_period_id");
        _ = RuleFor(c => c.Year)
            .NotNull()
            .When(c => c.FiscalPeriodId is null)
            .WithMessage("The year field is required when fiscal period id is not present.")
            .OverridePropertyName("year");
        _ = RuleFor(c => c.Year)
            .InclusiveBetween(MinYear, MaxYear)
            .When(c => c.Year is not null)
            .WithMessage($"The year field must be between {MinYear} and {MaxYear}.")
            .OverridePropertyName("year");
        _ = RuleFor(c => c.Period)
            .NotNull()
            .When(c => c.FiscalPeriodId is null)
            .WithMessage("The period field is required when fiscal period id is not present.")
            .OverridePropertyName("period");
        _ = RuleFor(c => c.Period)
            .InclusiveBetween(1, 12)
            .When(c => c.Period is not null)
            .WithMessage("The period field must be between 1 and 12.")
            .OverridePropertyName("period");
        _ = RuleFor(c => c.Period)
            .Must((command, period) => period <= VatPeriodRange.MaxPeriod(command.PeriodType ?? VatPeriodicities.Monthly))
            .When(c => c.Period is >= 1 and <= 12 && c.FiscalPeriodId is null)
            .WithMessage("The period field is not valid for the period type.")
            .OverridePropertyName("period");
    }
}
