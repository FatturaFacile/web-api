// <copyright file="TenantAiPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// The AI governance settings of a company (table "tenant_ai_policies"): master switch, redaction mode, vault TTL, human in the
/// loop rules, zero data retention and allowed regions.
/// </summary>
public sealed class TenantAiPolicy : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The shortest vault time to live, in seconds.</summary>
    public const int MinVaultTtlSeconds = 30;

    /// <summary>The longest vault time to live, in seconds.</summary>
    public const int MaxVaultTtlSeconds = 3600;

    /// <summary>The default vault time to live, in seconds.</summary>
    public const int DefaultVaultTtlSeconds = 300;

    /// <summary>The most custom patterns of one kind of personal data.</summary>
    public const int MaxPatternsPerType = 10;

    /// <summary>The longest custom pattern.</summary>
    public const int PatternMaxLength = 300;

    /// <summary>Gets the regions a policy can allow.</summary>
    public static IReadOnlyList<string> Regions { get; } = ["CH", "EU", "GLOBAL"];

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets a value indicating whether the AI processing is switched on.</summary>
    public bool IsAiEnabled { get; set; } = true;

    /// <summary>Gets or sets the redaction mode.</summary>
    public string DefaultRedactionMode { get; set; } = RedactionModes.Strict;

    /// <summary>Gets or sets how long a redacted value stays in the vault, in seconds.</summary>
    public int VaultTtlSeconds { get; set; } = DefaultVaultTtlSeconds;

    /// <summary>Gets or sets a value indicating whether a result that changes accounting data needs a review.</summary>
    public bool RequireHitlForAccounting { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether a result that changes tax data needs a review.</summary>
    public bool RequireHitlForTax { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether a result that changes HR data needs a review.</summary>
    public bool RequireHitlForHr { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether providers must not retain the data.</summary>
    public bool ZeroDataRetentionEnforced { get; set; }

    /// <summary>Gets or sets the regions the company allows.</summary>
    public IReadOnlyList<string>? AllowedRegions { get; set; }

    /// <summary>Gets or sets the rules of the detectors as a JSON object by kind of personal data.</summary>
    public string? PiiEntityRulesJson { get; set; }

    /// <summary>Gets the regions the company allows, "CH" and "EU" when none was chosen.</summary>
    /// <returns>The regions.</returns>
    public IReadOnlyList<string> AllowedRegionList()
    {
        IReadOnlyList<string> regions = [.. (AllowedRegions ?? []).Where(r => !string.IsNullOrWhiteSpace(r))];
        return regions.Count == 0 ? ["CH", "EU"] : regions;
    }

    /// <summary>Determines whether the result of an action category waits for a human decision.</summary>
    /// <param name="actionCategory">The action category.</param>
    /// <returns>True when the policy requires the review of the category.</returns>
    public bool RequiresHitlFor(string actionCategory) => actionCategory switch
    {
        ActionCategories.Accounting => RequireHitlForAccounting,
        ActionCategories.Tax => RequireHitlForTax,
        ActionCategories.Hr => RequireHitlForHr,
        _ => false,
    };

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
