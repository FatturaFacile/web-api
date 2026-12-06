// <copyright file="ApprovalMatrixEvaluation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// The pure rules shared by the planners that evaluate approval matrices (Laravel "ApprovalMatrixEvaluatorService"): the
/// cost center condition, the amount range of a tier and the automatic approval limit of a matrix.
/// </summary>
public static class ApprovalMatrixEvaluation
{
    /// <summary>
    /// Determines whether the conditions of a matrix hold for a document (a matrix of a cost center only governs that cost
    /// center; a generic matrix governs every document).
    /// </summary>
    /// <param name="view">The matrix.</param>
    /// <param name="costCenterId">The cost center of the document.</param>
    /// <returns><see langword="true"/> when the matrix applies.</returns>
    public static bool Matches(ApprovalMatrixView view, Guid? costCenterId)
    {
        ArgumentNullException.ThrowIfNull(view);
        return view.CostCenterId is null || view.CostCenterId == costCenterId;
    }

    /// <summary>
    /// Determines whether a tier applies to an amount: the lower bound is inclusive unless the tier says otherwise, the upper
    /// bound is always inclusive.
    /// </summary>
    /// <param name="tier">The tier.</param>
    /// <param name="amount">The amount of the document.</param>
    /// <returns><see langword="true"/> when the amount is inside the range of the tier.</returns>
    public static bool Covers(ApprovalMatrixTier tier, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(tier);
        var aboveMinimum = tier.ThresholdMin is not { } min || (tier.ThresholdMinInclusive ? amount >= min : amount > min);
        var belowMaximum = tier.ThresholdMax is not { } max || amount <= max;
        return aboveMinimum && belowMaximum;
    }

    /// <summary>
    /// Determines whether the matrix approves an amount by itself (the amount is strictly below its limit).
    /// </summary>
    /// <param name="view">The matrix.</param>
    /// <param name="amount">The amount of the document.</param>
    /// <returns><see langword="true"/> when no approval is needed.</returns>
    public static bool IsBelowAutoApproval(ApprovalMatrixView view, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(view);
        return view.Matrix.AutoApproveBelow is { } limit && amount < limit;
    }

    /// <summary>
    /// Determines whether a matrix has a fallback approver.
    /// </summary>
    /// <param name="view">The matrix.</param>
    /// <returns><see langword="true"/> when the fallback type and value are both set.</returns>
    public static bool HasFallback(ApprovalMatrixView view)
    {
        ArgumentNullException.ThrowIfNull(view);
        return !string.IsNullOrWhiteSpace(view.Matrix.FallbackApproverType) && !string.IsNullOrWhiteSpace(view.Matrix.FallbackApproverValue);
    }
}
