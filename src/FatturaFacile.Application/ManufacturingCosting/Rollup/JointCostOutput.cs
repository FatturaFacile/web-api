// <copyright file="JointCostOutput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Rollup;

/// <summary>One output of a bill of materials taking part in the joint cost allocation.</summary>
/// <param name="ItemId">The output item.</param>
/// <param name="ProductType">The output type.</param>
/// <param name="Method">The allocation method.</param>
/// <param name="Quantity">The quantity per base quantity.</param>
/// <param name="SalesPrice">The unit sales price.</param>
/// <param name="FurtherCost">The further processing cost per unit.</param>
/// <param name="SellingCost">The selling cost per unit.</param>
/// <param name="PhysicalBasis">The physical basis per unit.</param>
/// <param name="FixedPercentage">The fixed share.</param>
public sealed record JointCostOutput(
    Guid ItemId,
    string ProductType,
    string Method,
    decimal Quantity,
    decimal SalesPrice,
    decimal FurtherCost,
    decimal SellingCost,
    decimal PhysicalBasis,
    decimal? FixedPercentage);
