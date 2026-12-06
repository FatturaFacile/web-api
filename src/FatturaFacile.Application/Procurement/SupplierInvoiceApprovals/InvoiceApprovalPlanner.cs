// <copyright file="InvoiceApprovalPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;

/// <summary>
/// Plans the approval of a supplier invoice from the approval matrices of the invoices (Laravel "ApprovalMatrixEvaluatorService"):
/// the first ordinary matrix that has a tier for the amount, or approves it by itself, then the default matrix, then the fallback
/// approver. Amounts are compared without currency conversion.
/// </summary>
/// <param name="reader">The approval matrix reader.</param>
public sealed class InvoiceApprovalPlanner(ApprovalMatrixReader reader)
{
    /// <summary>
    /// Plans the approval of an invoice.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="costCenterId">The cost center of the submission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The levels to go through; empty when nothing has to be approved.</returns>
    public Task<IReadOnlyList<InvoiceApprovalStep>> PlanAsync(PassiveInvoice invoice, Guid? costCenterId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return PlanCoreAsync(invoice, costCenterId, cancellationToken);
    }

    private static List<InvoiceApprovalStep> Covering(ApprovalMatrixView view, decimal amount) =>
        [.. view.Tiers.Where(tier => ApprovalMatrixEvaluation.Covers(tier, amount)).Select(tier => new InvoiceApprovalStep(tier.TierLevel, tier.ApproverType, tier.ApproverValue))];

    private async Task<IReadOnlyList<InvoiceApprovalStep>> PlanCoreAsync(PassiveInvoice invoice, Guid? costCenterId, CancellationToken cancellationToken)
    {
        var matrices = await reader.ActiveAsync([ApprovalMatrixTargets.StoredType(ApprovalMatrixTargets.PassiveInvoice)], cancellationToken).ConfigureAwait(false);
        var amount = invoice.TotalAmount;
        var ordinary = matrices
            .Where(view => !view.Matrix.IsDefault)
            .OrderBy(view => view.Matrix.Priority)
            .ThenBy(view => view.CostCenterId is null ? 1 : 0);
        foreach (var view in ordinary)
        {
            var matches = ApprovalMatrixEvaluation.Matches(view, costCenterId);
            var tiers = matches ? Covering(view, amount) : [];
            if (tiers.Count > 0 || (matches && ApprovalMatrixEvaluation.IsBelowAutoApproval(view, amount)))
            {
                return tiers;
            }
        }

        foreach (var view in matrices.Where(view => view.Matrix.IsDefault))
        {
            var tiers = ApprovalMatrixEvaluation.Matches(view, costCenterId) ? Covering(view, amount) : [];
            if (tiers.Count > 0 || ApprovalMatrixEvaluation.IsBelowAutoApproval(view, amount))
            {
                return tiers;
            }
        }

        var fallback = matrices.FirstOrDefault(ApprovalMatrixEvaluation.HasFallback);
        return fallback is null ? [] : [new InvoiceApprovalStep(1, fallback.Matrix.FallbackApproverType!, fallback.Matrix.FallbackApproverValue!)];
    }
}
