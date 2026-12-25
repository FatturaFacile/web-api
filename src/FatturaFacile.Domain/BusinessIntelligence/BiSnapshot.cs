// <copyright file="BiSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BusinessIntelligence;

/// <summary>The frozen result of a saved query or of a dashboard on a given day.</summary>
public sealed class BiSnapshot : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (tenant) that owns the snapshot.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the source type.</summary>
    public string SourceType { get; set; } = string.Empty;

    /// <summary>Gets or sets the source.</summary>
    public Guid SourceId { get; set; }

    /// <summary>Gets or sets who took the snapshot.</summary>
    public Guid? TakenBy { get; set; }

    /// <summary>Gets or sets the day of the figures.</summary>
    public DateOnly TakenOn { get; set; }

    /// <summary>Gets or sets what took it: manual or scheduled.</summary>
    public string Trigger { get; set; } = string.Empty;

    /// <summary>Gets or sets the outcome: ok or failed.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets why it failed.</summary>
    public string? Error { get; set; }

    /// <summary>Gets or sets the number of rows.</summary>
    public int RowCount { get; set; }

    /// <summary>Gets or sets the figures as a JSON document.</summary>
    public string? PayloadJson { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
