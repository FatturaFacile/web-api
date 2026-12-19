// <copyright file="RosterMatrixDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The scheduler grid of a roster: rows, open shifts, the coverage heatmap and the totals.</summary>
public sealed record RosterMatrixDto
{
    /// <summary>Gets the roster period.</summary>
    public RosterPeriodDto Period { get; init; } = new();

    /// <summary>Gets the days of the period.</summary>
    public IReadOnlyList<DateOnly> Days { get; init; } = [];

    /// <summary>Gets the grouping of the rows: employee or role.</summary>
    public string GroupBy { get; init; } = string.Empty;

    /// <summary>Gets the rows.</summary>
    public IReadOnlyList<RosterMatrixRowDto> Rows { get; init; } = [];

    /// <summary>Gets the shifts without an employee.</summary>
    public IReadOnlyList<RosterAssignmentDto> OpenShifts { get; init; } = [];

    /// <summary>Gets the coverage of every template and day.</summary>
    public IReadOnlyList<RosterCoverageCellDto> Coverage { get; init; } = [];

    /// <summary>Gets the totals.</summary>
    public RosterMatrixTotalsDto Totals { get; init; } = new();
}
