// <copyright file="PackingLinePlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// The cartons, pallets and weights of one item.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Quantity">The quantity to pack.</param>
/// <param name="UnitsPerCarton">The units that fit in a carton; empty for an item that stays loose.</param>
/// <param name="Cartons">The cartons (a partly filled carton counts as one).</param>
/// <param name="Pallets">The pallets (a partly filled pallet counts as one).</param>
/// <param name="NetWeightKg">The weight of the goods.</param>
/// <param name="TareWeightKg">The weight of the cartons and pallets.</param>
/// <param name="GrossWeightKg">The net plus the tare weight.</param>
/// <param name="VolumeM3">The volume of the goods.</param>
public sealed record PackingLinePlanDto(
    Guid StockItemId,
    decimal Quantity,
    int? UnitsPerCarton,
    int Cartons,
    int Pallets,
    decimal NetWeightKg,
    decimal TareWeightKg,
    decimal GrossWeightKg,
    decimal VolumeM3);
