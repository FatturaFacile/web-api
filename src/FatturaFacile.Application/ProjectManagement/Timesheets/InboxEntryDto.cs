// <copyright file="InboxEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>An entry waiting for a project manager.</summary>
public sealed record InboxEntryDto
{
    /// <summary>Gets the entry.</summary>
    public Guid EntryId { get; init; }

    /// <summary>Gets the week.</summary>
    public Guid PeriodId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the project name.</summary>
    public string? ProjectName { get; init; }

    /// <summary>Gets the WBS node title.</summary>
    public string? WbsName { get; init; }

    /// <summary>Gets the person.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the person.</summary>
    public string? EmployeeName { get; init; }

    /// <summary>Gets the date.</summary>
    public DateOnly WorkDate { get; init; }

    /// <summary>Gets the hours.</summary>
    public decimal Hours { get; init; }

    /// <summary>Gets a value indicating whether the hours are billable.</summary>
    public bool IsBillable { get; init; }

    /// <summary>Gets what was done.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the billable charge.</summary>
    public decimal Revenue { get; init; }

    /// <summary>Gets the cost.</summary>
    public decimal Cost { get; init; }

    /// <summary>Gets the revenue less the cost.</summary>
    public decimal Margin { get; init; }
}
