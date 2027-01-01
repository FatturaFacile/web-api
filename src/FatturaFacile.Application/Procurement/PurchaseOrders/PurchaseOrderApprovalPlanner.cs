// <copyright file="PurchaseOrderApprovalPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Plans the approval of a purchase order from the approval matrices of the orders (see <see cref="ApprovalMatrixPlan"/>):
/// the levels run as a workflow instance; without any level the order is approved at once.
/// </summary>
/// <param name="reader">The reader of the approval matrices.</param>
public sealed class PurchaseOrderApprovalPlanner(ApprovalMatrixReader reader)
{
    /// <summary>
    /// Plans the approval of an order.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The levels to go through; empty when nothing has to be approved.</returns>
    public Task<IReadOnlyList<ApprovalLevel>> PlanAsync(PurchaseOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return PlanCoreAsync(order, cancellationToken);
    }

    /// <summary>
    /// Determines whether the order has to wait for an approval.
    /// </summary>
    /// <param name="order">The order that is being submitted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when a matrix gives an approval level for the order.</returns>
    public Task<bool> RequiresApprovalAsync(PurchaseOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return RequiresCoreAsync(order, cancellationToken);
    }

    private async Task<bool> RequiresCoreAsync(PurchaseOrder order, CancellationToken cancellationToken) =>
        (await PlanCoreAsync(order, cancellationToken).ConfigureAwait(false)).Count > 0;

    private async Task<IReadOnlyList<ApprovalLevel>> PlanCoreAsync(PurchaseOrder order, CancellationToken cancellationToken)
    {
        var matrices = await reader.ActiveAsync([ApprovalMatrixTargets.StoredType(ApprovalMatrixTargets.PurchaseOrder)], cancellationToken).ConfigureAwait(false);
        return ApprovalMatrixPlan.Levels(matrices, order.TotalAmount, order.CostCenterId);
    }
}
