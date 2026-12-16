// <copyright file="CostingRouting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Structure;

/// <summary>The effective routing of an item, operations in sequence.</summary>
/// <param name="Id">The routing.</param>
/// <param name="Operations">The operations.</param>
public sealed record CostingRouting(
    Guid Id,
    IReadOnlyList<CostingOperation> Operations);
