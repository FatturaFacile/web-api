// <copyright file="ServiceLevelsBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.InventoryOptimization;

/// <summary>The service levels to simulate or apply.</summary>
/// <param name="WarehouseId">The warehouse, or none for the company default.</param>
/// <param name="ServiceLevels">The service level percentage per quadrant.</param>
public sealed record ServiceLevelsBody(Guid? WarehouseId, IReadOnlyDictionary<string, double>? ServiceLevels);
