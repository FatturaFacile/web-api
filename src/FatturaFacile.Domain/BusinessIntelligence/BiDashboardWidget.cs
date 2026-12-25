// <copyright file="BiDashboardWidget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BusinessIntelligence;

/// <summary>A widget of a dashboard: what it draws and its rectangle on the 12-column grid.</summary>
public sealed class BiDashboardWidget : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (tenant) that owns the widget.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the dashboard.</summary>
    public Guid DashboardId { get; set; }

    /// <summary>Gets or sets the saved query the widget draws, when it has no specification of its own.</summary>
    public Guid? SavedQueryId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the widget type.</summary>
    public string WidgetType { get; set; } = string.Empty;

    /// <summary>Gets or sets the dataset of the widget's own specification.</summary>
    public string? Dataset { get; set; }

    /// <summary>Gets or sets the specification as a JSON object.</summary>
    public string? SpecJson { get; set; }

    /// <summary>Gets or sets the calculated measure keys as a JSON array.</summary>
    public string? CalculatedMeasuresJson { get; set; }

    /// <summary>Gets or sets the configuration (drill path, pivot) as a JSON object.</summary>
    public string? ConfigJson { get; set; }

    /// <summary>Gets or sets the first column.</summary>
    public int LayoutX { get; set; }

    /// <summary>Gets or sets the first row.</summary>
    public int LayoutY { get; set; }

    /// <summary>Gets or sets the width in columns.</summary>
    public int LayoutW { get; set; }

    /// <summary>Gets or sets the height in rows.</summary>
    public int LayoutH { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
