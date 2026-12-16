// <copyright file="VlmRequestReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Presents lift requests with their lift and stock item.
/// </summary>
/// <param name="devices">The lifts.</param>
/// <param name="items">The stock items.</param>
public sealed class VlmRequestReader(IRepository<VlmDevice> devices, IRepository<StockItem> items)
{
    /// <summary>Presents the requests.</summary>
    /// <param name="requests">The requests.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One line per request, in the order given.</returns>
    public Task<IReadOnlyList<VlmRequestDto>> PresentAsync(IReadOnlyList<VlmRequest> requests, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requests);
        return PresentCoreAsync(requests, cancellationToken);
    }

    private async Task<IReadOnlyList<VlmRequestDto>> PresentCoreAsync(IReadOnlyList<VlmRequest> requests, CancellationToken cancellationToken)
    {
        var deviceIds = requests.Select(r => r.VlmDeviceId).Distinct().ToList();
        var itemIds = requests.Where(r => r.StockItemId is not null).Select(r => r.StockItemId!.Value).Distinct().ToList();
        var deviceRows = deviceIds.Count == 0 ? [] : await devices.ListAsync(d => deviceIds.Contains(d.Id), cancellationToken).ConfigureAwait(false);
        var itemRows = itemIds.Count == 0 ? [] : await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        var deviceById = deviceRows.ToDictionary(d => d.Id, d => new VlmRequestDeviceDto(d.Id, d.Code, d.Name, d.Vendor));
        var itemById = itemRows.ToDictionary(i => i.Id, i => new VlmRequestItemDto(i.Id, i.Sku));
        return
        [
            .. requests.Select(r => new VlmRequestDto(
                r.Id,
                r.VlmDeviceId,
                r.CorrelationId,
                r.RequestType,
                r.Status,
                r.TrayCode,
                r.Bay,
                r.PositionCode,
                r.StockItemId,
                r.LotId,
                r.Quantity,
                r.QuantityConfirmed,
                r.PickingTaskId,
                r.PickingTaskLineId,
                r.ExternalReference,
                r.Attempts,
                r.ErrorMessage,
                r.DispatchedAt,
                r.CompletedAt,
                deviceById.GetValueOrDefault(r.VlmDeviceId),
                r.StockItemId is { } item ? itemById.GetValueOrDefault(item) : null,
                r.CreatedAt,
                r.UpdatedAt)),
        ];
    }
}
