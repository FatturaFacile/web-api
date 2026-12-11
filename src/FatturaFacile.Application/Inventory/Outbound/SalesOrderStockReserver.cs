// <copyright file="SalesOrderStockReserver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Availability;
using FatturaFacile.Application.Inventory.Reservations;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Inventory.Outbound;

/// <summary>
/// Reserves the stock of a sales order (the legacy "SalesOrderReservationService"): each line whose product is a stock item takes what
/// the warehouse has available, up to the quantity of the line, and the run is recorded.
/// </summary>
/// <param name="orderItems">The sales order lines.</param>
/// <param name="stockItems">The stock items.</param>
/// <param name="runs">The reservation runs.</param>
/// <param name="planner">The allocation planner.</param>
/// <param name="allocator">The reservation allocator.</param>
/// <param name="clock">The clock.</param>
public sealed class SalesOrderStockReserver(
    IRepository<SalesOrderItem> orderItems,
    IRepository<StockItem> stockItems,
    IRepository<SalesOrderAutoReservation> runs,
    StockAllocationPlanner planner,
    StockReservationAllocator allocator,
    IDateTimeProvider clock)
{
    /// <summary>
    /// The table of the documents the stock of a sales order is held for.
    /// </summary>
    public const string ReservedForType = "sales_orders";

    /// <summary>
    /// The reason of a run of an order without stocked lines.
    /// </summary>
    public const string NoStockedLines = "The order has no lines of stocked products.";

    /// <summary>
    /// The reason of a run that found no stock to reserve.
    /// </summary>
    public const string NothingAvailable = "No stock is available to reserve.";

    /// <summary>
    /// Reserves the stock of the lines of a sales order that are not covered yet and records the run.
    /// </summary>
    /// <param name="order">The sales order.</param>
    /// <param name="warehouse">The warehouse to take the stock from.</param>
    /// <param name="expiresAt">The moment the new reservations lapse, if they do.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recorded run.</returns>
    public Task<SalesOrderAutoReservation> ReserveAsync(SalesOrder order, Warehouse warehouse, DateTime? expiresAt, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(warehouse);
        return ReserveCoreAsync(order, warehouse, expiresAt, cancellationToken);
    }

    private static SalesOrderReservationLineDto Unstocked(SalesOrderItem line) =>
        new(line.Id, StockItemId: null, Sku: null, line.Quantity, Reserved: 0m, ShortQuantity: 0m);

    private async Task<SalesOrderAutoReservation> ReserveCoreAsync(SalesOrder order, Warehouse warehouse, DateTime? expiresAt, CancellationToken cancellationToken)
    {
        var orderId = order.Id;
        var lines = (await orderItems.ListAsync(i => i.SalesOrderId == orderId, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Position).ThenBy(i => i.Id).ToList();
        var productIds = lines.Where(l => l.ProductId != null).Select(l => l.ProductId!.Value).Distinct().ToArray();
        var stockByProduct = (await stockItems.ListAsync(s => s.ProductId != null && productIds.Contains(s.ProductId.Value), cancellationToken).ConfigureAwait(false))
            .GroupBy(s => s.ProductId!.Value)
            .ToDictionary(g => g.Key, g => g.OrderBy(s => s.Id).First());

        var results = new List<SalesOrderReservationLineDto>();
        foreach (var line in lines)
        {
            if (line.ProductId is not { } productId || !stockByProduct.TryGetValue(productId, out var stock))
            {
                results.Add(Unstocked(line));
                continue;
            }

            results.Add(await ReserveLineAsync(line, stock, warehouse, expiresAt, cancellationToken).ConfigureAwait(false));
        }

        var stocked = results.Where(r => r.StockItemId is not null).ToList();
        var shortLines = stocked.Count(r => r.ShortQuantity > 0m);
        var shortQuantity = stocked.Sum(r => r.ShortQuantity);
        var anyReserved = stocked.Exists(r => r.Reserved > 0m);
        var (status, reason) = (stocked.Count, anyReserved, shortLines) switch
        {
            (0, _, _) => (SalesOrderAutoReservation.Failed, NoStockedLines),
            (_, false, _) => (SalesOrderAutoReservation.Failed, NothingAvailable),
            (_, _, 0) => (SalesOrderAutoReservation.Reserved, null),
            _ => (SalesOrderAutoReservation.Partial, null),
        };

        var run = new SalesOrderAutoReservation(orderId, warehouse.Id);
        run.AssignCompany(warehouse.CompanyId);
        run.Complete(status, stocked.Count - shortLines, shortLines, shortQuantity, JsonSerializer.Serialize(results, SalesOrderAutoReservationDto.LineOptions), reason, clock.UtcNow);
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        return run;
    }

    private async Task<SalesOrderReservationLineDto> ReserveLineAsync(SalesOrderItem line, StockItem stock, Warehouse warehouse, DateTime? expiresAt, CancellationToken cancellationToken)
    {
        var wanted = InventoryMath.Quantity(Math.Max(0m, line.Quantity - line.QuantityDelivered - line.QuantityReserved));
        var taken = 0m;
        if (wanted > 0m)
        {
            var available = (await planner.AvailabilityAsync(stock, warehouse, cancellationToken).ConfigureAwait(false))
                .Sum(a => decimal.Parse(a.QuantityAvailable, CultureInfo.InvariantCulture));
            taken = InventoryMath.Quantity(Math.Min(wanted, available));
            if (taken > 0m)
            {
                var request = new StockReservationRequest(taken, ReservedForType, line.SalesOrderId) { ExpiresAt = expiresAt };
                _ = await allocator.AllocateAsync(stock, warehouse, request, cancellationToken).ConfigureAwait(false);
                line.SetFulfillment(line.QuantityDelivered, line.QuantityReserved + taken, line.QuantityInvoiced);
                orderItems.Update(line);
            }
        }

        return new SalesOrderReservationLineDto(line.Id, stock.Id, stock.Sku, line.Quantity, line.QuantityReserved, InventoryMath.Quantity(wanted - taken));
    }
}
