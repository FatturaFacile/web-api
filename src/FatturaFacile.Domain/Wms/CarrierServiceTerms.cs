// <copyright file="CarrierServiceTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The changeable terms of a <see cref="CarrierService"/>.
/// </summary>
public sealed record CarrierServiceTerms
{
    /// <summary>Gets the code, unique in the company.</summary>
    public required string Code { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the cut-off time.</summary>
    public TimeOnly? CutoffTime { get; init; }

    /// <summary>Gets the volumetric divisor.</summary>
    public int VolumetricDivisor { get; init; }

    /// <summary>Gets the heaviest parcel, in kilograms.</summary>
    public decimal? MaxWeightKg { get; init; }

    /// <summary>Gets the days in transit.</summary>
    public int? TransitDays { get; init; }

    /// <summary>Gets the tracking URL template.</summary>
    public string? TrackingUrlTemplate { get; init; }

    /// <summary>Gets the currency.</summary>
    public required string Currency { get; init; }

    /// <summary>Gets the rate card.</summary>
    public IReadOnlyList<CarrierRateBand> RateCard { get; init; } = [];

    /// <summary>Gets a value indicating whether the service is usable.</summary>
    public bool IsActive { get; init; } = true;
}
