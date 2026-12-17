// <copyright file="QualityOpenNonconformitiesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>The open non-conformities.</summary>
public sealed record QualityOpenNonconformitiesDto
{
    /// <summary>Gets the number.</summary>
    public int Total { get; init; }

    /// <summary>Gets the number per age bucket in days.</summary>
    public IReadOnlyDictionary<string, int> ByAge { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the number per source.</summary>
    public IReadOnlyDictionary<string, int> BySource { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the number per severity.</summary>
    public IReadOnlyDictionary<string, int> BySeverity { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the number per status.</summary>
    public IReadOnlyDictionary<string, int> ByStatus { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the number past the due date.</summary>
    public int Overdue { get; init; }

    /// <summary>Gets the age of the oldest in days.</summary>
    public int? OldestDays { get; init; }
}
