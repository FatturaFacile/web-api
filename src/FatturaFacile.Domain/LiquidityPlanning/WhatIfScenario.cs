// <copyright file="WhatIfScenario.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LiquidityPlanning;

/// <summary>A saved what-if scenario: a named set of levers applied to the baseline forecast, the Laravel table "lp_scenarios".</summary>
public sealed class WhatIfScenario : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the levers, as the JSON object the Laravel column holds.</summary>
    public string LeversJson { get; set; } = "{}";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
