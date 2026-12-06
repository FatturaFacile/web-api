// <copyright file="DropshipOrderWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Writes the supplier order of a dropship sales order: one line per requested item of the sales order, ordered in the
/// quantity of the item, linked to it and shipped to the address of the final customer. The order is added to the
/// repository; the caller saves it.
/// </summary>
/// <param name="salesItems">The items of the sales orders.</param>
/// <param name="writer">The writer of the purchase orders.</param>
public sealed class DropshipOrderWriter(IRepository<SalesOrderItem> salesItems, PurchaseOrderWriter writer)
{
    private const int DefaultLeadDays = 7;
    private const string LinesField = "lines";

    /// <summary>
    /// Creates the supplier order.
    /// </summary>
    /// <param name="salesOrder">The dropship sales order.</param>
    /// <param name="input">The validated request.</param>
    /// <param name="address">The recipient address, as the resolver built it.</param>
    /// <param name="today">The day of the order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new order, linked to the sales order.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A requested item is not on the sales order, the sales order has no lines or a line cannot be ordered (422).</exception>
    public Task<PurchaseOrder> WriteAsync(SalesOrder salesOrder, DropshipmentInput input, IReadOnlyDictionary<string, string> address, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(salesOrder);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(address);
        return WriteCoreAsync(salesOrder, input, address, today, cancellationToken);
    }

    private static PurchaseOrderLineInput LineOf(SalesOrderItem item, DropshipLineInput requested, DateOnly expected) => new()
    {
        Description = item.Description,
        QuantityOrdered = item.Quantity,
        SalesOrderLineId = item.Id,
        SupplierCatalogId = requested.SupplierCatalogId,
        UnitPrice = requested.UnitPrice,
        Uom = requested.Uom,
        BaseUom = requested.BaseUom,
        UomConversionFactor = requested.UomConversionFactor,
        DiscountCascade = requested.DiscountCascade,
        ExpectedDeliveryDate = expected,
    };

    private static List<(Guid ItemId, DropshipLineInput Line)> Requested(DropshipmentInput input, IReadOnlyList<SalesOrderItem> items)
    {
        var requested = new List<(Guid ItemId, DropshipLineInput Line)>();
        if (input.Lines is not { Count: > 0 } given)
        {
            requested.AddRange(items.Select(item => (item.Id, new DropshipLineInput { SalesOrderItemId = item.Id })));
            return requested;
        }

        foreach (var line in given)
        {
            var itemId = line.SalesOrderItemId!.Value;
            var at = requested.FindIndex(r => r.ItemId == itemId);
            if (at >= 0)
            {
                requested[at] = (itemId, line);
            }
            else
            {
                requested.Add((itemId, line));
            }
        }

        return requested;
    }

    private static PurchaseOrderInput OrderInput(DropshipmentInput input, SalesOrder salesOrder, IReadOnlyDictionary<string, string> address, DateOnly today, List<PurchaseOrderLineInput> lines) => new()
    {
        SupplierId = new Optional<Guid?>(input.SupplierId),
        OrderDate = new Optional<DateOnly?>(today),
        ExpectedDeliveryDate = new Optional<DateOnly?>(lines[0].ExpectedDeliveryDate),
        OrderType = new Optional<string?>(PurchaseOrderTypes.Dropship),
        Currency = new Optional<string?>(ProcurementInputs.Text(input.Currency) ?? salesOrder.Currency),
        ExchangeRate = new Optional<decimal?>(input.ExchangeRate ?? 1m),
        ShippingAddress = new Optional<string?>(JsonSerializer.Serialize(address)),
        Notes = new Optional<string?>(input.Notes),
        Lines = new Optional<IReadOnlyList<PurchaseOrderLineInput>?>(lines),
    };

    private async Task<PurchaseOrder> WriteCoreAsync(SalesOrder salesOrder, DropshipmentInput input, IReadOnlyDictionary<string, string> address, DateOnly today, CancellationToken cancellationToken)
    {
        var items = (await salesItems.ListAsync(i => i.SalesOrderId == salesOrder.Id, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Position).ToList();
        var requested = Requested(input, items);
        if (requested.Exists(r => items.TrueForAll(i => i.Id != r.ItemId)))
        {
            throw ProcurementErrors.RuleViolation(LinesField, "A sales order line does not belong to the sales order.");
        }

        if (requested.Count == 0)
        {
            throw ProcurementErrors.RuleViolation(LinesField, "The sales order has no lines to order.");
        }

        var expected = input.ExpectedDeliveryDate ?? salesOrder.RequestedDeliveryDate ?? today.AddDays(DefaultLeadDays);
        var lines = requested.ConvertAll(r => LineOf(items.First(i => i.Id == r.ItemId), r.Line, expected));
        var order = await writer.CreateAsync(OrderInput(input, salesOrder, address, today, lines), cancellationToken).ConfigureAwait(false);
        order.LinkDropship(salesOrder.Id);
        return order;
    }
}
