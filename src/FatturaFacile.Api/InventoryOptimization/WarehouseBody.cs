// <copyright file="WarehouseBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.InventoryOptimization;

/// <summary>A request that can be limited to one warehouse.</summary>
/// <param name="WarehouseId">The warehouse, or none for all.</param>
public sealed record WarehouseBody(Guid? WarehouseId);
