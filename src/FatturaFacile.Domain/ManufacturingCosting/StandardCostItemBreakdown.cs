// <copyright file="StandardCostItemBreakdown.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ManufacturingCosting;

/// <summary>The standard cost of one item in a rollup version.</summary>
public sealed class StandardCostItemBreakdown : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the version.</summary>
    public Guid RollupVersionId { get; set; }

    /// <summary>Gets or sets the manufacturing item.</summary>
    public Guid MfgItemId { get; set; }

    /// <summary>Gets or sets the item code at calculation time.</summary>
    public string ItemCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the item name at calculation time.</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>Gets or sets the bill of materials used.</summary>
    public Guid? BomId { get; set; }

    /// <summary>Gets or sets the routing used.</summary>
    public Guid? RoutingId { get; set; }

    /// <summary>Gets or sets the low level code (height in the structure).</summary>
    public int LowLevel { get; set; }

    /// <summary>Gets or sets a value indicating whether the cost comes from a bill of materials.</summary>
    public bool IsManufactured { get; set; }

    /// <summary>Gets or sets the base quantity of the bill of materials.</summary>
    public decimal BaseQuantity { get; set; } = 1m;

    /// <summary>Gets or sets the material cost of the components per unit.</summary>
    public decimal ComponentMaterialCost { get; set; }

    /// <summary>Gets or sets the direct labor cost per unit.</summary>
    public decimal DirectLaborCost { get; set; }

    /// <summary>Gets or sets the machine setup and run cost per unit.</summary>
    public decimal MachineRunAndSetupCost { get; set; }

    /// <summary>Gets or sets the subcontracting cost per unit.</summary>
    public decimal SubcontractingCost { get; set; }

    /// <summary>Gets or sets the manufacturing overhead per unit.</summary>
    public decimal ManufacturingOverheadSurcharge { get; set; }

    /// <summary>Gets or sets the credit of by-products and co-products per unit (zero or negative).</summary>
    public decimal CoProductByProductCredit { get; set; }

    /// <summary>Gets or sets the standard cost of one unit.</summary>
    public decimal TotalStandardUnitCost { get; set; }

    /// <summary>Gets or sets the general, administrative and commercial share kept out of inventory.</summary>
    public decimal ExcludedNonProductionCost { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
