// <copyright file="ConsortiumPricing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The consortium pricing.</summary>
public static class ConsortiumPricing
{
    /// <summary>Runs the resolve operation.</summary>
    /// <param name="sku">The sku.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="breaks">The breaks.</param>
    /// <returns>The result.</returns>
    public static ConsortiumPriceBreak? Resolve(string sku, decimal quantity, IReadOnlyList<ConsortiumPriceBreak> breaks)
    {
        ArgumentNullException.ThrowIfNull(breaks);
        var reached = breaks.Where(b => b.MinQuantity <= quantity).OrderByDescending(b => b.MinQuantity).ToList();
        return reached.Find(b => string.Equals(b.ItemSku, sku, StringComparison.Ordinal)) ?? reached.Find(b => b.ItemSku is null);
    }
}
