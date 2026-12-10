// <copyright file="MarginPolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Pricing.MarginPolicies;

/// <summary>
/// A margin policy as the API exposes it: the stored attributes without "deleted_at".
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="Scope">The scope: GLOBAL, CATEGORY, PRODUCT or PRICE_LIST.</param>
/// <param name="ScopeId">The scoped record.</param>
/// <param name="MinMarginPercent">The minimum margin in percent, two decimals.</param>
/// <param name="CostBasis">The cost the margin is computed against.</param>
/// <param name="BlockOnViolation">Whether a document below the margin is blocked.</param>
/// <param name="RequiresApprovalRole">The role that may approve a below-margin document.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DeletedBy">The deleting user, always empty for a visible row.</param>
public sealed record MarginPolicyDto(
    Guid Id,
    Guid? TenantId,
    string Scope,
    Guid? ScopeId,
    [property: FixedScaleDecimal(2)] decimal MinMarginPercent,
    string CostBasis,
    bool BlockOnViolation,
    string? RequiresApprovalRole,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    Guid? DeletedBy);
