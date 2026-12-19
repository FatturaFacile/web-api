// <copyright file="HeadcountPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The headcount at the end of a month.</summary>
public sealed record HeadcountPeriodDto
{
    /// <summary>Gets the month, as yyyy-MM.</summary>
    public string Period { get; init; } = string.Empty;

    /// <summary>Gets the day the people were counted.</summary>
    public DateOnly Date { get; init; }

    /// <summary>Gets the number of people.</summary>
    public int Headcount { get; init; }
}
