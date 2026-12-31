// <copyright file="BiSavedQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BusinessIntelligence;

/// <summary>A saved self-service query: dataset, specification, calculated measures, pivot and snapshot schedule.</summary>
public sealed class BiSavedQuery : BaseEnterpriseEntity, ITenantEntity, IBiShareable
{
    /// <summary>Gets the company (tenant) that owns the query.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the member who owns the query.</summary>
    public Guid OwnerId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the dataset key.</summary>
    public string Dataset { get; set; } = string.Empty;

    /// <summary>Gets or sets the specification as a JSON object.</summary>
    public string SpecJson { get; set; } = "{}";

    /// <summary>Gets or sets the calculated measure keys as a JSON array.</summary>
    public string? CalculatedMeasuresJson { get; set; }

    /// <summary>Gets or sets the pivot layout as a JSON object.</summary>
    public string? PivotJson { get; set; }

    /// <summary>Gets or sets who can open the query.</summary>
    public string Visibility { get; set; } = string.Empty;

    /// <summary>Gets or sets how often a snapshot is taken; none when empty.</summary>
    public string? SnapshotFrequency { get; set; }

    /// <summary>Gets or sets the day the next snapshot is due.</summary>
    public DateOnly? NextSnapshotOn { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
