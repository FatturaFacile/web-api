// <copyright file="RolledItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Structure;

namespace FatturaFacile.Application.ManufacturingCosting.Rollup;

/// <summary>The standard cost of one item with its direct structure.</summary>
/// <param name="Item">The item.</param>
/// <param name="BomId">The bill of materials, null for a bought item or a co-product.</param>
/// <param name="RoutingId">The routing.</param>
/// <param name="LowLevel">The height of the structure.</param>
/// <param name="BaseQuantity">The base quantity of the bill of materials.</param>
/// <param name="Costs">The costs per unit of output.</param>
/// <param name="Children">The components.</param>
/// <param name="Operations">The operations.</param>
public sealed record RolledItem(
    CostingItem Item,
    Guid? BomId,
    Guid? RoutingId,
    int LowLevel,
    decimal BaseQuantity,
    CostFigures Costs,
    IReadOnlyList<RolledChild> Children,
    IReadOnlyList<RolledOperation> Operations);
