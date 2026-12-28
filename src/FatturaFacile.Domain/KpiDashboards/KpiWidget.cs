// <copyright file="KpiWidget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.KpiDashboards;

/// <summary>A KPI placed on a cockpit grid.</summary>
public sealed class KpiWidget : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (tenant).</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the cockpit.</summary>
    public Guid DashboardId { get; set; }

    /// <summary>Gets or sets the indicator.</summary>
    public string KpiCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the visualisation.</summary>
    public string WidgetType { get; set; } = string.Empty;

    /// <summary>Gets or sets the default comparison.</summary>
    public string DefaultTimeComparison { get; set; } = string.Empty;

    /// <summary>Gets or sets the widget thresholds as a JSON document.</summary>
    public string? ThresholdRulesJson { get; set; }

    /// <summary>Gets or sets the order on the cockpit.</summary>
    public int SortOrder { get; set; }

    /// <summary>Gets or sets the first column.</summary>
    public int GridX { get; set; }

    /// <summary>Gets or sets the first row.</summary>
    public int GridY { get; set; }

    /// <summary>Gets or sets the width in columns.</summary>
    public int GridW { get; set; }

    /// <summary>Gets or sets the height in rows.</summary>
    public int GridH { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
