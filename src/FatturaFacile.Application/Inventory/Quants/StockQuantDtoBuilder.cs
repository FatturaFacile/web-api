// <copyright file="StockQuantDtoBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Quants;

/// <summary>
/// Builds the DTOs of stock records with their bin, item and lot.
/// </summary>
/// <param name="bins">The bins.</param>
/// <param name="items">The stock items.</param>
/// <param name="lots">The lots.</param>
public sealed class StockQuantDtoBuilder(IRepository<WarehouseBin> bins, IRepository<StockItem> items, IRepository<StockLot> lots)
{
    /// <summary>
    /// Builds the DTOs of stock records.
    /// </summary>
    /// <param name="quants">The stock records.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs, in the order given.</returns>
    public Task<IReadOnlyList<StockQuantDto>> BuildAsync(IReadOnlyList<StockQuant> quants, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quants);
        return BuildCoreAsync(quants, cancellationToken);
    }

    private async Task<IReadOnlyList<StockQuantDto>> BuildCoreAsync(IReadOnlyList<StockQuant> quants, CancellationToken cancellationToken)
    {
        if (quants.Count == 0)
        {
            return [];
        }

        var binIds = quants.Select(q => q.WarehouseBinId).Distinct().ToArray();
        var itemIds = quants.Select(q => q.StockItemId).Distinct().ToArray();
        var lotIds = quants.Where(q => q.LotId is not null).Select(q => q.LotId!.Value).Distinct().ToArray();
        var binRows = (await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id);
        var itemRows = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var lotRows = lotIds.Length == 0 ? [] : (await lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        return
        [
            .. quants.Select(q => StockQuantDto.From(
                q,
                binRows.GetValueOrDefault(q.WarehouseBinId),
                itemRows.GetValueOrDefault(q.StockItemId),
                q.LotId is { } lotId ? lotRows.GetValueOrDefault(lotId) : null)),
        ];
    }
}
