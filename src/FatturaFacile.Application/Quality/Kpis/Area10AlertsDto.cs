// <copyright file="Area10AlertsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>The lists to act on.</summary>
public sealed record Area10AlertsDto
{
    /// <summary>Gets the overdue actions.</summary>
    public IReadOnlyList<Area10CapaAlertDto> OverdueCapa { get; init; } = [];

    /// <summary>Gets the overdue calibrations.</summary>
    public IReadOnlyList<Area10CalibrationAlertDto> OverdueCalibrations { get; init; } = [];

    /// <summary>Gets the preventive maintenance due within 30 days.</summary>
    public IReadOnlyList<Area10MaintenanceAlertDto> UpcomingPreventive { get; init; } = [];
}
