// <copyright file="PolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.Policy;

/// <summary>
/// The AI governance and PII redaction settings of the company (Laravel "PolicyResource").
/// </summary>
/// <param name="Id">The policy.</param>
/// <param name="IsAiEnabled">True when the AI processing is switched on.</param>
/// <param name="DefaultRedactionMode">The redaction mode: strict, balanced or audit_only.</param>
/// <param name="VaultTtlSeconds">How long a redacted value stays in the vault.</param>
/// <param name="RequireHitlForAccounting">True when a result that changes accounting data needs a review.</param>
/// <param name="RequireHitlForTax">True when a result that changes tax data needs a review.</param>
/// <param name="RequireHitlForHr">True when a result that changes HR data needs a review.</param>
/// <param name="ZeroDataRetentionEnforced">True when providers must not retain the data.</param>
/// <param name="AllowedRegions">The regions the company allows.</param>
/// <param name="PiiEntityRules">The rule of every detector, by kind of personal data.</param>
/// <param name="UpdatedAt">When the policy last changed.</param>
public sealed record PolicyDto(
    Guid Id,
    bool IsAiEnabled,
    string DefaultRedactionMode,
    int VaultTtlSeconds,
    bool RequireHitlForAccounting,
    bool RequireHitlForTax,
    bool RequireHitlForHr,
    bool ZeroDataRetentionEnforced,
    IReadOnlyList<string> AllowedRegions,
    IReadOnlyDictionary<string, PiiEntityRuleDto> PiiEntityRules,
    DateTime? UpdatedAt)
{
    /// <summary>Presents a policy.</summary>
    /// <param name="policy">The policy.</param>
    /// <returns>The DTO.</returns>
    public static PolicyDto From(TenantAiPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return new PolicyDto(
            policy.Id,
            policy.IsAiEnabled,
            policy.DefaultRedactionMode,
            policy.VaultTtlSeconds,
            policy.RequireHitlForAccounting,
            policy.RequireHitlForTax,
            policy.RequireHitlForHr,
            policy.ZeroDataRetentionEnforced,
            policy.AllowedRegionList(),
            PolicyRules.Parse(policy.PiiEntityRulesJson),
            policy.UpdatedAt);
    }
}
