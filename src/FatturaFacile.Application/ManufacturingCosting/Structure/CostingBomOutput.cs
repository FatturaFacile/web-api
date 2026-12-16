// <copyright file="CostingBomOutput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Structure;

/// <summary>A co-product or by-product declared on the bill of materials itself.</summary>
/// <param name="ProductItemId">The output item.</param>
/// <param name="ProductType">The output type.</param>
/// <param name="OutputRatioQuantity">The quantity per base quantity.</param>
/// <param name="CostAllocationPercentage">The share of the joint cost.</param>
public sealed record CostingBomOutput(
    Guid ProductItemId,
    string ProductType,
    decimal OutputRatioQuantity,
    decimal CostAllocationPercentage);
