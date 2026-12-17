// <copyright file="Area10MaintenanceAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>An upcoming preventive maintenance.</summary>
public sealed record Area10MaintenanceAlertDto
{
    /// <summary>Gets the plan.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the asset.</summary>
    public Guid? AssetId { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly NextDueDate { get; init; }
}
