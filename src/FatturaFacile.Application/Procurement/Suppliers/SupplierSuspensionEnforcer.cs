// <copyright file="SupplierSuspensionEnforcer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Stops the open purchasing of a suspended or blocked supplier (Laravel "EnforceSupplierSuspensionListener"): the purchase
/// orders that are still a draft or wait for approval are cancelled.
/// </summary>
/// <param name="orders">The purchase orders.</param>
public sealed class SupplierSuspensionEnforcer(IRepository<PurchaseOrder> orders)
{
    /// <summary>
    /// Cancels the draft and pending purchase orders of a supplier; the changes are saved by the caller.
    /// </summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of orders cancelled.</returns>
    public Task<int> CancelOpenOrdersAsync(Guid supplierId, CancellationToken cancellationToken) => CancelCoreAsync(supplierId, cancellationToken);

    private async Task<int> CancelCoreAsync(Guid supplierId, CancellationToken cancellationToken)
    {
        var open = await orders.ListAsync(
            o => o.SupplierId == supplierId && (o.Status == PurchaseOrderStatus.Draft || o.Status == PurchaseOrderStatus.PendingApproval),
            cancellationToken).ConfigureAwait(false);
        var cancelled = 0;
        foreach (var listed in open)
        {
            // The list is untracked: reload each order so that its change is saved.
            var order = await orders.GetByIdAsync(listed.Id, cancellationToken).ConfigureAwait(false);
            if (order is null)
            {
                continue;
            }

            order.ChangeStatus(PurchaseOrderStatus.Cancelled);
            orders.Update(order);
            cancelled++;
        }

        return cancelled;
    }
}
