// <copyright file="DesignedReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Analytics;

/// <summary>A report designed on the semantic layer: the definition is stored and checked again at every run.</summary>
public sealed class DesignedReport : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (set from the tenant context).</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the owner.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the dataset.</summary>
    public string Dataset { get; set; } = string.Empty;

    /// <summary>Gets or sets the specification as JSON.</summary>
    public string SpecJson { get; set; } = "{}";

    /// <summary>Gets or sets the pivot layout as JSON.</summary>
    public string? PivotJson { get; set; }

    /// <summary>Gets or sets the calculated measures as JSON.</summary>
    public string CalculatedFieldsJson { get; set; } = "[]";

    /// <summary>Gets or sets the conditional formatting as JSON.</summary>
    public string FormattingJson { get; set; } = "[]";

    /// <summary>Gets or sets the chart as JSON.</summary>
    public string? ChartJson { get; set; }

    /// <summary>Gets or sets who sees the report.</summary>
    public string Visibility { get; set; } = string.Empty;

    /// <summary>Gets or sets the roles of a report shared with roles, as JSON.</summary>
    public string SharedRoleIdsJson { get; set; } = "[]";

    /// <summary>Gets or sets the users the report is shared with, as JSON.</summary>
    public string SharedWithJson { get; set; } = "[]";

    /// <summary>Gets or sets a value indicating whether the whole company sees it.</summary>
    public bool IsShared { get; set; }

    /// <summary>Sets the company.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
