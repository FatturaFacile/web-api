// <copyright file="VatPeriodRequestValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// The rules of the requests that name a VAT period (Laravel "PreviewVatSettlementPeriodRequest"): the period type is one of the
/// three periodicities, the year is between 2000 and 2100 and the period between 1 and 12; all three are required.
/// </summary>
/// <typeparam name="T">The request type.</typeparam>
public abstract class VatPeriodRequestValidator<T> : AbstractValidator<T>
    where T : IVatPeriodRequest
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VatPeriodRequestValidator{T}"/> class.
    /// </summary>
    protected VatPeriodRequestValidator()
    {
        _ = RuleFor(r => r.PeriodType)
            .NotNull()
            .WithMessage("The period type field is required.")
            .OverridePropertyName("period_type");
        _ = RuleFor(r => r.PeriodType)
            .Must(type => VatPeriodicities.All.Contains(type, StringComparer.Ordinal))
            .When(r => r.PeriodType is not null)
            .WithMessage("The selected period type is invalid.")
            .OverridePropertyName("period_type");
        _ = RuleFor(r => r.Year)
            .NotNull()
            .WithMessage("The year field is required.")
            .OverridePropertyName("year");
        _ = RuleFor(r => r.Year)
            .InclusiveBetween(CalculateTaxSettlementCommandValidator.MinYear, CalculateTaxSettlementCommandValidator.MaxYear)
            .When(r => r.Year is not null)
            .WithMessage($"The year field must be between {CalculateTaxSettlementCommandValidator.MinYear} and {CalculateTaxSettlementCommandValidator.MaxYear}.")
            .OverridePropertyName("year");
        _ = RuleFor(r => r.Period)
            .NotNull()
            .WithMessage("The period field is required.")
            .OverridePropertyName("period");
        _ = RuleFor(r => r.Period)
            .InclusiveBetween(1, 12)
            .When(r => r.Period is not null)
            .WithMessage("The period field must be between 1 and 12.")
            .OverridePropertyName("period");
    }
}
