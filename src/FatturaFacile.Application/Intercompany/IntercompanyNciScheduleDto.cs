// <copyright file="IntercompanyNciScheduleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The schedule of non-controlling interests of a run.
/// </summary>
public sealed record IntercompanyNciScheduleDto
{
    /// <summary>Gets the run.</summary>
    public Guid RunId { get; init; }

    /// <summary>Gets the group currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the entities.</summary>
    public IReadOnlyList<IntercompanyNciRowDto> Rows { get; init; } = [];

    /// <summary>Gets the total non-controlling net assets.</summary>
    public string TotalNciNetAssets { get; init; } = string.Empty;

    /// <summary>Gets the total non-controlling result.</summary>
    public string TotalNciProfit { get; init; } = string.Empty;
}
