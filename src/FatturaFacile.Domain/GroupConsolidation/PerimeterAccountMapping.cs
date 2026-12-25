// <copyright file="PerimeterAccountMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GroupConsolidation;

/// <summary>Maps a source account of the reporting packages of a perimeter to a group account.</summary>
public sealed class PerimeterAccountMapping : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the perimeter.</summary>
    public Guid PerimeterId { get; set; }

    /// <summary>Gets or sets the entity, null for every entity.</summary>
    public Guid? NodeId { get; set; }

    /// <summary>Gets or sets the source account.</summary>
    public string SourceAccountCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the group account.</summary>
    public string GroupAccountCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the intercompany tag.</summary>
    public string? IcTag { get; set; }

    /// <summary>Gets or sets the counterparty entity.</summary>
    public Guid? CounterpartyNodeId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
