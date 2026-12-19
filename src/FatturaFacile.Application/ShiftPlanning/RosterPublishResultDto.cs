// <copyright file="RosterPublishResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>A published roster and its counters.</summary>
public sealed record RosterPublishResultDto
{
    /// <summary>Gets the published period.</summary>
    public RosterPeriodDto Period { get; init; } = new();

    /// <summary>Gets the number of assigned shifts that were checked.</summary>
    public int Assigned { get; init; }

    /// <summary>Gets the number of open shifts.</summary>
    public int Open { get; init; }

    /// <summary>Gets the number of warnings.</summary>
    public int Warnings { get; init; }
}
