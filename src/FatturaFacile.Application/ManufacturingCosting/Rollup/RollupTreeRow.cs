// <copyright file="RollupTreeRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Rollup;

/// <summary>One row of an exploded cost tree.</summary>
/// <param name="ParentIndex">The position of the parent row.</param>
/// <param name="NodeType">The node type.</param>
/// <param name="Level">The depth.</param>
/// <param name="ItemId">The item.</param>
/// <param name="BomId">The bill of materials.</param>
/// <param name="RoutingId">The routing.</param>
/// <param name="SubcontractingPhaseId">The subcontracted operation.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="Label">The label.</param>
/// <param name="QuantityPerParent">The quantity per unit of the parent.</param>
/// <param name="ScrapFactor">The scrap factor.</param>
/// <param name="Costs">The costs per unit.</param>
/// <param name="ExtendedCost">The cost times the quantity.</param>
public sealed record RollupTreeRow(
    int? ParentIndex,
    string NodeType,
    int Level,
    Guid ItemId,
    Guid? BomId,
    Guid? RoutingId,
    Guid? SubcontractingPhaseId,
    Guid? CostCenterId,
    string Label,
    decimal QuantityPerParent,
    decimal ScrapFactor,
    CostFigures Costs,
    decimal ExtendedCost);
