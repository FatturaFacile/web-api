// <copyright file="SupplierPriceResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// The price rules of a catalogue entry (Laravel "SupplierPriceService"): which price applies to a quantity on a day, and
/// whether a new price collides with an existing one. Pure functions over the prices of one entry, so the comparisons of
/// quantities (which SQLite cannot do on decimals) run in memory.
/// </summary>
public static class SupplierPriceResolver
{
    /// <summary>
    /// Finds the price that applies: among the prices valid on the day, the one of the highest quantity break not above the
    /// quantity (the latest start wins a tie).
    /// </summary>
    /// <param name="prices">The prices of the entry.</param>
    /// <param name="quantity">The ordered quantity.</param>
    /// <param name="day">The day of the order.</param>
    /// <returns>The price, or <see langword="null"/> when none applies.</returns>
    public static SupplierPriceList? Resolve(IEnumerable<SupplierPriceList> prices, decimal quantity, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(prices);
        return prices
            .Where(price => price.IsValidOn(day) && price.MinQuantity <= quantity)
            .OrderByDescending(price => price.MinQuantity)
            .ThenByDescending(price => price.ValidFrom)
            .FirstOrDefault();
    }

    /// <summary>
    /// Determines whether a new price collides with an existing one: the same currency and quantity break valid on a shared day.
    /// </summary>
    /// <param name="prices">The prices of the entry.</param>
    /// <param name="currency">The currency of the new price.</param>
    /// <param name="minQuantity">The quantity break of the new price.</param>
    /// <param name="validFrom">The first day of validity of the new price.</param>
    /// <param name="validTo">The last day of validity of the new price, or <see langword="null"/> when open ended.</param>
    /// <returns><see langword="true"/> when an existing price collides.</returns>
    public static bool HasOverlap(IEnumerable<SupplierPriceList> prices, string currency, decimal minQuantity, DateOnly validFrom, DateOnly? validTo)
    {
        ArgumentNullException.ThrowIfNull(prices);
        ArgumentNullException.ThrowIfNull(currency);
        var rounded = decimal.Round(minQuantity, SupplierPriceList.Scale, MidpointRounding.AwayFromZero);
        return prices.Any(price =>
            string.Equals(price.Currency, currency, StringComparison.Ordinal)
            && price.MinQuantity == rounded
            && price.OverlapsPeriod(validFrom, validTo));
    }
}
