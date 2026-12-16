// <copyright file="PublishedStandardCost.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Structure;

/// <summary>The standard cost a frozen version gives to an item.</summary>
/// <param name="ItemId">The item.</param>
/// <param name="Material">The material bucket.</param>
/// <param name="Labor">The labor bucket.</param>
/// <param name="Overhead">The overhead bucket, machine cost included.</param>
/// <param name="Subcontracting">The subcontracting bucket.</param>
/// <param name="Total">The standard unit cost.</param>
/// <param name="VersionCode">The version that produced it.</param>
public sealed record PublishedStandardCost(
    Guid ItemId,
    decimal Material,
    decimal Labor,
    decimal Overhead,
    decimal Subcontracting,
    decimal Total,
    string VersionCode);
