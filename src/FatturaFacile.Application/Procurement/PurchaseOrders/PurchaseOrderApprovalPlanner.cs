// <copyright file="PurchaseOrderApprovalPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Decides whether a purchase order needs an approval step when it is submitted. The approval matrices of the tenant
/// decide, as in Laravel "ApprovalMatrixEvaluatorService": the matrices are tried by priority (a matrix of the cost center
/// of the order before a generic one), a tier applies to every amount inside its range, an amount below the automatic
/// approval limit needs nothing, the default matrices and then the fallback approvers come last. The workflow engine is
/// not ported, so a matched order waits in "pending_approval" for the manual decision; without any matrix it is approved
/// at once.
/// </summary>
/// <param name="reader">The reader of the approval matrices.</param>
public sealed class PurchaseOrderApprovalPlanner(ApprovalMatrixReader reader)
{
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

    private static bool HasTier(ApprovalMatrixView view, PurchaseOrder order, decimal amount) =>
        ApprovalMatrixEvaluation.Matches(view, order.CostCenterId) && view.Tiers.Any(tier => ApprovalMatrixEvaluation.Covers(tier, amount));

    private async Task<bool> RequiresCoreAsync(PurchaseOrder order, CancellationToken cancellationToken)
    {
        var matrices = await reader.ActiveAsync([ApprovalMatrixTargets.StoredType(ApprovalMatrixTargets.PurchaseOrder)], cancellationToken).ConfigureAwait(false);
        var amount = order.TotalAmount;
        var ordinary = matrices
            .Where(view => !view.Matrix.IsDefault)
            .OrderBy(view => view.Matrix.Priority)
            .ThenBy(view => view.CostCenterId is null ? 1 : 0)
            .ToList();
        foreach (var view in ordinary)
        {
            if (HasTier(view, order, amount))
            {
                return true;
            }

            if (ApprovalMatrixEvaluation.Matches(view, order.CostCenterId) && ApprovalMatrixEvaluation.IsBelowAutoApproval(view, amount))
            {
                return false;
            }
        }

        foreach (var view in matrices.Where(view => view.Matrix.IsDefault))
        {
            if (HasTier(view, order, amount))
            {
                return true;
            }

            if (ApprovalMatrixEvaluation.IsBelowAutoApproval(view, amount))
            {
                return false;
            }
        }

        return matrices.Any(ApprovalMatrixEvaluation.HasFallback);
    }
}
