// <copyright file="MarginOverridePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Pricing;

namespace FatturaFacile.Application.Pricing.MarginOverrides;

/// <summary>
/// Builds the view of a margin override approval.
/// </summary>
public static class MarginOverridePresenter
{
    /// <summary>Builds the view.</summary>
    /// <param name="approval">The approval.</param>
    /// <returns>The view.</returns>
    public static MarginOverrideApprovalDto Present(MarginOverrideApproval approval)
    {
        ArgumentNullException.ThrowIfNull(approval);
        return new MarginOverrideApprovalDto(
            approval.Id,
            approval.TenantId,
            approval.DocumentType,
            approval.DocumentId,
            approval.CalculatedMarginPercent,
            approval.ThresholdPercent,
            approval.ApprovedByUserId,
            approval.ApprovedAt,
            approval.Notes,
            approval.CreatedAt,
            approval.UpdatedAt,
            approval.CreatedBy,
            approval.UpdatedBy,
            approval.DeletedBy);
    }
}
