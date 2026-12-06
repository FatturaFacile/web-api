// <copyright file="RequisitionApprovalPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Resolves the approval chain of a requisition (Laravel "Mod006ApprovalWorkflowAdapter::resolveApprovalChain" over
/// "ApprovalMatrixEvaluatorService"). The active approval matrices for requisitions decide: the ordinary matrices are tried by
/// priority (a matrix of the cost center of the requisition before a generic one) and the first that gives a tier, or that
/// approves the amount by itself, wins; the default matrix and the fallback approver come last. A tier applies to every
/// amount inside its range. When the tenant has no matrix at all, the default delegation tiers of
/// <see cref="RequisitionApprovalChain"/> apply. An empty chain means the requisition is approved at once.
/// </summary>
/// <param name="reader">The reader of the approval matrices.</param>
public sealed class RequisitionApprovalPlanner(ApprovalMatrixReader reader)
{
    private const int FallbackLevel = 1;

    /// <summary>
    /// Resolves the tiers a requisition has to pass.
    /// </summary>
    /// <param name="requisition">The requisition that is being submitted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tiers, lowest level first; empty when no approval is needed.</returns>
    public Task<IReadOnlyList<ApprovalTier>> PlanAsync(PurchaseRequisition requisition, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requisition);
        return PlanCoreAsync(requisition, cancellationToken);
    }

    private static List<ApprovalTier> TiersOf(ApprovalMatrixView view, PurchaseRequisition requisition)
    {
        if (!ApprovalMatrixEvaluation.Matches(view, requisition.CostCenterId))
        {
            return [];
        }

        var covering = view.Tiers
            .Where(tier => ApprovalMatrixEvaluation.Covers(tier, requisition.TotalEstimatedAmount))
            .OrderBy(tier => tier.TierLevel)
            .Select(tier => Tier(tier.TierLevel, tier.ApproverType, tier.ApproverValue));
        return [.. covering];
    }

    private static ApprovalTier Tier(int level, string approverType, string approverValue) =>
        new(level, approverType, approverValue, Label(approverValue), ThresholdMin: null);

    private static string Label(string approverValue)
    {
        var spaced = approverValue.Replace('_', ' ');
        return spaced.Length == 0 ? spaced : char.ToUpperInvariant(spaced[0]) + spaced[1..];
    }

    private static int CostCenterRank(ApprovalMatrixView view) => view.CostCenterId is null ? 1 : 0;

    private static List<ApprovalTier>? FromOrdinary(IEnumerable<ApprovalMatrixView> matrices, PurchaseRequisition requisition)
    {
        var ordinary = matrices
            .Where(view => !view.Matrix.IsDefault)
            .OrderBy(view => view.Matrix.Priority)
            .ThenBy(CostCenterRank)
            .ThenBy(view => view.Matrix.Code, StringComparer.Ordinal);
        foreach (var view in ordinary)
        {
            var tiers = TiersOf(view, requisition);
            if (tiers.Count > 0 || (ApprovalMatrixEvaluation.IsBelowAutoApproval(view, requisition.TotalEstimatedAmount) && ApprovalMatrixEvaluation.Matches(view, requisition.CostCenterId)))
            {
                return tiers;
            }
        }

        return null;
    }

    private static List<ApprovalTier>? FromDefault(IEnumerable<ApprovalMatrixView> matrices, PurchaseRequisition requisition)
    {
        foreach (var view in matrices.Where(view => view.Matrix.IsDefault))
        {
            var tiers = TiersOf(view, requisition);
            if (tiers.Count > 0 || ApprovalMatrixEvaluation.IsBelowAutoApproval(view, requisition.TotalEstimatedAmount))
            {
                return tiers;
            }
        }

        return null;
    }

    private static List<ApprovalTier>? FromFallback(IEnumerable<ApprovalMatrixView> matrices) =>
        matrices.FirstOrDefault(ApprovalMatrixEvaluation.HasFallback) is { } view
            ? [Tier(FallbackLevel, view.Matrix.FallbackApproverType!, view.Matrix.FallbackApproverValue!)]
            : null;

    private async Task<IReadOnlyList<ApprovalTier>> PlanCoreAsync(PurchaseRequisition requisition, CancellationToken cancellationToken)
    {
        var matrices = await reader.ActiveAsync([ApprovalMatrixTargets.StoredType(ApprovalMatrixTargets.PurchaseRequisition)], cancellationToken).ConfigureAwait(false);
        return matrices.Count == 0
            ? RequisitionApprovalChain.Resolve(requisition.TotalEstimatedAmount)
            : FromOrdinary(matrices, requisition) ?? FromDefault(matrices, requisition) ?? FromFallback(matrices) ?? [];
    }
}
