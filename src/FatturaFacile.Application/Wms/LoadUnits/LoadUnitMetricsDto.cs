// <copyright file="LoadUnitMetricsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The weights and volume of a load unit together with the units nested in it (Laravel "LoadUnitMetrics::rollup").
/// </summary>
/// <param name="NetWeightKg">The weight of the goods.</param>
/// <param name="GrossWeightKg">The weight of the goods and the containers.</param>
/// <param name="VolumeM3">The volume: the envelope of the unit when its size is known, else the volume of the goods.</param>
/// <param name="ItemLines">The item lines of the unit and its nested units.</param>
/// <param name="Units">The units counted, the unit itself included.</param>
/// <param name="Quantity">The quantity of goods.</param>
public sealed record LoadUnitMetricsDto(decimal NetWeightKg, decimal GrossWeightKg, decimal VolumeM3, int ItemLines, int Units, decimal Quantity);
