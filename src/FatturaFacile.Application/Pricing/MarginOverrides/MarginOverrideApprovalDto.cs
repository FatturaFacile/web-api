// <copyright file="MarginOverrideApprovalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Pricing.MarginOverrides;

/// <summary>
/// A margin override approval as the API exposes it: the stored attributes without "deleted_at".
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="DocumentType">The document type: sales_quote or sales_order.</param>
/// <param name="DocumentId">The document.</param>
/// <param name="CalculatedMarginPercent">The margin of the document when it was approved, two decimals.</param>
/// <param name="ThresholdPercent">The minimum margin it fell below, two decimals.</param>
/// <param name="ApprovedByUserId">The approving user.</param>
/// <param name="ApprovedAt">The approval time.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DeletedBy">The deleting user, always empty for a visible row.</param>
public sealed record MarginOverrideApprovalDto(
    Guid Id,
    Guid? TenantId,
    string DocumentType,
    Guid DocumentId,
    [property: FixedScaleDecimal(2)] decimal CalculatedMarginPercent,
    [property: FixedScaleDecimal(2)] decimal ThresholdPercent,
    Guid ApprovedByUserId,
    DateTime ApprovedAt,
    string? Notes,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    Guid? DeletedBy);
