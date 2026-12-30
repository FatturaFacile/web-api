// <copyright file="GetRetailStockQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="GetRetailStockQuery"/>.</summary>
/// <param name="products">The products.</param>
/// <param name="stock">The stock.</param>
public sealed class GetRetailStockQueryHandler(IRepository<CatalogProduct> products, RetailStockReader stock)
    : IRequestHandler<GetRetailStockQuery, IReadOnlyList<RetailStockLevelDto>>
{
    private const int DefaultLimit = 100;

    /// <inheritdoc/>
    public Task<IReadOnlyList<RetailStockLevelDto>> Handle(GetRetailStockQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RetailStockLevelDto>> HandleCoreAsync(GetRetailStockQuery request, CancellationToken cancellationToken)
    {
        var levels = await stock.LevelsAsync(request.WarehouseId, productIds: null, cancellationToken).ConfigureAwait(false);
        var ids = levels.Keys.ToArray();
        var found = await products.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        var holds = (await stock.HoldsAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false)).ToLookup(h => h.ProductId);
        return
        [
            .. found
                .Select(p =>
                {
                    var level = levels[p.Id];
                    var byChannel = holds[p.Id].GroupBy(h => h.Channel, StringComparer.Ordinal)
                        .ToDictionary(g => g.Key, g => g.Sum(h => h.Quantity), StringComparer.Ordinal);
                    var held = byChannel.Values.Sum();
                    return new RetailStockLevelDto(p.Id, p.Sku, p.Name, level.OnHand, level.Reserved, byChannel, held, Math.Max(0m, level.Available - held));
                })
                .OrderBy(r => r.Sellable)
                .ThenBy(r => r.Sku, StringComparer.Ordinal)
                .Take(request.Limit ?? DefaultLimit),
        ];
    }
}
