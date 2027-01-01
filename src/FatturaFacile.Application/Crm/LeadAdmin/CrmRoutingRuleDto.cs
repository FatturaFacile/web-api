// <copyright file="CrmRoutingRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>A routing rule.</summary>
public sealed class CrmRoutingRuleDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the priority, lowest first.</summary>
    public int Priority { get; set; }

    /// <summary>Gets or sets the conditions.</summary>
    public CrmRoutingConditions Conditions { get; set; } = new();

    /// <summary>Gets or sets "round_robin" or "fixed".</summary>
    public string Strategy { get; set; } = string.Empty;

    /// <summary>Gets or sets the representatives.</summary>
    public IReadOnlyList<Guid> AssigneeUserIds { get; set; } = [];

    /// <summary>Gets or sets a value indicating whether the rule catches every other lead.</summary>
    public bool IsDefault { get; set; }

    /// <summary>Gets or sets a value indicating whether the rule applies.</summary>
    public bool IsActive { get; set; }

    /// <summary>Builds the answer of a rule.</summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The answer.</returns>
    public static CrmRoutingRuleDto From(CrmLeadRoutingRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return new CrmRoutingRuleDto
        {
            Id = rule.Id,
            Name = rule.Name,
            Priority = rule.Priority,
            Conditions = CrmRoutingJson.Read(rule.Conditions),
            Strategy = rule.Strategy,
            AssigneeUserIds = CrmRoutingJson.Users(rule.AssigneeUserIds),
            IsDefault = rule.IsDefault,
            IsActive = rule.IsActive,
        };
    }
}
