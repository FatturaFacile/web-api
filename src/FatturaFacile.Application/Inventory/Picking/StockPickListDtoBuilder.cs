// <copyright file="StockPickListDtoBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Builds the DTOs of pick lists with their warehouse and their stops (with item, bin and lot), as the legacy resource loads them.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="lines">The pick lines.</param>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
/// <param name="lots">The stock lots.</param>
public sealed class StockPickListDtoBuilder(
    IRepository<Warehouse> warehouses,
    IRepository<StockPickLine> lines,
    IRepository<StockItem> items,
    IRepository<WarehouseBin> bins,
    IRepository<StockLot> lots)
{
    /// <summary>
    /// Builds the DTOs of lists.
    /// </summary>
    /// <param name="source">The lists.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs, in the order of the lists.</returns>
    public Task<IReadOnlyList<StockPickListDto>> BuildAsync(IReadOnlyList<StockPickList> source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        return BuildCoreAsync(source, cancellationToken);
    }

    /// <summary>
    /// Builds the DTO of one line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public Task<StockPickLineDto> BuildLineAsync(StockPickLine line, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        return BuildLineCoreAsync(line, cancellationToken);
    }

    private async Task<StockPickLineDto> BuildLineCoreAsync(StockPickLine line, CancellationToken cancellationToken)
    {
        var lookup = await LookupAsync([line], cancellationToken).ConfigureAwait(false);
        return lookup.Dto(line);
    }

    private async Task<IReadOnlyList<StockPickListDto>> BuildCoreAsync(IReadOnlyList<StockPickList> source, CancellationToken cancellationToken)
    {
        if (source.Count == 0)
        {
            return [];
        }

        var listIds = source.Select(l => l.Id).ToArray();
        var warehouseIds = source.Select(l => l.WarehouseId).Distinct().ToArray();
        var warehouseRows = (await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id);
        var lineRows = await lines.ListAsync(l => listIds.Contains(l.StockPickListId), cancellationToken).ConfigureAwait(false);
        var lookup = await LookupAsync(lineRows, cancellationToken).ConfigureAwait(false);
        var byList = lineRows.GroupBy(l => l.StockPickListId).ToDictionary(g => g.Key, g => g.OrderBy(l => l.SequenceNumber).Select(lookup.Dto).ToList());
        return
        [
            .. source.Select(l => StockPickListDto.From(
                l,
                warehouseRows.GetValueOrDefault(l.WarehouseId),
                byList.TryGetValue(l.Id, out var dtos) ? dtos : [])),
        ];
    }

    private async Task<PickLineLookup> LookupAsync(IReadOnlyList<StockPickLine> rows, CancellationToken cancellationToken)
    {
        var itemIds = rows.Select(l => l.StockItemId).Distinct().ToArray();
        var binIds = rows.Select(l => l.WarehouseBinId).Distinct().ToArray();
        var lotIds = rows.Where(l => l.LotId is not null).Select(l => l.LotId!.Value).Distinct().ToArray();
        var itemRows = itemIds.Length == 0 ? [] : (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var binRows = binIds.Length == 0 ? [] : (await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id);
        var lotRows = lotIds.Length == 0 ? [] : (await lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        return new PickLineLookup(itemRows, binRows, lotRows);
    }

    private sealed record PickLineLookup(
        Dictionary<Guid, StockItem> Items,
        Dictionary<Guid, WarehouseBin> Bins,
        Dictionary<Guid, StockLot> Lots)
    {
        public StockPickLineDto Dto(StockPickLine line) =>
            StockPickLineDto.From(
                line,
                Items.GetValueOrDefault(line.StockItemId),
                Bins.GetValueOrDefault(line.WarehouseBinId),
                line.LotId is { } lotId ? Lots.GetValueOrDefault(lotId) : null);
    }
}
