// <copyright file="IPickingWaveRuleBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// The fields the picking wave rule form shares between its creation and its change.
/// </summary>
public interface IPickingWaveRuleBody
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; }

    /// <summary>Gets whether the rule is active.</summary>
    public Optional<bool?> IsActive { get; }

    /// <summary>Gets the priority.</summary>
    public Optional<int?> Priority { get; }

    /// <summary>Gets the carriers, as the identifiers sent.</summary>
    public Optional<IReadOnlyList<string>?> CarrierIds { get; }

    /// <summary>Gets the cut-off time ("H:i").</summary>
    public Optional<string?> CutoffTime { get; }

    /// <summary>Gets the delivery priority.</summary>
    public Optional<string?> DeliveryPriority { get; }

    /// <summary>Gets the shipping zone.</summary>
    public Optional<string?> ShippingZone { get; }

    /// <summary>Gets the destination countries.</summary>
    public Optional<IReadOnlyList<string>?> CountryCodes { get; }

    /// <summary>Gets the destination postal code prefixes.</summary>
    public Optional<IReadOnlyList<string>?> PostalCodePrefixes { get; }

    /// <summary>Gets whether only single-line orders are picked.</summary>
    public Optional<bool?> SingleLineOnly { get; }

    /// <summary>Gets the most orders of a wave.</summary>
    public Optional<int?> MaxOrdersPerWave { get; }

    /// <summary>Gets the most lines of a wave.</summary>
    public Optional<int?> MaxLinesPerWave { get; }

    /// <summary>Gets the heaviest wave, in kilograms.</summary>
    public Optional<decimal?> MaxTotalWeightKg { get; }

    /// <summary>Gets the picking strategy.</summary>
    public Optional<string?> DefaultPickingStrategy { get; }

    /// <summary>Gets whether a wave of the rule is released at once.</summary>
    public Optional<bool?> AutoRelease { get; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; }
}
