// <copyright file="CostingBom.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Structure;

/// <summary>The effective bill of materials of an item.</summary>
/// <param name="Id">The bill of materials.</param>
/// <param name="BaseQuantity">The quantity of output it describes.</param>
/// <param name="Components">The components.</param>
/// <param name="Outputs">The secondary outputs.</param>
public sealed record CostingBom(
    Guid Id,
    decimal BaseQuantity,
    IReadOnlyList<CostingBomComponent> Components,
    IReadOnlyList<CostingBomOutput> Outputs);
