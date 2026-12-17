// <copyright file="ManufacturingRouting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A revision of the routing of an item: the ordered operations that produce it.</summary>
public sealed class ManufacturingRouting : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number shared by the revisions.</summary>
    public string RoutingNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the produced item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the revision label.</summary>
    public string Revision { get; set; } = "A";

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = ManufacturingVocabulary.Draft;

    /// <summary>Gets or sets a value indicating whether this is the routing used by default for the item.</summary>
    public bool IsDefault { get; set; }

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly? EffectiveFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? EffectiveTo { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the bill of materials whose components the operations consume.</summary>
    public Guid? BomId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
