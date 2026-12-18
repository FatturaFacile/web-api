// <copyright file="TimeEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Hours of one person on one day.</summary>
public sealed record TimeEntryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the task.</summary>
    public Guid? ProjectTaskId { get; init; }

    /// <summary>Gets the person.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the role that priced the hours.</summary>
    public string? Role { get; init; }

    /// <summary>Gets the day worked.</summary>
    public DateOnly WorkDate { get; init; }

    /// <summary>Gets the hours.</summary>
    public decimal HoursWorked { get; init; }

    /// <summary>Gets the overtime part of the hours.</summary>
    public decimal OvertimeHours { get; init; }

    /// <summary>Gets a value indicating whether the hours are billed.</summary>
    public bool IsBillable { get; init; }

    /// <summary>Gets the hourly cost.</summary>
    public decimal CostRate { get; init; }

    /// <summary>Gets the hourly charge.</summary>
    public decimal ChargeRate { get; init; }

    /// <summary>Gets the cost.</summary>
    public decimal TotalCost { get; init; }

    /// <summary>Gets the charge.</summary>
    public decimal TotalCharge { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets when the entry was submitted.</summary>
    public DateTime? SubmittedAt { get; init; }

    /// <summary>Gets who approved.</summary>
    public Guid? ApprovedBy { get; init; }

    /// <summary>Gets when it was approved.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets why it was rejected.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets the invoice that bills the hours.</summary>
    public Guid? InvoiceId { get; init; }

    /// <summary>Gets the weekly period.</summary>
    public Guid? TimesheetPeriodId { get; init; }

    /// <summary>Gets a value indicating whether the entry can no longer be changed.</summary>
    public bool IsLocked { get; init; }

    /// <summary>Gets what was done.</summary>
    public string? WorkSummary { get; init; }
}
