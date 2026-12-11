// <copyright file="PackingPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// The cartons, pallets, weights and volume of a set of items.
/// </summary>
/// <param name="Lines">The plan of each item.</param>
/// <param name="Cartons">The total cartons.</param>
/// <param name="Pallets">The total pallets.</param>
/// <param name="NetWeightKg">The total net weight.</param>
/// <param name="GrossWeightKg">The total gross weight.</param>
/// <param name="VolumeM3">The total volume.</param>
public sealed record PackingPlanDto(IReadOnlyList<PackingLinePlanDto> Lines, int Cartons, int Pallets, decimal NetWeightKg, decimal GrossWeightKg, decimal VolumeM3);
