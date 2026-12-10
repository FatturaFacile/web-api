// <copyright file="ProductStockReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Stock;

/// <summary>
/// Reads the current stock of products from the stock ledger: the sum of their signed movements over all warehouses.
/// </summary>
/// <param name="movements">The stock movement repository.</param>
public sealed class ProductStockReader(IRepository<StockMovement> movements)
{
    /// <summary>
    /// Gets the stock of one product.
    /// </summary>
    /// <param name="productId">The product.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock; zero when the product has no movements.</returns>
    public async Task<decimal> QuantityOfAsync(Guid productId, CancellationToken cancellationToken)
    {
        var levels = await LevelsAsync([productId], cancellationToken).ConfigureAwait(false);
        return levels.GetValueOrDefault(productId);
    }

    /// <summary>
    /// Gets the stock of several products.
    /// </summary>
    /// <param name="productIds">The products.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock of every product that has movements; the others have none.</returns>
    public Task<IReadOnlyDictionary<Guid, decimal>> LevelsAsync(IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(productIds);
        return LevelsCoreAsync(productIds, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, decimal>> LevelsCoreAsync(IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken)
    {
        if (productIds.Count == 0)
        {
            return new Dictionary<Guid, decimal>();
        }

        var ids = productIds.ToArray();
        var rows = await movements.ListAsync(m => m.ProductId != null && ids.Contains(m.ProductId.Value), cancellationToken).ConfigureAwait(false);
        return rows
            .GroupBy(m => m.ProductId!.Value)
            .ToDictionary(group => group.Key, group => group.Sum(m => m.SignedQuantity));
    }
}
