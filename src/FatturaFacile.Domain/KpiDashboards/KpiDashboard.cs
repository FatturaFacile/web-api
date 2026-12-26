// <copyright file="KpiDashboard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.KpiDashboards;

/// <summary>A cockpit layout: the system default of a role (no owner) or the customised copy of one member.</summary>
public sealed class KpiDashboard : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (tenant) that owns the cockpit.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the member who owns the layout; <see langword="null"/> for a system default.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the role cockpit the layout belongs to.</summary>
    public string RoleCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the translation key of the title.</summary>
    public string? TitleKey { get; set; }

    /// <summary>Gets or sets the title typed by the member.</summary>
    public string? CustomTitle { get; set; }

    /// <summary>Gets or sets the number of columns of the grid.</summary>
    public int GridColumns { get; set; }

    /// <summary>Gets or sets the height of a grid row in pixels.</summary>
    public int GridRowHeight { get; set; }

    /// <summary>Gets or sets how often the cockpit reloads.</summary>
    public int RefreshIntervalSeconds { get; set; }

    /// <summary>Gets or sets a value indicating whether this is the preconfigured cockpit of the role.</summary>
    public bool IsSystemDefault { get; set; }

    /// <summary>Gets or sets the layout version, raised on every save.</summary>
    public int Version { get; set; } = 1;

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
