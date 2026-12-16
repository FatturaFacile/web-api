// <copyright file="RolledChild.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Rollup;

/// <summary>A component of a rolled item.</summary>
/// <param name="ItemId">The component.</param>
/// <param name="QuantityPerParent">The quantity per unit of the parent.</param>
/// <param name="ScrapFactor">The scrap factor.</param>
public sealed record RolledChild(
    Guid ItemId,
    decimal QuantityPerParent,
    decimal ScrapFactor);
