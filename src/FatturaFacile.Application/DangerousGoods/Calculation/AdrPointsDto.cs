// <copyright file="AdrPointsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.DangerousGoods.Calculation;

/// <summary>The outcome of the 1,000 point rule (ADR 1.1.3.6).</summary>
public sealed record AdrPointsDto
{
    /// <summary>Gets the total points.</summary>
    public decimal TotalPoints { get; init; }

    /// <summary>Gets the exemption threshold.</summary>
    public decimal Threshold { get; init; }

    /// <summary>Gets a value indicating whether the full ADR applies.</summary>
    public bool RequiresFullAdr { get; init; }

    /// <summary>Gets a value indicating whether the 1,000 point exemption applies.</summary>
    [JsonPropertyName("is_1000_points_exempt")]
    public bool Is1000PointsExempt => !RequiresFullAdr;

    /// <summary>Gets a value indicating whether category 0 goods are present.</summary>
    public bool HasCategoryZero { get; init; }

    /// <summary>Gets the totals by category.</summary>
    public IReadOnlyList<AdrCategoryRowDto> CategoryBreakdown { get; init; } = [];

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<AdrPointsLineDto> Lines { get; init; } = [];

    /// <summary>Gets the most restrictive tunnel code.</summary>
    public string? RestrictiveTunnelCode { get; init; }

    /// <summary>Gets the gross mass of the limited quantities in kg.</summary>
    public decimal LimitedQuantityGrossKg { get; init; }

    /// <summary>Gets a value indicating whether the limited quantity mass limit is exceeded (ADR 3.4.13).</summary>
    public bool LimitedQuantityLimitExceeded { get; init; }

    /// <summary>Gets the warnings of the calculation.</summary>
    public IReadOnlyList<AdrWarningDto> Warnings { get; init; } = [];

    /// <summary>Gets the requirement codes.</summary>
    public IReadOnlyList<string> Requirements { get; init; } = [];
}
