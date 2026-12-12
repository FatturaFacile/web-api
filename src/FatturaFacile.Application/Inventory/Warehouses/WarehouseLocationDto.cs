// <copyright file="WarehouseLocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// A bin that was added to a warehouse.
/// </summary>
/// <param name="Id">The bin.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Code">The code of the bin in its rack.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="PickSequence">The position in the pick route.</param>
/// <param name="BinType">The bin type.</param>
/// <param name="MaxQuantity">The maximum quantity.</param>
public sealed record WarehouseLocationDto(Guid Id, Guid WarehouseId, string Code, string Barcode, int? PickSequence, string BinType, decimal? MaxQuantity);
