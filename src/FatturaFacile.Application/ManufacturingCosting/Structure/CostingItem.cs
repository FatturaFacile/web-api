// <copyright file="CostingItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Structure;

/// <summary>A manufacturing item as seen by the cost rollup.</summary>
/// <param name="Id">The item.</param>
/// <param name="Code">The item code.</param>
/// <param name="Name">The name.</param>
/// <param name="IsPurchased">Whether the item is bought rather than made.</param>
/// <param name="StandardCost">The standard price entered on the item.</param>
/// <param name="CurrentCost">The current price.</param>
public sealed record CostingItem(
    Guid Id,
    string Code,
    string Name,
    bool IsPurchased,
    decimal StandardCost,
    decimal CurrentCost);
