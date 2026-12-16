// <copyright file="CostingBomComponent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Structure;

/// <summary>A component requirement of a bill of materials, phantoms already exploded.</summary>
/// <param name="ItemId">The component item.</param>
/// <param name="EffectiveQuantity">The quantity per base quantity, scrap and yield included.</param>
/// <param name="ScrapPercentage">The scrap percentage.</param>
public sealed record CostingBomComponent(
    Guid ItemId,
    decimal EffectiveQuantity,
    decimal ScrapPercentage);
