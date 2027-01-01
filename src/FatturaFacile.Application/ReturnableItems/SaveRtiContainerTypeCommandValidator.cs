// <copyright file="SaveRtiContainerTypeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;
using FluentValidation;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Validates a container type.</summary>
public sealed class SaveRtiContainerTypeCommandValidator : AbstractValidator<SaveRtiContainerTypeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveRtiContainerTypeCommandValidator"/> class.</summary>
    public SaveRtiContainerTypeCommandValidator()
    {
        _ = When(c => c.Id is null, () =>
        {
            _ = RuleFor(c => c.Input.Code).NotEmpty().OverridePropertyName("code");
            _ = RuleFor(c => c.Input.Name).NotEmpty().OverridePropertyName("name");
            _ = RuleFor(c => c.Input.Category).NotEmpty().OverridePropertyName("category");
            _ = RuleFor(c => c.Input.TrackingMode).NotEmpty().OverridePropertyName("tracking_mode");
        });
        _ = RuleFor(c => c.Input.Code).MaximumLength(40).Matches("^[A-Za-z0-9._-]+$").OverridePropertyName("code");
        _ = RuleFor(c => c.Input.Name).MaximumLength(160).OverridePropertyName("name");
        _ = RuleFor(c => c.Input.Description).MaximumLength(2000).OverridePropertyName("description");
        _ = RuleFor(c => c.Input.Category).Must(v => v is null || RtiVocabulary.Categories.Contains(v, StringComparer.Ordinal)).OverridePropertyName("category");
        _ = RuleFor(c => c.Input.TrackingMode).Must(v => v is null || RtiVocabulary.Among(v, RtiVocabulary.Serialized, RtiVocabulary.PoolQuantitative)).OverridePropertyName("tracking_mode");
        _ = RuleFor(c => c.Input.PoolProvider).MaximumLength(40).OverridePropertyName("pool_provider");
        _ = RuleFor(c => c.Input.TareWeightKg).InclusiveBetween(0m, 100_000m).OverridePropertyName("tare_weight_kg");
        _ = RuleFor(c => c.Input.CapacityLiters).InclusiveBetween(0m, 1_000_000m).OverridePropertyName("capacity_liters");
        _ = RuleFor(c => c.Input.DimensionsCm).MaximumLength(60).OverridePropertyName("dimensions_cm");
        _ = RuleFor(c => c.Input.ReplacementValue).InclusiveBetween(0m, 100_000_000m).OverridePropertyName("replacement_value");
        _ = RuleFor(c => c.Input.DepositAmount).InclusiveBetween(0m, 100_000_000m).OverridePropertyName("deposit_amount");
        _ = RuleFor(c => c.Input.Currency).Must(v => v is null || RtiVocabulary.Among(v.ToUpperInvariant(), "EUR", "CHF", "USD", "GBP")).OverridePropertyName("currency");
        _ = RuleFor(c => c.Input.DefaultFreeDays).InclusiveBetween(0, 3650).OverridePropertyName("default_free_days");
        _ = RuleFor(c => c.Input.DefaultDailyDemurrageRate).InclusiveBetween(0m, 100_000m).OverridePropertyName("default_daily_demurrage_rate");
        _ = RuleFor(c => c.Input.BillingCycle).Must(v => v is null || RtiVocabulary.Among(v, RtiVocabulary.Monthly, RtiVocabulary.OnReturn)).OverridePropertyName("billing_cycle");
        _ = RuleFor(c => c.Input.MaxUsesBeforeSanitation).InclusiveBetween(0, 10_000).OverridePropertyName("max_uses_before_sanitation");
        _ = RuleFor(c => c.Input.InspectionIntervalMonths).InclusiveBetween(1, 240).OverridePropertyName("inspection_interval_months");
    }
}
