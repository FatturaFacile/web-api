// <copyright file="WeekComparisonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The comparison shown with a weekly grid.</summary>
public sealed record WeekComparisonDto
{
    /// <summary>Gets a value indicating whether hours differ.</summary>
    public bool HasDiscrepancy { get; init; }

    /// <summary>Gets the totals of the week.</summary>
    public AttendanceRowDto Total { get; init; } = new();

    /// <summary>Gets the days by date.</summary>
    public IReadOnlyDictionary<string, AttendanceRowDto> Daily { get; init; } = new Dictionary<string, AttendanceRowDto>(StringComparer.Ordinal);

    /// <summary>Gets the working time warnings.</summary>
    public IReadOnlyList<string> Flags { get; init; } = [];
}
