// <copyright file="ExecutionResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The outcome of a run.</summary>
public sealed record ExecutionResultDto
{
    /// <summary>Gets the perimeter.</summary>
    public PerimeterDto? Perimeter { get; init; }

    /// <summary>Gets the number of journals booked.</summary>
    public int JournalsCount { get; init; }

    /// <summary>Gets the totals.</summary>
    public ExecutionTotalsDto? Totals { get; init; }

    /// <summary>Gets the warnings.</summary>
    public IReadOnlyList<ExecutionWarningDto> Warnings { get; init; } = [];
}
