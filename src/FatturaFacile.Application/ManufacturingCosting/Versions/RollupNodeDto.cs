// <copyright file="RollupNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>A node of the cost tree.</summary>
public sealed record RollupNodeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the root item.</summary>
    public Guid RootItemId { get; init; }

    /// <summary>Gets the parent.</summary>
    public Guid? ParentNodeId { get; init; }

    /// <summary>Gets the node type.</summary>
    public string NodeType { get; init; } = string.Empty;

    /// <summary>Gets the depth.</summary>
    public int Level { get; init; }

    /// <summary>Gets the position.</summary>
    public int Sequence { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid ItemId { get; init; }

    /// <summary>Gets the bill of materials.</summary>
    public Guid? BomId { get; init; }

    /// <summary>Gets the routing.</summary>
    public Guid? RoutingId { get; init; }

    /// <summary>Gets the subcontracted operation.</summary>
    public Guid? SubcontractingPhaseId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the label.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the quantity per parent.</summary>
    public decimal QuantityPerParent { get; init; }

    /// <summary>Gets the scrap factor.</summary>
    public decimal ScrapFactor { get; init; }

    /// <summary>Gets the material cost.</summary>
    public decimal ComponentMaterialCost { get; init; }

    /// <summary>Gets the direct labor cost.</summary>
    public decimal DirectLaborCost { get; init; }

    /// <summary>Gets the machine cost.</summary>
    public decimal MachineRunAndSetupCost { get; init; }

    /// <summary>Gets the subcontracting cost.</summary>
    public decimal SubcontractingCost { get; init; }

    /// <summary>Gets the overhead.</summary>
    public decimal ManufacturingOverheadSurcharge { get; init; }

    /// <summary>Gets the secondary output credit.</summary>
    public decimal CoProductByProductCredit { get; init; }

    /// <summary>Gets the standard unit cost.</summary>
    public decimal TotalStandardUnitCost { get; init; }

    /// <summary>Gets the extended cost.</summary>
    public decimal ExtendedCost { get; init; }
}
