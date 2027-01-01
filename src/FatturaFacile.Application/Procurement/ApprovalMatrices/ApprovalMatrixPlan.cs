// <copyright file="ApprovalMatrixPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Picks the approval levels of an amount (Laravel "ApprovalMatrixEvaluatorService"): the first ordinary matrix that has a
/// tier for the amount, or approves it by itself, then the default matrix, then the fallback approver. Amounts are compared
/// without currency conversion.
/// </summary>
public static class ApprovalMatrixPlan
{
    /// <summary>
    /// Plans the approval of an amount.
    /// </summary>
    /// <param name="matrices">The active matrices of the document kind.</param>
    /// <param name="amount">The amount of the document.</param>
    /// <param name="costCenterId">The cost center of the document.</param>
    /// <returns>The levels to go through; empty when nothing has to be approved.</returns>
    public static IReadOnlyList<ApprovalLevel> Levels(IReadOnlyList<ApprovalMatrixView> matrices, decimal amount, Guid? costCenterId)
    {
        ArgumentNullException.ThrowIfNull(matrices);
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
        return fallback is null ? [] : [new ApprovalLevel(1, fallback.Matrix.FallbackApproverType!, fallback.Matrix.FallbackApproverValue!)];
    }

    private static List<ApprovalLevel> Covering(ApprovalMatrixView view, decimal amount) =>
        [.. view.Tiers.Where(tier => ApprovalMatrixEvaluation.Covers(tier, amount)).Select(tier => new ApprovalLevel(tier.TierLevel, tier.ApproverType, tier.ApproverValue))];
}
