// <copyright file="ReportDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Analytics;

/// <summary>A saved KPI report: the indicators, the period and the comparison. Private to its owner unless shared.</summary>
public sealed class ReportDefinition : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (tenant) that owns the definition.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the user who saved the definition.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the name, unique per owner.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the indicator keys as a JSON array.</summary>
    public string KpisJson { get; set; } = "[]";

    /// <summary>Gets or sets the period preset.</summary>
    public string PeriodPreset { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day of a custom period.</summary>
    public DateOnly? FromDate { get; set; }

    /// <summary>Gets or sets the last day of a custom period.</summary>
    public DateOnly? ToDate { get; set; }

    /// <summary>Gets or sets the comparison.</summary>
    public string Compare { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether every analytics reader of the company can run it.</summary>
    public bool IsShared { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
