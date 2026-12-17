// <copyright file="ImplosionTopDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>A final product that contains the item.</summary>
/// <param name="ItemId">The product.</param>
/// <param name="ItemCode">The code.</param>
/// <param name="ItemName">The name.</param>
/// <param name="CumulativeCoefficient">The quantity of the item per unit, over all paths.</param>
public sealed record ImplosionTopDto(Guid ItemId, string ItemCode, string ItemName, decimal CumulativeCoefficient);
