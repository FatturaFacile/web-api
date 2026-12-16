// <copyright file="ManualItemRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.LiquidityPlanning;
using FluentValidation.Results;

namespace FatturaFacile.Application.LiquidityPlanning.ManualItems;

/// <summary>The rules of a manual forecast item (Laravel "ManualItemRequest").</summary>
public static class ManualItemRules
{
    private const decimal MaxAmount = 999_999_999_999m;

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, ManualItemFields body)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "label", body.Label, Presence.Required, 150);
        ContractRules.OneOf(failures, "tier", body.Tier, Presence.Required, LiquidityLookups.Tiers);
        ContractRules.OneOf(failures, "category", body.Category, Presence.Required, LiquidityLookups.Categories);
        ContractRules.OneOf(failures, "direction", body.Direction, Presence.Required, LiquidityLookups.Directions);
        ContractRules.Amount(failures, "amount", body.Amount, Presence.Required, 0m, MaxAmount, minExclusive: true);
        ClmValidation.ExactLength(failures, "currency", body.Currency, Presence.Required, 3);
        _ = ContractRules.Filled(failures, "first_date", body.FirstDate, Presence.Required);
        ContractRules.OneOf(failures, "frequency", body.Frequency, Presence.Required, LiquidityLookups.Frequencies);
        ClmValidation.NotBefore(failures, "end_date", body.EndDate.Value, body.FirstDate.Value, "first_date");
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, 2000);
    }

    /// <summary>Copies the fields to an item.</summary>
    /// <param name="item">The item.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(ForecastManualItem item, ManualItemFields body)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(body);
        item.Label = body.Label.Value!;
        item.Tier = body.Tier.Value!;
        item.Category = body.Category.Value!;
        item.Direction = body.Direction.Value!;
        item.Amount = LiquidityFormat.Round2(body.Amount.Value!.Value);
        item.Currency = body.Currency.Value!.ToUpperInvariant();
        item.FirstDate = body.FirstDate.Value!.Value;
        item.Frequency = body.Frequency.Value!;
        item.EndDate = body.EndDate.Value;
        item.IsActive = body.IsActive.Value ?? true;
        item.Notes = body.Notes.Value;
    }
}
