// <copyright file="UpdateCurrencySettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Currencies.Rates;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Settings;
using FluentValidation;

namespace FatturaFacile.Application.Currencies.Settings;

/// <summary>Validates the currency settings.</summary>
public sealed class UpdateCurrencySettingsCommandValidator : AbstractValidator<UpdateCurrencySettingsCommand>
{
    private const decimal MaxThreshold = 999.99m;

    private static readonly string[] Treatments = [UnrealisedGainTreatments.Recognise, UnrealisedGainTreatments.Provision, UnrealisedGainTreatments.Suppress];

    /// <summary>Initializes a new instance of the <see cref="UpdateCurrencySettingsCommandValidator"/> class.</summary>
    public UpdateCurrencySettingsCommandValidator()
    {
        _ = RuleFor(c => c.ActiveCurrencies)
            .NotNull().WithMessage("The active currencies field is required.")
            .Must(list => list is null || list.Count > 0).WithMessage("The active currencies must have at least 1 items.")
            .OverridePropertyName("active_currencies");
        _ = RuleForEach(c => c.ActiveCurrencies).Must(RateQueryRules.IsCurrency).WithMessage("The currency must be a three letter code.").OverridePropertyName("active_currencies");
        _ = RuleFor(c => c.AlertThresholdPercent)
            .InclusiveBetween(0m, MaxThreshold)
            .Must(v => v is null || Math.Round(v.Value, 2, MidpointRounding.AwayFromZero) == v.Value).WithMessage("The alert threshold percent has at most two decimals.")
            .OverridePropertyName("alert_threshold_percent");
        _ = RuleFor(c => c.UnrealizedGainTreatment)
            .NotEmpty().WithMessage("The unrealized gain treatment field is required.")
            .Must(t => t is null || Treatments.Contains(t, StringComparer.Ordinal)).WithMessage("The unrealized gain treatment is not valid.")
            .OverridePropertyName("unrealized_gain_treatment");
        _ = RuleFor(c => c.VatRateMethod)
            .Must(m => m is null || CurrencyVatRateMethods.All.Contains(m, StringComparer.Ordinal)).WithMessage("The VAT rate method is not valid.")
            .OverridePropertyName("vat_rate_method");
    }
}
