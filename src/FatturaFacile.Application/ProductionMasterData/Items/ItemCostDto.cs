// <copyright file="ItemCostDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>The rolled up standard cost of one unit of an item.</summary>
/// <param name="MfgItemId">The item.</param>
/// <param name="Material">The material.</param>
/// <param name="Labor">The labor.</param>
/// <param name="Overhead">The overhead.</param>
/// <param name="Subcontract">The subcontracting.</param>
/// <param name="Total">The total.</param>
/// <param name="Components">The components.</param>
public sealed record ItemCostDto(
    Guid MfgItemId,
    decimal Material,
    decimal Labor,
    decimal Overhead,
    decimal Subcontract,
    decimal Total,
    IReadOnlyList<ItemCostComponentDto> Components);
