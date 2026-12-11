// <copyright file="GetInventoryPeriodClosingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// Handles <see cref="GetInventoryPeriodClosingQuery"/>.
/// </summary>
/// <param name="closings">The closings.</param>
/// <param name="lines">The closing lines.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="items">The stock items.</param>
public sealed class GetInventoryPeriodClosingQueryHandler(
    IRepository<InventoryPeriodClosing> closings,
    IRepository<InventoryPeriodClosingLine> lines,
    IRepository<Warehouse> warehouses,
    IRepository<StockItem> items)
    : IRequestHandler<GetInventoryPeriodClosingQuery, InventoryPeriodClosingDto>
{
    /// <inheritdoc/>
    public Task<InventoryPeriodClosingDto> Handle(GetInventoryPeriodClosingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryPeriodClosingDto> HandleCoreAsync(GetInventoryPeriodClosingQuery request, CancellationToken cancellationToken)
    {
        var closing = await closings.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(InventoryPeriodClosing), request.Id);
        var warehouse = await warehouses.GetByIdAsync(closing.WarehouseId, cancellationToken).ConfigureAwait(false);
        var closingId = closing.Id;
        var rows = await lines.ListAsync(l => l.InventoryPeriodClosingId == closingId, cancellationToken).ConfigureAwait(false);
        var itemIds = rows.Select(l => l.StockItemId).Distinct().ToArray();
        var byItem = itemIds.Length == 0 ? [] : (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var dtos = rows
            .Select(l => (Item: byItem.GetValueOrDefault(l.StockItemId), Line: l))
            .OrderBy(x => x.Item?.Sku, StringComparer.Ordinal)
            .ThenBy(x => x.Line.StockItemId)
            .Select(x => InventoryPeriodLineFactory.From(x.Line, x.Item))
            .ToList();
        return InventoryPeriodClosingDto.From(closing, warehouse, dtos);
    }
}
