// <copyright file="TransferOrderDtoBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Builds the transfer order resource (the legacy "TransferOrderController::order"): the order with its lines and the lots shipped for
/// each line.
/// </summary>
/// <param name="lines">The lines.</param>
/// <param name="lineLots">The lots shipped for the lines.</param>
public sealed class TransferOrderDtoBuilder(IRepository<TransferOrderLine> lines, IRepository<TransferOrderLineLot> lineLots)
{
    /// <summary>
    /// Formats a quantity with four decimals.
    /// </summary>
    /// <param name="value">The quantity.</param>
    /// <returns>The text.</returns>
    public static string Format(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    /// <summary>
    /// Builds the resources of orders.
    /// </summary>
    /// <param name="orders">The orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resources, in the order of the orders.</returns>
    public Task<IReadOnlyList<TransferOrderDto>> BuildAsync(IReadOnlyCollection<TransferOrder> orders, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(orders);
        return BuildCoreAsync(orders, cancellationToken);
    }

    private static TransferOrderLineDto ToLineDto(TransferOrderLine line, IReadOnlyList<TransferOrderLineLot> shipped) =>
        new(
            line.Id,
            line.StockItemId,
            line.LotId,
            Format(line.Quantity),
            Format(line.QuantityShipped),
            Format(line.QuantityReceived),
            Format(line.QuantityDamaged),
            Format(line.Outstanding),
            [.. shipped.Select(l => new TransferOrderLotDto(l.LotId, Format(l.QuantityShipped), Format(l.QuantityReceived)))]);

    private async Task<IReadOnlyList<TransferOrderDto>> BuildCoreAsync(IReadOnlyCollection<TransferOrder> orders, CancellationToken cancellationToken)
    {
        var orderIds = orders.Select(o => o.Id).ToArray();
        var lineRows = (await lines.ListAsync(l => orderIds.Contains(l.TransferOrderId), cancellationToken).ConfigureAwait(false)).OrderBy(l => l.Id).ToList();
        var lineIds = lineRows.Select(l => l.Id).ToArray();
        var lotRows = lineIds.Length == 0
            ? []
            : (await lineLots.ListAsync(l => lineIds.Contains(l.TransferOrderLineId), cancellationToken).ConfigureAwait(false)).OrderBy(l => l.Id).ToList();
        var lotsByLine = lotRows.GroupBy(l => l.TransferOrderLineId).ToDictionary(g => g.Key, g => (IReadOnlyList<TransferOrderLineLot>)[.. g]);
        var linesByOrder = lineRows.GroupBy(l => l.TransferOrderId).ToDictionary(g => g.Key);
        return
        [
            .. orders.Select(o => new TransferOrderDto(
                o.Id,
                o.TransferNumber,
                o.SourceWarehouseId,
                o.DestinationWarehouseId,
                o.TransitBinId,
                o.Status,
                o.Purpose,
                o.IsInterCompany,
                o.DeliveryNoteId,
                o.InterCompanyInvoiceId,
                o.ApprovedAt,
                o.ClosedAt,
                o.RequestedDate,
                o.ShippedAt,
                o.ReceivedAt,
                o.Notes,
                linesByOrder.TryGetValue(o.Id, out var own) ? [.. own.Select(l => ToLineDto(l, lotsByLine.GetValueOrDefault(l.Id) ?? []))] : [])),
        ];
    }
}
