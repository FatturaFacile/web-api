// <copyright file="MatrixRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>A row of the grid: one project, node, activity and billability.</summary>
public sealed record MatrixRowDto
{
    /// <summary>Gets the identity of the row.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the project name.</summary>
    public string? ProjectName { get; init; }

    /// <summary>Gets the project number.</summary>
    public string? ProjectNumber { get; init; }

    /// <summary>Gets the WBS node.</summary>
    public Guid? WbsNodeId { get; init; }

    /// <summary>Gets the WBS node title.</summary>
    public string? WbsName { get; init; }

    /// <summary>Gets the activity type.</summary>
    public string ActivityTypeCode { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the row is billable.</summary>
    public bool IsBillable { get; init; }

    /// <summary>Gets the hours of the row.</summary>
    public decimal TotalHours { get; init; }

    /// <summary>Gets the cells by date.</summary>
    public IReadOnlyDictionary<string, MatrixCellDto> Cells { get; init; } = new Dictionary<string, MatrixCellDto>(StringComparer.Ordinal);
}
