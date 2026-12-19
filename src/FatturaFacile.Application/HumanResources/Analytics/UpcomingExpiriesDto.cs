// <copyright file="UpcomingExpiriesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The probation periods and the contracts that end in a window of days.</summary>
public sealed record UpcomingExpiriesDto
{
    /// <summary>Gets the first day, today.</summary>
    public DateOnly From { get; init; }

    /// <summary>Gets the last day of the window.</summary>
    public DateOnly To { get; init; }

    /// <summary>Gets the days of the window.</summary>
    public int Days { get; init; }

    /// <summary>Gets the probation periods ending in the window.</summary>
    public IReadOnlyList<ProbationExpiryDto> ProbationEnds { get; init; } = [];

    /// <summary>Gets the active contracts ending in the window.</summary>
    public IReadOnlyList<ContractExpiryDto> ContractExpiries { get; init; } = [];
}
