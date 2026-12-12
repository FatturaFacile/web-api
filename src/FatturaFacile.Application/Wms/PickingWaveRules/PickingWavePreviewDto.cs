// <copyright file="PickingWavePreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// The simulation of a picking wave: the orders it would take, their totals and the orders left out (Laravel
/// "WaveConsolidationService::preview").
/// </summary>
/// <param name="Strategy">The picking strategy.</param>
/// <param name="Orders">The orders the wave would take.</param>
/// <param name="Totals">The totals of the wave.</param>
/// <param name="Skipped">The orders left out and why.</param>
public sealed record PickingWavePreviewDto(
    string Strategy,
    IReadOnlyList<PickingWavePreviewOrderDto> Orders,
    PickingWavePreviewTotalsDto Totals,
    IReadOnlyList<PickingWaveSkippedDto> Skipped);
