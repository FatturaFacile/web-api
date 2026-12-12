// <copyright file="BulkLocationsResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// The outcome of a bulk generation of locations.
/// </summary>
/// <param name="Created">The number of bins created.</param>
/// <param name="Data">The first 50 bins created.</param>
public sealed record BulkLocationsResultDto(int Created, IReadOnlyList<BulkLocationDto> Data);
