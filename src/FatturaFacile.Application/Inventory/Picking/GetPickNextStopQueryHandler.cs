// <copyright file="GetPickNextStopQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Handles <see cref="GetPickNextStopQuery"/> (the legacy "StockPickListController::nextStop").
/// </summary>
/// <param name="lists">The pick lists.</param>
/// <param name="lines">The pick lines.</param>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
/// <param name="lots">The stock lots.</param>
public sealed class GetPickNextStopQueryHandler(
    IRepository<StockPickList> lists,
    IRepository<StockPickLine> lines,
    IRepository<StockItem> items,
    IRepository<WarehouseBin> bins,
    IRepository<StockLot> lots)
    : IRequestHandler<GetPickNextStopQuery, PickNextStopDto>
{
    /// <inheritdoc/>
    public Task<PickNextStopDto> Handle(GetPickNextStopQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickNextStopDto> HandleCoreAsync(GetPickNextStopQuery request, CancellationToken cancellationToken)
    {
        var listId = request.Id;
        _ = await lists.GetByIdAsync(listId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockPickList), listId);
        var pending = await lines.ListAsync(l => l.StockPickListId == listId && l.Status == StockPickLine.Pending, cancellationToken).ConfigureAwait(false);
        var next = pending.OrderBy(l => l.SequenceNumber).FirstOrDefault();
        if (next is null)
        {
            return new PickNextStopDto(0, Line: null);
        }

        var item = await items.GetByIdAsync(next.StockItemId, cancellationToken).ConfigureAwait(false);
        var bin = await bins.GetByIdAsync(next.WarehouseBinId, cancellationToken).ConfigureAwait(false);
        var lot = next.LotId is { } lotId ? await lots.GetByIdAsync(lotId, cancellationToken).ConfigureAwait(false) : null;
        return new PickNextStopDto(
            pending.Count,
            new PickNextStopLineDto(
                next.Id,
                next.SequenceNumber,
                bin?.Code,
                bin?.Barcode,
                next.StockItemId,
                item?.Sku,
                item?.Name,
                lot?.LotNumber,
                lot?.ExpirationDate,
                next.QuantityToPick.ToString("0.0000", CultureInfo.InvariantCulture)));
    }
}
