// <copyright file="MatrixDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The weekly grid.</summary>
public sealed record MatrixDto
{
    /// <summary>Gets the week.</summary>
    public TimesheetPeriodDto Period { get; init; } = new();

    /// <summary>Gets the seven days.</summary>
    public IReadOnlyList<MatrixDayDto> Days { get; init; } = [];

    /// <summary>Gets the rows.</summary>
    public IReadOnlyList<MatrixRowDto> Rows { get; init; } = [];

    /// <summary>Gets the totals.</summary>
    public MatrixTotalsDto Totals { get; init; } = new();

    /// <summary>Gets the comparison with the clocked attendance.</summary>
    public WeekComparisonDto Attendance { get; init; } = new();
}
