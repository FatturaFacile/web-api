// <copyright file="MarginPolicyPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Pricing;

namespace FatturaFacile.Application.Pricing.MarginPolicies;

/// <summary>
/// Builds the view of a margin policy.
/// </summary>
public static class MarginPolicyPresenter
{
    /// <summary>Builds the view.</summary>
    /// <param name="policy">The policy.</param>
    /// <returns>The view.</returns>
    public static MarginPolicyDto Present(MarginPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return new MarginPolicyDto(
            policy.Id,
            policy.TenantId,
            policy.Scope,
            policy.ScopeId,
            policy.MinMarginPercent,
            policy.CostBasis,
            policy.BlockOnViolation,
            policy.RequiresApprovalRole,
            policy.CreatedAt,
            policy.UpdatedAt,
            policy.CreatedBy,
            policy.UpdatedBy,
            policy.DeletedBy);
    }
}
