// <copyright file="QualityEffectivenessKpiDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>The effectiveness checks of the completed actions.</summary>
public sealed record QualityEffectivenessKpiDto
{
    /// <summary>Gets the checks waiting.</summary>
    public int Pending { get; init; }

    /// <summary>Gets the overdue checks.</summary>
    public int Overdue { get; init; }

    /// <summary>Gets the checks due in the next 30 days.</summary>
    [JsonPropertyName("upcoming_30_days")]
    public int Upcoming30Days { get; init; }

    /// <summary>Gets the actions without a check date.</summary>
    public int Unscheduled { get; init; }

    /// <summary>Gets the ineffective actions.</summary>
    public int NotEffective { get; init; }

    /// <summary>Gets the verified actions.</summary>
    public int Effective { get; init; }
}
