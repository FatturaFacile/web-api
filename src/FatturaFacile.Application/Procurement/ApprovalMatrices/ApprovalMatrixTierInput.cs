// <copyright file="ApprovalMatrixTierInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// A tier of an approval matrix in a request. Every value is optional here because the validator reports the missing ones.
/// </summary>
/// <param name="TierLevel">The level (1 to 20).</param>
/// <param name="ApproverType">The approver type, "role" or "user".</param>
/// <param name="ApproverValue">The role, or the identifier of the user.</param>
/// <param name="ThresholdMin">The lower threshold.</param>
/// <param name="ThresholdMax">The upper threshold.</param>
/// <param name="Currency">The currency of the thresholds (procurement matrices only).</param>
public sealed record ApprovalMatrixTierInput(int? TierLevel, string? ApproverType, string? ApproverValue, decimal? ThresholdMin, decimal? ThresholdMax, string? Currency);
