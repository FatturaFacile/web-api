// <copyright file="BiDashboard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BusinessIntelligence;

/// <summary>A dashboard: a grid of widgets and the filters that apply to all of them.</summary>
public sealed class BiDashboard : BaseEnterpriseEntity, ITenantEntity, IBiShareable
{
    /// <summary>Gets the company (tenant) that owns the dashboard.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the member who owns the dashboard.</summary>
    public Guid OwnerId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets who can open the dashboard.</summary>
    public string Visibility { get; set; } = string.Empty;

    /// <summary>Gets or sets the period and dimension filters as a JSON object.</summary>
    public string? FiltersJson { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
