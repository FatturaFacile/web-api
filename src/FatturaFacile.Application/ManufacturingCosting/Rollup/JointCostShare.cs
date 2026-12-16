// <copyright file="JointCostShare.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Rollup;

/// <summary>What one output carries of the joint cost.</summary>
/// <param name="ProductType">The output type.</param>
/// <param name="SharePercentage">The percentage of the net joint cost.</param>
/// <param name="AllocatedCost">The allocated cost.</param>
/// <param name="UnitCost">The allocated cost per unit.</param>
/// <param name="Credit">The recovered value of a by-product.</param>
public sealed record JointCostShare(
    string ProductType,
    decimal SharePercentage,
    decimal AllocatedCost,
    decimal UnitCost,
    decimal Credit);
