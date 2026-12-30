// <copyright file="GovSodRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Governance;

/// <summary>
/// A segregation of duties rule (table "gov_sod_rules"): nobody may hold a duty of group A together with a duty of group B.
/// </summary>
public sealed class GovSodRule : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>The longest code.</summary>
    public const int CodeMaxLength = 30;

    /// <summary>The longest duty.</summary>
    public const int DutyMaxLength = 120;

    /// <summary>The most duties of one group.</summary>
    public const int MaxDutiesPerGroup = 20;

    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the version that stops concurrent changes from losing each other.</summary>
    public int LockVersion { get; }

    /// <summary>Gets or sets the code, unique in the company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the duties of group A.</summary>
    public IList<string> DutiesA { get; set; } = [];

    /// <summary>Gets or sets the duties of group B.</summary>
    public IList<string> DutiesB { get; set; } = [];

    /// <summary>Gets or sets the severity.</summary>
    public string Severity { get; set; } = GovSodSeverities.Warn;

    /// <summary>Gets or sets a value indicating whether the rule is checked.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
