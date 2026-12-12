// <copyright file="PickingWaveRuleTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The values of a picking wave rule that can change after it is created.
/// </summary>
public sealed record PickingWaveRuleTerms
{
    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the code, unique in the company.</summary>
    public required string Code { get; init; }

    /// <summary>Gets a value indicating whether the rule can be used.</summary>
    public bool IsActive { get; init; } = true;

    /// <summary>Gets the priority (lowest first).</summary>
    public int Priority { get; init; } = PickingWaveRule.DefaultPriority;

    /// <summary>Gets the carriers the rule picks orders of (all when empty).</summary>
    public IReadOnlyList<Guid> CarrierIds { get; init; } = [];

    /// <summary>Gets the cut-off time of the day.</summary>
    public TimeOnly? CutoffTime { get; init; }

    /// <summary>Gets the delivery priority, see <see cref="WmsDeliveryPriorities"/>.</summary>
    public string DeliveryPriority { get; init; } = WmsDeliveryPriorities.All;

    /// <summary>Gets the shipping zone.</summary>
    public string? ShippingZone { get; init; }

    /// <summary>Gets the destination countries (two letters).</summary>
    public IReadOnlyList<string> CountryCodes { get; init; } = [];

    /// <summary>Gets the destination postal code prefixes.</summary>
    public IReadOnlyList<string> PostalCodePrefixes { get; init; } = [];

    /// <summary>Gets a value indicating whether only single-line orders are picked.</summary>
    public bool SingleLineOnly { get; init; }

    /// <summary>Gets the most orders of a wave.</summary>
    public int? MaxOrdersPerWave { get; init; }

    /// <summary>Gets the most lines of a wave.</summary>
    public int? MaxLinesPerWave { get; init; }

    /// <summary>Gets the heaviest wave, in kilograms.</summary>
    public decimal? MaxTotalWeightKg { get; init; }

    /// <summary>Gets the picking strategy, see <see cref="WmsPickingStrategies"/>.</summary>
    public string DefaultPickingStrategy { get; init; } = WmsPickingStrategies.Wave;

    /// <summary>Gets a value indicating whether a wave of the rule is released at once.</summary>
    public bool AutoRelease { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
