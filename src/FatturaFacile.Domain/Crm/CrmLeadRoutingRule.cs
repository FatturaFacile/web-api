// <copyright file="CrmLeadRoutingRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>Assigns the leads that meet its conditions to a sales representative.</summary>
public sealed class CrmLeadRoutingRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the priority; the lowest number is tried first.</summary>
    public int Priority { get; set; } = 10;

    /// <summary>Gets or sets the conditions as a JSON object.</summary>
    public string? Conditions { get; set; }

    /// <summary>Gets or sets the strategy: "round_robin" or "fixed".</summary>
    public string Strategy { get; set; } = "round_robin";

    /// <summary>Gets or sets the assignees as a JSON array of user identifiers.</summary>
    public string AssigneeUserIds { get; set; } = "[]";

    /// <summary>Gets or sets a value indicating whether the rule takes the leads no other rule matches.</summary>
    public bool IsDefault { get; set; }

    /// <summary>Gets or sets a value indicating whether the rule is applied.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the position of the next assignee in a round robin.</summary>
    public int RoundRobinCursor { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
