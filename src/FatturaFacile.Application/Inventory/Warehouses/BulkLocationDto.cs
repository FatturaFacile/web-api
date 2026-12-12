// <copyright file="BulkLocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// A bin created by a bulk generation.
/// </summary>
/// <param name="Id">The bin.</param>
/// <param name="FullPathCode">The path of the bin: warehouse, zone, aisle, rack, shelf and bin codes joined with hyphens.</param>
/// <param name="Barcode">The barcode of the bin.</param>
public sealed record BulkLocationDto(Guid Id, string FullPathCode, string Barcode);
