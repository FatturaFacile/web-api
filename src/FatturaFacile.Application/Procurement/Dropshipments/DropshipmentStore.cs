// <copyright file="DropshipmentStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Finds and adds the dropshipments together with their supplier orders.
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="dropships">The dropshipments.</param>
public sealed class DropshipmentStore(IRepository<PurchaseOrder> orders, IRepository<PurchaseOrderDropship> dropships)
{
    /// <summary>
    /// Finds the dropshipment of a sales order already ordered from a supplier (an order that is not cancelled).
    /// </summary>
    /// <param name="salesOrderId">The sales order.</param>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dropshipment, or <see langword="null"/> when the sales order was not ordered from the supplier yet.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The order exists but its dropshipment does not (404).</exception>
    public Task<PurchaseOrderDropship?> FindExistingAsync(Guid salesOrderId, Guid supplierId, CancellationToken cancellationToken) =>
        FindExistingCoreAsync(salesOrderId, supplierId, cancellationToken);

    /// <summary>
    /// Adds a dropshipment.
    /// </summary>
    /// <param name="dropship">The dropshipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the dropshipment is added (not saved).</returns>
    public Task AddAsync(PurchaseOrderDropship dropship, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dropship);
        return dropships.AddAsync(dropship, cancellationToken);
    }

    private async Task<PurchaseOrderDropship?> FindExistingCoreAsync(Guid salesOrderId, Guid supplierId, CancellationToken cancellationToken)
    {
        var found = await orders.ListAsync(o => o.SalesOrderId == salesOrderId && o.SupplierId == supplierId && o.IsDropship && o.Status != PurchaseOrderStatus.Cancelled, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            return null;
        }

        var orderId = found[0].Id;
        return (await dropships.ListAsync(d => d.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw DropshipmentErrors.Missing();
    }
}
