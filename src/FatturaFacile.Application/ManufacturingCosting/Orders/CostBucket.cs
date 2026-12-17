// <copyright file="CostBucket.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Planned against actual cost of a bucket.</summary>
/// <param name="Key">The bucket.</param>
/// <param name="Planned">The plan.</param>
/// <param name="Actual">The actual.</param>
/// <param name="Variance">Actual minus plan.</param>
public sealed record CostBucket(
    string Key,
    decimal Planned,
    decimal Actual,
    decimal Variance);
