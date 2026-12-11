// <copyright file="PutawaySuggestionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Bins;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// A bin where incoming stock should be stored (the legacy "PutawayService::offer" entry).
/// </summary>
/// <param name="BinId">The bin.</param>
/// <param name="Barcode">The barcode of the bin.</param>
/// <param name="Code">The code of the bin.</param>
/// <param name="FullPathCode">The codes of the zone, aisle, rack and bin, joined by "-".</param>
/// <param name="ZoneCode">The code of the zone.</param>
/// <param name="BinType">The type of the bin.</param>
/// <param name="RuleId">The rule that offered the bin, or <see langword="null"/> for a fallback.</param>
/// <param name="Strategy">The strategy that ranked the bin.</param>
/// <param name="Source">"rule" or "fallback".</param>
/// <param name="Occupancy">What the bin holds now.</param>
/// <param name="WeightUtilizationPct">The share of the weight limit used once the stock is in, if the bin has one.</param>
/// <param name="VolumeUtilizationPct">The share of the volume limit used once the stock is in, if the bin has one.</param>
/// <param name="DistanceToDock">The distance to the nearest dock in meters, if known.</param>
/// <param name="Reasons">Why the bin is offered.</param>
public sealed record PutawaySuggestionDto(
    Guid BinId,
    string Barcode,
    string Code,
    string FullPathCode,
    string ZoneCode,
    string BinType,
    Guid? RuleId,
    string Strategy,
    string Source,
    BinOccupancyDto Occupancy,
    double? WeightUtilizationPct,
    double? VolumeUtilizationPct,
    double? DistanceToDock,
    IReadOnlyList<string> Reasons);
