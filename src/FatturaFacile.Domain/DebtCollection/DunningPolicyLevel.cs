// <copyright file="DunningPolicyLevel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>One dunning level (Mahnstufe 0-3) of a policy, the Laravel table "dc_policy_levels".</summary>
public sealed class DunningPolicyLevel : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the policy.</summary>
    public Guid PolicyId { get; set; }

    /// <summary>Gets or sets the level, 0 courtesy to 3 final notice.</summary>
    public int Level { get; set; }

    /// <summary>Gets or sets the days overdue from which the level applies; negative means before the due date.</summary>
    public int MinDaysOverdue { get; set; }

    /// <summary>Gets or sets the days to wait after the previous notice.</summary>
    public int WaitDays { get; set; }

    /// <summary>Gets or sets the days the notice grants to pay.</summary>
    public int DeadlineDays { get; set; } = 10;

    /// <summary>Gets or sets the dunning fee.</summary>
    public decimal FeeAmount { get; set; }

    /// <summary>Gets or sets a value indicating whether late-payment interest is charged at this level.</summary>
    public bool ChargeInterest { get; set; }

    /// <summary>Gets or sets the channels of the level, a comma-separated list of <see cref="DunningChannels"/>.</summary>
    public string Channels { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the notice carries the warning of legal action.</summary>
    public bool LegalWarning { get; set; }

    /// <summary>Gets or sets a value indicating whether the level is used.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
