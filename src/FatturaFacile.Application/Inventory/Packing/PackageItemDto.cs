// <copyright file="PackageItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// What a package holds.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="LotId">The lot, if any.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="NetWeightKg">The weight of the quantity in kilograms.</param>
public sealed record PackageItemDto(Guid StockItemId, Guid? LotId, decimal Quantity, decimal NetWeightKg);
