// <copyright file="RetailHoldGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Finds the lines of a till sale that would take goods held for another order.</summary>
/// <param name="products">The products.</param>
/// <param name="stock">The stock reader.</param>
/// <param name="problems">The problem texts.</param>
public sealed class RetailHoldGuard(IRepository<CatalogProduct> products, RetailStockReader stock, PosProblemText problems)
{
    /// <summary>The problem code of held goods.</summary>
    public const string Code = "pos_stock_held";

    /// <summary>Checks the lines against the live holds of a warehouse.</summary>
    /// <param name="warehouseId">The warehouse of the till.</param>
    /// <param name="lines">The lines sold.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One problem per product whose quantity is not free of holds.</returns>
    public Task<IReadOnlyList<PosConflictDto>> CheckAsync(Guid warehouseId, IReadOnlyList<PosOrderLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return CheckCoreAsync(warehouseId, lines, cancellationToken);
    }

    private async Task<IReadOnlyList<PosConflictDto>> CheckCoreAsync(Guid warehouseId, IReadOnlyList<PosOrderLine> lines, CancellationToken cancellationToken)
    {
        var holds = await stock.HoldsAsync(warehouseId, cancellationToken).ConfigureAwait(false);
        var held = holds.GroupBy(h => h.ProductId).ToDictionary(g => g.Key, g => g.Sum(h => h.Quantity));
        var ids = lines.Select(l => l.ProductId).Where(held.ContainsKey).Distinct().ToArray();
        var conflicts = new List<PosConflictDto>();
        if (ids.Length == 0)
        {
            return conflicts;
        }

        var tracked = await products.ListAsync(p => ids.Contains(p.Id) && p.TrackInventory, cancellationToken).ConfigureAwait(false);
        var levels = await stock.LevelsAsync(warehouseId, ids, cancellationToken).ConfigureAwait(false);
        foreach (var product in tracked)
        {
            var free = Math.Max(0m, (levels.GetValueOrDefault(product.Id)?.Available ?? 0m) - held[product.Id]);
            var wanted = lines.Where(l => l.ProductId == product.Id).Sum(l => l.Quantity);
            if (wanted > free)
            {
                conflicts.Add(await problems.ConflictAsync(
                    Code,
                    "The goods are held for another order.",
                    new Dictionary<string, object?>(StringComparer.Ordinal) { ["sku"] = product.Sku, ["available"] = free, ["needed"] = wanted },
                    product.Id,
                    cancellationToken).ConfigureAwait(false));
            }
        }

        return conflicts;
    }
}
