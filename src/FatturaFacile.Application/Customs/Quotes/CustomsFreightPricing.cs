// <copyright file="CustomsFreightPricing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Customs.Quotes;

/// <summary>The price rules of the forwarding quotes (Laravel "FreightPricingService").</summary>
public static class CustomsFreightPricing
{
    /// <summary>Picks the tariff grid to quote from: active, of the service and currency of the dossier and valid on the day.</summary>
    /// <param name="grids">The candidates.</param>
    /// <param name="dossier">The dossier.</param>
    /// <param name="day">The day of the quote.</param>
    /// <returns>The grid with the latest start of validity, or <see langword="null"/>.</returns>
    public static CustomsTariffGrid? SelectGrid(IEnumerable<CustomsTariffGrid> grids, CustomsDossier dossier, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(grids);
        ArgumentNullException.ThrowIfNull(dossier);
        return grids
            .Where(g => g.IsActive && Matches(g, dossier) && Covers(g, day))
            .OrderByDescending(g => g.ValidFrom)
            .ThenBy(g => g.Name, StringComparer.Ordinal)
            .ThenBy(g => g.Id)
            .FirstOrDefault();
    }

    /// <summary>Picks the rate that fits weight, volume and destination; a rate of the destination goes before a rate for any.</summary>
    /// <param name="rates">The rates of the grid, oldest first.</param>
    /// <param name="dossier">The dossier.</param>
    /// <returns>The rate, or <see langword="null"/>.</returns>
    public static CustomsTariffGridRate? SelectRate(IEnumerable<CustomsTariffGridRate> rates, CustomsDossier dossier)
    {
        ArgumentNullException.ThrowIfNull(rates);
        ArgumentNullException.ThrowIfNull(dossier);
        return rates
            .Where(r => Serves(r, dossier.DestinationCountry) && Holds(r, dossier.GrossWeightKg, dossier.VolumeM3))
            .OrderBy(r => r.DestinationCountry is null ? 1 : 0)
            .FirstOrDefault();
    }

    /// <summary>Prices a dossier with a rate, not below its minimum charge, less the discount of the customer.</summary>
    /// <param name="rate">The rate.</param>
    /// <param name="dossier">The dossier.</param>
    /// <param name="discountPercent">The discount.</param>
    /// <returns>The price, to two decimals.</returns>
    public static decimal Price(CustomsTariffGridRate rate, CustomsDossier dossier, decimal discountPercent)
    {
        ArgumentNullException.ThrowIfNull(rate);
        ArgumentNullException.ThrowIfNull(dossier);
        var basis = rate.Basis switch
        {
            CustomsRateBases.PerKg => dossier.GrossWeightKg * rate.Rate,
            CustomsRateBases.PerM3 => dossier.VolumeM3 * rate.Rate,
            _ => rate.Rate,
        };
        var charged = Math.Max(basis, rate.MinimumCharge);
        return Round(charged - (charged * discountPercent / 100m));
    }

    /// <summary>Rounds an amount to two decimals, halves away from zero.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);

    private static bool Matches(CustomsTariffGrid grid, CustomsDossier dossier) =>
        string.Equals(grid.ServiceType, dossier.ServiceType, StringComparison.Ordinal) && string.Equals(grid.Currency, dossier.Currency, StringComparison.Ordinal);

    private static bool Covers(CustomsTariffGrid grid, DateOnly day) => (grid.ValidFrom is null || grid.ValidFrom <= day) && (grid.ValidTo is null || grid.ValidTo >= day);

    private static bool Serves(CustomsTariffGridRate rate, string? destination) =>
        rate.DestinationCountry is null || string.Equals(rate.DestinationCountry, destination, StringComparison.Ordinal);

    private static bool Holds(CustomsTariffGridRate rate, decimal weight, decimal volume) => Within(weight, rate.MinWeightKg, rate.MaxWeightKg) && Within(volume, rate.MinVolumeM3, rate.MaxVolumeM3);

    private static bool Within(decimal value, decimal min, decimal? max) => value >= min && (max is null || value <= max);
}
