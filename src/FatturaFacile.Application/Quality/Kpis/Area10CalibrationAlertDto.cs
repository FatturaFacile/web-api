// <copyright file="Area10CalibrationAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>An overdue calibration.</summary>
public sealed record Area10CalibrationAlertDto
{
    /// <summary>Gets the instrument.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the due date.</summary>
    public DateOnly NextDueOn { get; init; }
}
