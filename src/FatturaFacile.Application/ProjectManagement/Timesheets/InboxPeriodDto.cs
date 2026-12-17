// <copyright file="InboxPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>A week waiting for a line manager.</summary>
public sealed record InboxPeriodDto
{
    /// <summary>Gets the week.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the person.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the person.</summary>
    public string? EmployeeName { get; init; }

    /// <summary>Gets the ISO week.</summary>
    public string WeekIso { get; init; } = string.Empty;

    /// <summary>Gets the logged hours.</summary>
    public decimal TotalLoggedHours { get; init; }

    /// <summary>Gets the billable hours.</summary>
    public decimal BillableHours { get; init; }

    /// <summary>Gets the non billable hours.</summary>
    public decimal NonBillableHours { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the outcome of the attendance comparison.</summary>
    public string? AttendanceStatus { get; init; }

    /// <summary>Gets the clocked hours less the logged hours.</summary>
    public decimal? AttendanceDelta { get; init; }

    /// <summary>Gets the explanation of the difference.</summary>
    public string? DiscrepancyNote { get; init; }

    /// <summary>Gets the entries without project manager approval.</summary>
    public int PendingPmEntries { get; init; }
}
