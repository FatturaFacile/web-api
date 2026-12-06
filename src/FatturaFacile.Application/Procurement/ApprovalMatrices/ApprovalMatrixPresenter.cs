// <copyright file="ApprovalMatrixPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Maps the approval matrices to the response contracts.
/// </summary>
public static class ApprovalMatrixPresenter
{
    /// <summary>
    /// Maps a procurement matrix (with the alias of its target and the currency of its tiers).
    /// </summary>
    /// <param name="view">The matrix with its tiers.</param>
    /// <returns>The response record.</returns>
    public static ApprovalMatrixDto Procurement(ApprovalMatrixView view)
    {
        ArgumentNullException.ThrowIfNull(view);
        return new ApprovalMatrixDto(
            view.Matrix.Id,
            view.Matrix.Name,
            ApprovalMatrixTargets.AliasOf(view.Matrix.TargetEntityType),
            view.Matrix.IsActive,
            view.CostCenterId,
            [.. view.Tiers.Select(t => new ApprovalMatrixTierDto(t.TierLevel, t.ApproverType, t.ApproverValue, Threshold(t.ThresholdMin), Threshold(t.ThresholdMax), t.Currency))]);
    }

    /// <summary>
    /// Maps a supplier invoice matrix.
    /// </summary>
    /// <param name="view">The matrix with its tiers.</param>
    /// <returns>The response record.</returns>
    public static InvoiceApprovalMatrixDto Invoice(ApprovalMatrixView view)
    {
        ArgumentNullException.ThrowIfNull(view);
        return new InvoiceApprovalMatrixDto(
            view.Matrix.Id,
            view.Matrix.Name,
            view.Matrix.IsActive,
            view.CostCenterId,
            [.. view.Tiers.Select(t => new InvoiceApprovalMatrixTierDto(t.TierLevel, t.ApproverType, t.ApproverValue, Threshold(t.ThresholdMin), Threshold(t.ThresholdMax)))]);
    }

    private static string? Threshold(decimal? value) => ProcurementDecimal.Text(value, ApprovalMatrixTier.Scale);
}
