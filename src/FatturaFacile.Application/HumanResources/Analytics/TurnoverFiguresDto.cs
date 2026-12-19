// <copyright file="TurnoverFiguresDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The turnover of one period.</summary>
public sealed record TurnoverFiguresDto
{
    /// <summary>Gets the label of the period.</summary>
    public string Period { get; init; } = string.Empty;

    /// <summary>Gets the first day.</summary>
    public DateOnly Start { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly End { get; init; }

    /// <summary>Gets the people employed the day before the period.</summary>
    public int OpeningHeadcount { get; init; }

    /// <summary>Gets the people employed on the last day.</summary>
    public int ClosingHeadcount { get; init; }

    /// <summary>Gets the people hired in the period.</summary>
    public int Hires { get; init; }

    /// <summary>Gets the people who left in the period.</summary>
    public int Terminations { get; init; }

    /// <summary>Gets the average of the opening and the closing headcount.</summary>
    public decimal AverageHeadcount { get; init; }

    /// <summary>Gets the terminations as a percentage of the average headcount; null when nobody was employed.</summary>
    public decimal? TurnoverRate { get; init; }
}
