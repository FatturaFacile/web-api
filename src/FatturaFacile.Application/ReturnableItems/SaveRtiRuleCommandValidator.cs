// <copyright file="SaveRtiRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;
using FluentValidation;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Validates a demurrage rule.</summary>
public sealed class SaveRtiRuleCommandValidator : AbstractValidator<SaveRtiRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveRtiRuleCommandValidator"/> class.</summary>
    public SaveRtiRuleCommandValidator()
    {
        _ = When(c => c.Id is null, () =>
        {
            _ = RuleFor(c => c.Input.CounterpartyType).NotEmpty().OverridePropertyName("counterparty_type");
            _ = RuleFor(c => c.Input.FreeDays).NotNull().OverridePropertyName("free_days");
            _ = RuleFor(c => c.Input.DailyDemurrageRate).NotNull().OverridePropertyName("daily_demurrage_rate");
        });
        _ = RuleFor(c => c.Input.CounterpartyType).Must(v => v is null || RtiVocabulary.CounterpartyTypes.Contains(v, StringComparer.Ordinal)).OverridePropertyName("counterparty_type");
        _ = RuleFor(c => c.Input.FreeDays).InclusiveBetween(0, 3650).OverridePropertyName("free_days");
        _ = RuleFor(c => c.Input.DailyDemurrageRate).InclusiveBetween(0m, 100_000m).OverridePropertyName("daily_demurrage_rate");
        _ = RuleFor(c => c.Input.GracePeriodDays).InclusiveBetween(0, 365).OverridePropertyName("grace_period_days");
        _ = RuleFor(c => c.Input.BuyoutThresholdDays).InclusiveBetween(1, 3650).OverridePropertyName("buyout_threshold_days");
        _ = RuleFor(c => c.Input.ReplacementUnitPrice).InclusiveBetween(0m, 100_000_000m).OverridePropertyName("replacement_unit_price");
        _ = RuleFor(c => c.Input.Currency).Length(3).OverridePropertyName("currency");
    }
}
