// <copyright file="PurchaseOrderAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Loads the purchase orders of the active tenant and company for the procurement handlers.
/// </summary>
/// <param name="orders">The purchase orders (tenant and company scoped).</param>
public sealed class PurchaseOrderAccess(IRepository<PurchaseOrder> orders)
{
    /// <summary>
    /// Loads an order.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked order.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The order does not exist for the tenant and company.</exception>
    public Task<PurchaseOrder> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    private async Task<PurchaseOrder> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ProcurementErrors.PurchaseOrderMissing();
}
