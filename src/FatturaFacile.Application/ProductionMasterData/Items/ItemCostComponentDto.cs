// <copyright file="ItemCostComponentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>A component in the cost of an item.</summary>
/// <param name="ComponentItemId">The component.</param>
/// <param name="Quantity">The quantity per unit.</param>
/// <param name="UnitCost">The rolled up cost of the component.</param>
/// <param name="ExtendedCost">The cost per unit of the parent.</param>
public sealed record ItemCostComponentDto(Guid ComponentItemId, decimal Quantity, decimal UnitCost, decimal ExtendedCost);
