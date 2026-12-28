// <copyright file="DssMatrixDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The profitability matrix.</summary>
public sealed record DssMatrixDto
{
    /// <summary>Gets the dimension.</summary>
    public string Dimension { get; init; } = string.Empty;

    /// <summary>Gets the reporting currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the period.</summary>
    public required DssRangeDto Period { get; init; }

    /// <summary>Gets the ranked rows.</summary>
    public IReadOnlyList<DssMatrixRowDto> Rows { get; init; } = [];

    /// <summary>Gets the whale curve.</summary>
    public IReadOnlyList<DssWhalePointDto> WhaleCurve { get; init; } = [];

    /// <summary>Gets the totals of all entities.</summary>
    public required IReadOnlyDictionary<string, decimal> Totals { get; init; }

    /// <summary>Gets the rank that reaches 80 percent of the positive profit.</summary>
    public int ParetoCutoffRank { get; init; }

    /// <summary>Gets the number of entities.</summary>
    public int EntityCount { get; init; }
}
