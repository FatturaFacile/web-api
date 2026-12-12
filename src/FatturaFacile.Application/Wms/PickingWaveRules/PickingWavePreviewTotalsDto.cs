// <copyright file="PickingWavePreviewTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// The totals of a simulated wave.
/// </summary>
/// <param name="Orders">The orders.</param>
/// <param name="Lines">The lines the stock can supply.</param>
/// <param name="Units">The units (four decimals).</param>
/// <param name="WeightKg">The weight (three decimals).</param>
/// <param name="RequiredCartSlots">The cart compartments a cluster wave needs (zero for another strategy).</param>
/// <param name="CartSlotsAvailable">The compartments of the cart chosen, if any.</param>
/// <param name="EstimatedWalkDistanceMeters">The routed walk (zero until the pick tasks are planned).</param>
/// <param name="BaselineWalkDistanceMeters">The walk of picking order by order (zero until the pick tasks are planned).</param>
/// <param name="DistanceSavedPercent">The walk the routing saves (zero until the pick tasks are planned).</param>
/// <param name="Tasks">The pick tasks the wave would create (zero until the pick tasks are planned).</param>
public sealed record PickingWavePreviewTotalsDto(
    int Orders,
    int Lines,
    string Units,
    string WeightKg,
    int RequiredCartSlots,
    int? CartSlotsAvailable,
    decimal EstimatedWalkDistanceMeters,
    decimal BaselineWalkDistanceMeters,
    decimal DistanceSavedPercent,
    int Tasks);
