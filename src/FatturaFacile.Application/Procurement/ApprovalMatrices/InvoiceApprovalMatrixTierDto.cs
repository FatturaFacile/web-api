// <copyright file="InvoiceApprovalMatrixTierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// A tier of a supplier invoice approval matrix as the API returns it.
/// </summary>
/// <param name="TierLevel">The level.</param>
/// <param name="ApproverType">The approver type.</param>
/// <param name="ApproverValue">The role, or the identifier of the user.</param>
/// <param name="ThresholdMin">The lower threshold, with four decimals.</param>
/// <param name="ThresholdMax">The upper threshold, with four decimals.</param>
public sealed record InvoiceApprovalMatrixTierDto(int TierLevel, string ApproverType, string ApproverValue, string? ThresholdMin, string? ThresholdMax);
