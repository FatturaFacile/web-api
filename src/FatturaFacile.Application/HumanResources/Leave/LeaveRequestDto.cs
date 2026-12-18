// <copyright file="LeaveRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>A leave request as returned to HR; the certificate reference is never returned.</summary>
public sealed record LeaveRequestDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the request number.</summary>
    public string RequestNumber { get; init; } = string.Empty;

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the leave type.</summary>
    public Guid LeaveTypeId { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly EndDate { get; init; }

    /// <summary>Gets the hours.</summary>
    public decimal TotalHours { get; init; }

    /// <summary>Gets the days.</summary>
    public decimal TotalDays { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether a workflow decides the request.</summary>
    public bool IsLocked { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string? EmployeeName { get; init; }

    /// <summary>Gets the name of the leave type.</summary>
    public string? LeaveTypeName { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the moment of the approval.</summary>
    public DateTime? ApprovedAt { get; init; }
}
