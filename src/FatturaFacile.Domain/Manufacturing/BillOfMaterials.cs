// <copyright file="BillOfMaterials.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A revision of the bill of materials of an item.</summary>
public sealed class BillOfMaterials : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number shared by the revisions.</summary>
    public string BomNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the produced item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the revision label.</summary>
    public string Revision { get; set; } = "A";

    /// <summary>Gets or sets the sequence of the revision within its number.</summary>
    public int Version { get; set; } = 1;

    /// <summary>Gets or sets the type, one of <see cref="ManufacturingVocabulary.BomTypes"/>.</summary>
    public string BomType { get; set; } = "standard";

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = ManufacturingVocabulary.Draft;

    /// <summary>Gets or sets the quantity of output described.</summary>
    public decimal BaseQuantity { get; set; } = 1m;

    /// <summary>Gets or sets the unit of measure.</summary>
    public string Uom { get; set; } = "PCS";

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly? EffectiveFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? EffectiveTo { get; set; }

    /// <summary>Gets or sets a value indicating whether the revision can no longer be revised or released.</summary>
    public bool IsLocked { get; set; }

    /// <summary>Gets or sets who released the revision.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets when the revision was released.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets the revision this one was copied from.</summary>
    public Guid? SupersedesBomId { get; set; }

    /// <summary>Gets or sets the engineering change that produced the revision.</summary>
    public Guid? EngineeringChangeOrderId { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
