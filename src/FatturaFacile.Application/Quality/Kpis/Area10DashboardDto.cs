// <copyright file="Area10DashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>The quality and maintenance dashboard.</summary>
public sealed record Area10DashboardDto
{
    /// <summary>Gets the reference date.</summary>
    public DateOnly AsOf { get; init; }

    /// <summary>Gets the quality indicators.</summary>
    public Area10QmsDto Qms { get; init; } = new();

    /// <summary>Gets the maintenance indicators.</summary>
    public Area10EamDto Eam { get; init; } = new();

    /// <summary>Gets the alert lists.</summary>
    public Area10AlertsDto Alerts { get; init; } = new();
}
