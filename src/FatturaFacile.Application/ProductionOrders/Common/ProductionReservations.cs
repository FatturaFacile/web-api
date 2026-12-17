// <copyright file="ProductionReservations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>Releases what an order still has reserved.</summary>
/// <param name="lines">The order lines.</param>
/// <param name="issuer">The stock reservations.</param>
public sealed class ProductionReservations(IRepository<ProductionOrderLine> lines, ProductionStockIssuer issuer)
{
    /// <summary>Releases every reservation of the lines of the order.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task ReleaseAllAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var held = await lines.ListAsync(l => l.ProductionOrderId == orderId && l.ReservationId != null, cancellationToken).ConfigureAwait(false);
        foreach (var line in held)
        {
            await issuer.ReleaseAsync(line.ReservationId, cancellationToken).ConfigureAwait(false);
            line.ReservationId = null;
            line.AllocatedQuantity = 0m;
            lines.Update(line);
        }
    }
}
