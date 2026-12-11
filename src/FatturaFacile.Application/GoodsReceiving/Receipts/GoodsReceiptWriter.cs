// <copyright file="GoodsReceiptWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Validates a receipt payload against the purchase order and writes the header, the lines and the tracking of the draft
/// (Laravel "GoodsReceiptService::fill"): the order must be receivable, the lines must belong to it once each, and every
/// storage location must be a bin of the receiving warehouse.
/// </summary>
/// <param name="references">The records the receipt refers to.</param>
/// <param name="locations">The storage bins.</param>
/// <param name="itemIndex">The stock item of the order lines.</param>
/// <param name="lineWriter">The line writer.</param>
public sealed class GoodsReceiptWriter(
    ReceiptReferences references,
    WarehouseLocations locations,
    OrderLineItemIndex itemIndex,
    GoodsReceiptLineWriter lineWriter)
{
    /// <summary>
    /// Writes the header, lines and tracking of a receipt from a payload.
    /// </summary>
    /// <param name="receipt">The receipt, new or being replaced.</param>
    /// <param name="command">The payload, already validated.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the receipt is written (not saved).</returns>
    public Task WriteAsync(GoodsReceivingReceipt receipt, CreateGoodsReceiptCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(command);
        return WriteCoreAsync(receipt, command, cancellationToken);
    }

    private static GoodsReceivingHeader Header(CreateGoodsReceiptCommand command) =>
        new(
            command.SupplierDdtNumber.Value!,
            command.SupplierDdtDate.Value,
            command.PhysicalArrivalDate.Value!.Value,
            command.CarrierName.Value,
            command.TrackingNumber.Value,
            command.PackageCount.Value!.Value,
            command.PackageCondition.Value!,
            command.PackageConditionNotes.Value,
            command.Notes.Value);

    private static List<Guid> LocationIds(IReadOnlyList<GoodsReceiptLineInput> lines)
    {
        var ids = new List<Guid>();
        foreach (var line in lines)
        {
            if (line.DestinationLocationId.Value is { } destination)
            {
                ids.Add(destination);
            }

            ids.AddRange((line.Tracking.Value ?? []).Where(t => t.StorageLocationId.Value is not null).Select(t => t.StorageLocationId.Value!.Value));
        }

        return [.. ids.Distinct()];
    }

    private static ToleranceWarningDto Warning(GoodsReceivingLine line, Guid orderLineId)
    {
        var over = ToleranceStatuses.IsOver(line.ToleranceStatus);
        return new ToleranceWarningDto(
            orderLineId,
            line.LineNumber,
            line.ToleranceStatus,
            Math.Round(line.VariancePct, 2, MidpointRounding.AwayFromZero),
            Math.Round(over ? line.OverDeliveryPctApplied : line.UnderDeliveryPctApplied, 2, MidpointRounding.AwayFromZero));
    }

    private async Task WriteCoreAsync(GoodsReceivingReceipt receipt, CreateGoodsReceiptCommand command, CancellationToken cancellationToken)
    {
        var order = await references.OrderAsync(command.PurchaseOrderId.Value!.Value, cancellationToken).ConfigureAwait(false);
        if (order is null || !PurchaseOrderStatus.IsReceivable(order.Status))
        {
            throw GoodsReceivingErrors.OrderNotReceivable(order?.Status ?? "missing");
        }

        var warehouse = await references.WarehouseAsync(command.WarehouseId.Value!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw GoodsReceivingErrors.NoWarehouse();
        var inputs = command.Lines.Value!;
        var lines = await references.LinesOfOrderAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var orderLineById = lines.ToDictionary(l => l.Id);
        var itemByLine = await itemIndex.ForLinesAsync([.. lines], cancellationToken).ConfigureAwait(false);
        await AssertLocationsAsync(inputs, warehouse.Id, cancellationToken).ConfigureAwait(false);

        receipt.WriteHeader(order.Id, order.SupplierId, warehouse.Id, Header(command));
        var warnings = new List<ToleranceWarningDto>();
        var seen = new HashSet<Guid>();
        for (var index = 0; index < inputs.Count; index++)
        {
            var input = inputs[index];
            var number = index + 1;
            if (!orderLineById.TryGetValue(input.PurchaseOrderLineId.Value!.Value, out var orderLine))
            {
                throw GoodsReceivingErrors.LineNotOnOrder(number);
            }

            if (!seen.Add(orderLine.Id))
            {
                throw GoodsReceivingErrors.DuplicateLine(number);
            }

            _ = itemByLine.TryGetValue(orderLine.Id, out var item);
            var line = await lineWriter.WriteAsync(receipt, order, orderLine, item, input, number, cancellationToken).ConfigureAwait(false);
            if (ToleranceStatuses.IsBlocked(line.ToleranceStatus) || ToleranceStatuses.IsWarning(line.ToleranceStatus))
            {
                warnings.Add(Warning(line, orderLine.Id));
            }
        }

        receipt.SetWarnings(GoodsReceiptViewBuilder.SerializeWarnings(warnings));
    }

    private async Task AssertLocationsAsync(IReadOnlyList<GoodsReceiptLineInput> inputs, Guid warehouseId, CancellationToken cancellationToken)
    {
        var ids = LocationIds(inputs);
        if (ids.Count == 0)
        {
            return;
        }

        var valid = await locations.BelongingAsync(warehouseId, ids, cancellationToken).ConfigureAwait(false);
        var invalid = ids.Where(id => !valid.Contains(id)).Cast<Guid?>().FirstOrDefault();
        if (invalid is { } wrong)
        {
            throw GoodsReceivingErrors.WrongWarehouseLocation(wrong);
        }
    }
}
