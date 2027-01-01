// <copyright file="SaveCrmRoutingRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Creates or changes a routing rule.</summary>
public sealed record SaveCrmRoutingRuleCommand : ICommand<CrmRoutingRuleDto>
{
    /// <summary>Gets the rule, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the priority.</summary>
    public int? Priority { get; init; }

    /// <summary>Gets the conditions.</summary>
    public CrmRoutingConditions? Conditions { get; init; }

    /// <summary>Gets the strategy.</summary>
    public string? Strategy { get; init; }

    /// <summary>Gets the representatives.</summary>
    public IReadOnlyList<Guid>? AssigneeUserIds { get; init; }

    /// <summary>Gets a value indicating whether the rule catches every other lead.</summary>
    public bool? IsDefault { get; init; }

    /// <summary>Gets a value indicating whether the rule applies.</summary>
    public bool? IsActive { get; init; }
}
