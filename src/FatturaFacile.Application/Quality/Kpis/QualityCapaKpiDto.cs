// <copyright file="QualityCapaKpiDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>The corrective and preventive actions.</summary>
public sealed record QualityCapaKpiDto
{
    /// <summary>Gets the actions not cancelled.</summary>
    public int Total { get; init; }

    /// <summary>Gets the open actions.</summary>
    public int Open { get; init; }

    /// <summary>Gets the open actions past the due date.</summary>
    public int Overdue { get; init; }

    /// <summary>Gets the completed actions.</summary>
    public int Completed { get; init; }

    /// <summary>Gets the actions completed by the due date.</summary>
    public int CompletedOnTime { get; init; }

    /// <summary>Gets the actions completed late.</summary>
    public int CompletedLate { get; init; }

    /// <summary>Gets the percentage of the completed and overdue actions completed on time.</summary>
    public decimal? OnTimeRate { get; init; }

    /// <summary>Gets the ineffective actions.</summary>
    public int Ineffective { get; init; }
}
