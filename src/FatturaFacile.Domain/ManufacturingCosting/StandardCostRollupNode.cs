// <copyright file="StandardCostRollupNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ManufacturingCosting;

/// <summary>One node of the exploded cost tree of a root item.</summary>
public sealed class StandardCostRollupNode : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the version.</summary>
    public Guid RollupVersionId { get; set; }

    /// <summary>Gets or sets the root item of the tree.</summary>
    public Guid RootItemId { get; set; }

    /// <summary>Gets or sets the parent node.</summary>
    public Guid? ParentNodeId { get; set; }

    /// <summary>Gets or sets the node type, "item" or "operation".</summary>
    public string NodeType { get; set; } = string.Empty;

    /// <summary>Gets or sets the depth.</summary>
    public int Level { get; set; }

    /// <summary>Gets or sets the depth-first position.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets the item.</summary>
    public Guid ItemId { get; set; }

    /// <summary>Gets or sets the bill of materials.</summary>
    public Guid? BomId { get; set; }

    /// <summary>Gets or sets the routing.</summary>
    public Guid? RoutingId { get; set; }

    /// <summary>Gets or sets the subcontracted operation.</summary>
    public Guid? SubcontractingPhaseId { get; set; }

    /// <summary>Gets or sets the cost center of the work center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the label.</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantity per unit of the parent.</summary>
    public decimal QuantityPerParent { get; set; }

    /// <summary>Gets or sets the scrap factor.</summary>
    public decimal ScrapFactor { get; set; }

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

    /// <summary>Gets or sets the unit cost times the quantity per parent.</summary>
    public decimal ExtendedCost { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
