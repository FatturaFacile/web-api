// <copyright file="PickingWaveRuleTermsBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Turns the form of a picking wave rule into the values of the entity: what is sent wins, the rest keeps the current value (or the
/// default of a new rule).
/// </summary>
public static class PickingWaveRuleTermsBuilder
{
    /// <summary>Builds the values of a new rule.</summary>
    /// <param name="body">The form.</param>
    /// <returns>The values.</returns>
    public static PickingWaveRuleTerms ForNew(IPickingWaveRuleBody body)
    {
        ArgumentNullException.ThrowIfNull(body);
        return new PickingWaveRuleTerms
        {
            Name = body.Name.Value!,
            Code = body.Code.Value!,
            IsActive = body.IsActive.Value ?? true,
            Priority = body.Priority.Value ?? PickingWaveRule.DefaultPriority,
            CarrierIds = ParseIds(body.CarrierIds.Value),
            CutoffTime = WmsRules.ParseTime(body.CutoffTime.Value),
            DeliveryPriority = body.DeliveryPriority.Value ?? WmsDeliveryPriorities.All,
            ShippingZone = body.ShippingZone.Value,
            CountryCodes = body.CountryCodes.Value ?? [],
            PostalCodePrefixes = body.PostalCodePrefixes.Value ?? [],
            SingleLineOnly = body.SingleLineOnly.Value ?? false,
            MaxOrdersPerWave = body.MaxOrdersPerWave.Value,
            MaxLinesPerWave = body.MaxLinesPerWave.Value,
            MaxTotalWeightKg = body.MaxTotalWeightKg.Value,
            DefaultPickingStrategy = body.DefaultPickingStrategy.Value ?? WmsPickingStrategies.Wave,
            AutoRelease = body.AutoRelease.Value ?? false,
            Notes = body.Notes.Value,
        };
    }

    /// <summary>Builds the values of a changed rule.</summary>
    /// <param name="body">The form.</param>
    /// <param name="rule">The rule as it is now.</param>
    /// <returns>The values.</returns>
    public static PickingWaveRuleTerms ForChange(IPickingWaveRuleBody body, PickingWaveRule rule)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(rule);
        return new PickingWaveRuleTerms
        {
            Name = body.Name.Value ?? rule.Name,
            Code = body.Code.Value ?? rule.Code,
            IsActive = body.IsActive.Value ?? rule.IsActive,
            Priority = body.Priority.Value ?? rule.Priority,
            CarrierIds = body.CarrierIds.HasValue ? ParseIds(body.CarrierIds.Value) : rule.CarrierIds,
            CutoffTime = body.CutoffTime.HasValue ? WmsRules.ParseTime(body.CutoffTime.Value) : rule.CutoffTime,
            DeliveryPriority = body.DeliveryPriority.Value ?? rule.DeliveryPriority,
            ShippingZone = body.ShippingZone.HasValue ? body.ShippingZone.Value : rule.ShippingZone,
            CountryCodes = body.CountryCodes.HasValue ? body.CountryCodes.Value ?? [] : rule.CountryCodes,
            PostalCodePrefixes = body.PostalCodePrefixes.HasValue ? body.PostalCodePrefixes.Value ?? [] : rule.PostalCodePrefixes,
            SingleLineOnly = body.SingleLineOnly.Value ?? rule.SingleLineOnly,
            MaxOrdersPerWave = body.MaxOrdersPerWave.HasValue ? body.MaxOrdersPerWave.Value : rule.MaxOrdersPerWave,
            MaxLinesPerWave = body.MaxLinesPerWave.HasValue ? body.MaxLinesPerWave.Value : rule.MaxLinesPerWave,
            MaxTotalWeightKg = body.MaxTotalWeightKg.HasValue ? body.MaxTotalWeightKg.Value : rule.MaxTotalWeightKg,
            DefaultPickingStrategy = body.DefaultPickingStrategy.Value ?? rule.DefaultPickingStrategy,
            AutoRelease = body.AutoRelease.Value ?? rule.AutoRelease,
            Notes = body.Notes.HasValue ? body.Notes.Value : rule.Notes,
        };
    }

    private static List<Guid> ParseIds(IReadOnlyList<string>? ids) =>
        ids is null ? [] : [.. ids.Select(Guid.Parse)];
}
