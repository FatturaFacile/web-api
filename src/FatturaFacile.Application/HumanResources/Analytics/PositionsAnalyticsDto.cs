// <copyright file="PositionsAnalyticsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The budgeted and the filled places of the active positions.</summary>
public sealed record PositionsAnalyticsDto
{
    /// <summary>Gets the day the people were counted.</summary>
    public DateOnly AsOf { get; init; }

    /// <summary>Gets the budgeted headcount of all positions.</summary>
    public int Budget { get; init; }

    /// <summary>Gets the people employed in the positions.</summary>
    public int Filled { get; init; }

    /// <summary>Gets the budgeted places not filled.</summary>
    public int Open { get; init; }

    /// <summary>Gets the open job postings.</summary>
    public int OpenJobPostings { get; init; }

    /// <summary>Gets the positions by code.</summary>
    public IReadOnlyList<PositionHeadcountDto> Positions { get; init; } = [];
}
