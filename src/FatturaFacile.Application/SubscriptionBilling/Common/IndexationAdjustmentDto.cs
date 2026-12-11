// <copyright file="IndexationAdjustmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// An indexation applied to a subscription.
/// </summary>
/// <param name="Id">The adjustment.</param>
/// <param name="SubscriptionId">The subscription.</param>
/// <param name="IndexType">The index.</param>
/// <param name="BaseMonth">The month the variation is measured from, as "yyyy-MM".</param>
/// <param name="ReferenceMonth">The month of the index applied, as "yyyy-MM".</param>
/// <param name="BaseIndex">The base index.</param>
/// <param name="NewIndex">The index applied.</param>
/// <param name="VariationPct">The variation of the index, in percent.</param>
/// <param name="AppliedPct">The percentage applied to the price.</param>
/// <param name="OldRecurringAmount">The recurring amount of one period before.</param>
/// <param name="NewRecurringAmount">The recurring amount of one period after.</param>
/// <param name="OldMrr">The monthly recurring revenue before.</param>
/// <param name="NewMrr">The monthly recurring revenue after.</param>
/// <param name="EffectiveDate">The day the adjustment takes effect.</param>
/// <param name="NotifiedAt">When the customer was told.</param>
/// <param name="CalculationSheet">The recalculation sheet.</param>
public sealed record IndexationAdjustmentDto(
    Guid Id,
    Guid SubscriptionId,
    string IndexType,
    string BaseMonth,
    string ReferenceMonth,
    decimal BaseIndex,
    decimal NewIndex,
    decimal VariationPct,
    decimal AppliedPct,
    decimal OldRecurringAmount,
    decimal NewRecurringAmount,
    decimal OldMrr,
    decimal NewMrr,
    DateOnly EffectiveDate,
    DateTime? NotifiedAt,
    JsonElement CalculationSheet)
{
    /// <summary>Presents an adjustment.</summary>
    /// <param name="adjustment">The adjustment.</param>
    /// <returns>The DTO.</returns>
    public static IndexationAdjustmentDto From(IndexationAdjustment adjustment)
    {
        ArgumentNullException.ThrowIfNull(adjustment);
        using var sheet = JsonDocument.Parse(adjustment.CalculationSheet);
        return new IndexationAdjustmentDto(
            adjustment.Id,
            adjustment.SubscriptionId,
            adjustment.IndexType,
            Month(adjustment.BaseMonth),
            Month(adjustment.ReferenceMonth),
            adjustment.BaseIndex,
            adjustment.NewIndex,
            adjustment.VariationPercent,
            adjustment.AppliedPercent,
            adjustment.OldRecurringAmount,
            adjustment.NewRecurringAmount,
            adjustment.OldMrr,
            adjustment.NewMrr,
            adjustment.EffectiveDate,
            adjustment.NotifiedAt,
            sheet.RootElement.Clone());
    }

    private static string Month(DateOnly date) => date.ToString("yyyy-MM", CultureInfo.InvariantCulture);
}
