// <copyright file="ShipmentRating.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Weights and price of a shipment.
/// </summary>
public static class ShipmentRating
{
    private const decimal CubicCentimetresPerCubicMetre = 1_000_000m;

    /// <summary>Computes the volumetric weight.</summary>
    /// <param name="volumeM3">The volume.</param>
    /// <param name="divisor">The cubic centimetres per kilogram of the carrier.</param>
    /// <returns>The weight, truncated to grams.</returns>
    public static decimal VolumetricWeight(decimal volumeM3, int divisor) =>
        divisor <= 0 ? 0m : Math.Truncate(volumeM3 * CubicCentimetresPerCubicMetre / divisor * 1000m) / 1000m;

    /// <summary>Takes the cheapest rate band that carries the weight.</summary>
    /// <param name="rateCard">The rate card.</param>
    /// <param name="zone">The zone, or <see langword="null"/> for any.</param>
    /// <param name="chargeableKg">The chargeable weight.</param>
    /// <returns>The price, when a band matches.</returns>
    public static decimal? Price(IReadOnlyList<CarrierRateBand> rateCard, string? zone, decimal chargeableKg)
    {
        ArgumentNullException.ThrowIfNull(rateCard);
        return rateCard.Min(band => (zone is null || string.Equals(band.Zone, zone, StringComparison.Ordinal)) && band.MaxWeightKg >= chargeableKg
            ? band.Price
            : null);
    }
}
