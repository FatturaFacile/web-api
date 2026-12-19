// <copyright file="TurnoverAnalyticsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The turnover of a range, by period and by reason for leaving.</summary>
public sealed record TurnoverAnalyticsDto
{
    /// <summary>Gets the first day.</summary>
    public DateOnly From { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly To { get; init; }

    /// <summary>Gets the size of the periods.</summary>
    public string Granularity { get; init; } = string.Empty;

    /// <summary>Gets the figures of each period.</summary>
    public IReadOnlyList<TurnoverFiguresDto> Periods { get; init; } = [];

    /// <summary>Gets the figures of the whole range.</summary>
    public TurnoverFiguresDto Totals { get; init; } = null!;

    /// <summary>Gets the exit interviews by reason, the most frequent first.</summary>
    public IReadOnlyList<TurnoverReasonDto> ByReason { get; init; } = [];

    /// <summary>Gets the people who left without an exit interview.</summary>
    public int LeaversWithoutExitInterview { get; init; }
}
