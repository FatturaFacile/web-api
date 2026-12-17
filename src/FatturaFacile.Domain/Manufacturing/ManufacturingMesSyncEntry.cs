// <copyright file="ManufacturingMesSyncEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>The last published state of one entity of the MES reference feed; its sequence is the pull cursor.</summary>
public sealed class ManufacturingMesSyncEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the feed resource.</summary>
    public string Resource { get; set; } = string.Empty;

    /// <summary>Gets or sets the published entity.</summary>
    public Guid EntityId { get; set; }

    /// <summary>Gets or sets the sequence of the last change, unique in the company.</summary>
    public long Seq { get; set; }

    /// <summary>Gets or sets a value indicating whether the entity was withdrawn (tombstone).</summary>
    public bool Removed { get; set; }

    /// <summary>Gets or sets the JSON payload.</summary>
    public string Payload { get; set; } = "{}";

    /// <summary>Gets or sets when the change was detected.</summary>
    public DateTime ChangedAt { get; set; }

    /// <summary>Gets or sets the start of a dated entity; past ones are never withdrawn.</summary>
    public DateTime? EffectiveFrom { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
