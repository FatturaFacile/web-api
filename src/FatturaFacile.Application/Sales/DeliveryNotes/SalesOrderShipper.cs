// <copyright file="SalesOrderShipper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Ships an order from the sales API (Laravel "ConvertOrderToDeliveryNote" and the order half of
/// "DeliveryFulfillmentService"): the delivery note is created and issued at once. It ships the requested quantities
/// (order line to quantity), each within the open quantity of its line, or every open quantity; the delivered quantity
/// of each line grows, the order moves to in fulfillment, or to shipped when every line is delivered, and the open rest
/// stays as the backorder. Stock movements and reservations belong to the inventory module, which is not ported yet.
/// </summary>
/// <param name="orderLines">The order line store.</param>
/// <param name="orderItems">The order line repository.</param>
/// <param name="registrar">The delivery note registrar.</param>
/// <param name="noteLines">The delivery note line store.</param>
/// <param name="dispatcher">The service that issues a note.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="events">The document timeline.</param>
public sealed class SalesOrderShipper(
    SalesOrderLineStore orderLines,
    IRepository<SalesOrderItem> orderItems,
    DeliveryNoteRegistrar registrar,
    DeliveryNoteLineStore noteLines,
    DeliveryNoteDispatcher dispatcher,
    ITenantCalendar calendar,
    IDocumentEventRecorder events)
{
    private const string LinesField = "lines";
    private const int QuantityDecimals = 4;

    /// <summary>
    /// Creates and issues the delivery note of an order; nothing is saved.
    /// </summary>
    /// <param name="order">The tracked order.</param>
    /// <param name="lines">The quantities to ship by order line identifier; every open quantity when empty or missing.</param>
    /// <param name="transport">The transport data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued delivery note, tracked for insertion.</returns>
    /// <exception cref="RequestValidationException">The order cannot be delivered, a line is not of the order, a quantity exceeds the open one, or nothing is left to deliver.</exception>
    public Task<DeliveryNote> ShipAsync(SalesOrder order, IReadOnlyDictionary<string, decimal>? lines, DeliveryNoteTransport transport, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(transport);
        return ShipCoreAsync(order, lines, transport, issue: true, cancellationToken);
    }

    /// <summary>
    /// Creates the delivery note of an order as a draft, without issuing it: the delivered quantities of the order lines and
    /// the order status follow like for an issued note (Laravel "DeliveryFulfillmentService::createDeliveryNote"), and the
    /// goods leave later, when the note is dispatched. Nothing is saved.
    /// </summary>
    /// <param name="order">The tracked order.</param>
    /// <param name="lines">The quantities to ship by order line identifier; every open quantity when empty or missing.</param>
    /// <param name="transport">The transport data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft delivery note, tracked for insertion.</returns>
    /// <exception cref="RequestValidationException">The order cannot be delivered, a line is not of the order, a quantity exceeds the open one, or nothing is left to deliver.</exception>
    public Task<DeliveryNote> CreateDraftAsync(SalesOrder order, IReadOnlyDictionary<string, decimal>? lines, DeliveryNoteTransport transport, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(transport);
        return ShipCoreAsync(order, lines, transport, issue: false, cancellationToken);
    }

    private static decimal Round(decimal quantity) => Math.Round(quantity, QuantityDecimals, MidpointRounding.AwayFromZero);

    private static DeliveryNoteLineInput ToLine(SalesOrderItem item, decimal quantity) =>
        new(item.Id, item.ProductId, item.Description, quantity, item.UnitPrice, item.TaxRate, item.Uom);

    private static Dictionary<Guid, decimal> Request(IReadOnlyList<SalesOrderItem> items, IReadOnlyDictionary<string, decimal> lines)
    {
        var requested = new Dictionary<Guid, decimal>();
        var index = 0;
        foreach (var (key, quantity) in lines)
        {
            if (!Guid.TryParse(key, out var id) || items.All(item => item.Id != id))
            {
                throw RequestValidationException.ForField(
                    $"items.{index.ToString(CultureInfo.InvariantCulture)}.sales_order_item_id",
                    "This line does not belong to the order.");
            }

            requested[id] = requested.GetValueOrDefault(id) + quantity;
            index++;
        }

        return requested;
    }

    private static List<(SalesOrderItem Item, decimal Quantity)> QuantitiesToShip(IReadOnlyList<SalesOrderItem> items, IReadOnlyDictionary<string, decimal>? lines)
    {
        var requested = lines is { Count: > 0 }
            ? Request(items, lines)
            : items.ToDictionary(item => item.Id, item => Math.Max(0m, item.OpenQuantity));
        var toShip = new List<(SalesOrderItem, decimal)>();
        foreach (var (id, requestedQuantity) in requested)
        {
            var item = items.First(i => i.Id == id);
            var quantity = Round(requestedQuantity);
            if (quantity <= 0)
            {
                continue;
            }

            if (quantity > Math.Max(0m, item.OpenQuantity))
            {
                throw RequestValidationException.ForField(LinesField, $"The quantity of '{item.Description}' exceeds the open quantity of the order line.");
            }

            toShip.Add((item, quantity));
        }

        return toShip.Count == 0
            ? throw RequestValidationException.ForField(LinesField, "Nothing left to deliver.")
            : toShip;
    }

    private async Task<DeliveryNote> ShipCoreAsync(SalesOrder order, IReadOnlyDictionary<string, decimal>? lines, DeliveryNoteTransport transport, bool issue, CancellationToken cancellationToken)
    {
        SalesOrderLifecycleRules.AssertDeliverable(order);
        var items = await orderLines.ListAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var toShip = QuantitiesToShip(items, lines);

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var note = await registrar.RegisterAsync(order.ContactId, today, order.Id, transport, order.ShippingAddress, fallbackNotes: null, cancellationToken).ConfigureAwait(false);
        await noteLines.AddAsync(note, [.. toShip.Select(line => ToLine(line.Item, line.Quantity))], cancellationToken).ConfigureAwait(false);
        foreach (var (item, quantity) in toShip)
        {
            item.SetFulfillment(Round(item.QuantityDelivered + quantity), item.QuantityReserved, item.QuantityInvoiced);
            orderItems.Update(item);
        }

        order.RecordDelivery(items);
        if (issue)
        {
            await dispatcher.DispatchAsync(note, cancellationToken).ConfigureAwait(false);
        }

        await events.RecordAsync(
            DocumentTypes.SalesOrder,
            order.Id,
            "delivery_note_created",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["delivery_note_id"] = note.Id },
            cancellationToken).ConfigureAwait(false);
        return note;
    }
}
