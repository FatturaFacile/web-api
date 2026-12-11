// <copyright file="SalesOrderStockReleaser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Reservations;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Inventory.Outbound;

/// <summary>
/// Releases the stock a sales order holds (the legacy "SalesOrderReservationService::release").
/// </summary>
/// <param name="orderItems">The sales order lines.</param>
/// <param name="reservations">The reservations.</param>
/// <param name="releaser">The reservation releaser.</param>
public sealed class SalesOrderStockReleaser(IRepository<SalesOrderItem> orderItems, IRepository<StockReservation> reservations, StockReservationReleaser releaser)
{
    /// <summary>
    /// Releases every reservation the sales order holds and clears the reserved quantity of its lines.
    /// </summary>
    /// <param name="order">The sales order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of reservations released.</returns>
    public Task<int> ReleaseAsync(SalesOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return ReleaseCoreAsync(order, cancellationToken);
    }

    private async Task<int> ReleaseCoreAsync(SalesOrder order, CancellationToken cancellationToken)
    {
        var orderId = order.Id;
        var held = await reservations.ListAsync(r => r.ReservedForType == SalesOrderStockReserver.ReservedForType && r.ReservedForId == orderId && r.Status == StockReservation.Active, cancellationToken).ConfigureAwait(false);
        var released = 0;
        foreach (var reservation in held)
        {
            if (await releaser.ReleaseAsync(reservation, cancellationToken).ConfigureAwait(false))
            {
                released++;
            }
        }

        var lines = await orderItems.ListAsync(i => i.SalesOrderId == orderId, cancellationToken).ConfigureAwait(false);
        foreach (var line in lines.Where(l => l.QuantityReserved > 0m))
        {
            line.SetFulfillment(line.QuantityDelivered, 0m, line.QuantityInvoiced);
            orderItems.Update(line);
        }

        return released;
    }
}
