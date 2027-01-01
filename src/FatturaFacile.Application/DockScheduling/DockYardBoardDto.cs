// <copyright file="DockYardBoardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The yard board.</summary>
/// <param name="GracePeriodMinutes">The grace period minutes.</param>
/// <param name="Thresholds">The thresholds.</param>
/// <param name="ServerTime">The server time.</param>
/// <param name="Kpis">The kpis.</param>
/// <param name="Waiting">The waiting.</param>
/// <param name="AtDock">The at dock.</param>
/// <param name="Expected">The expected.</param>
/// <param name="Late">The late.</param>
public sealed record DockYardBoardDto(
    int GracePeriodMinutes,
    DockThresholdsDto Thresholds,
    DateTime ServerTime,
    DockYardKpisDto Kpis,
    IReadOnlyList<DockYardCardDto> Waiting,
    IReadOnlyList<DockYardCardDto> AtDock,
    IReadOnlyList<DockYardCardDto> Expected,
    IReadOnlyList<DockYardCardDto> Late);
