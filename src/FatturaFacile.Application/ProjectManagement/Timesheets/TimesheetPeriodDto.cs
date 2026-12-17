// <copyright file="TimesheetPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The week of one person.</summary>
public sealed record TimesheetPeriodDto
{
    /// <summary>Gets the period, empty before the first save.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the person.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the ISO week.</summary>
    public string WeekIso { get; init; } = string.Empty;

    /// <summary>Gets the Monday.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Gets the Sunday.</summary>
    public DateOnly EndDate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the logged hours.</summary>
    public decimal TotalLoggedHours { get; init; }

    /// <summary>Gets the billable hours.</summary>
    public decimal BillableHours { get; init; }

    /// <summary>Gets the non billable hours.</summary>
    public decimal NonBillableHours { get; init; }

    /// <summary>Gets why the week was sent back.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets the line manager.</summary>
    public Guid? LineManagerId { get; init; }

    /// <summary>Gets who approved as line manager.</summary>
    public Guid? LineManagerApprovedBy { get; init; }

    /// <summary>Gets when the line manager approved.</summary>
    public DateTime? LineManagerApprovedAt { get; init; }

    /// <summary>Gets the clocked hours at submission.</summary>
    public decimal? AttendanceHours { get; init; }

    /// <summary>Gets the clocked hours less the logged hours.</summary>
    public decimal? AttendanceDeltaHours { get; init; }

    /// <summary>Gets the outcome of the comparison.</summary>
    public string? AttendanceStatus { get; init; }

    /// <summary>Gets the explanation of the difference.</summary>
    public string? DiscrepancyNote { get; init; }

    /// <summary>Gets when the week was submitted.</summary>
    public DateTime? SubmittedAt { get; init; }

    /// <summary>Gets a value indicating whether the week can still be changed.</summary>
    public bool IsEditable { get; init; }
}
