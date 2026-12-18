// <copyright file="AttApprovalOvertimeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The month of an employee with its overtime, and whether it can be closed.</summary>
public sealed record AttApprovalOvertimeDto
{
    /// <summary>Gets the person.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the employee.</summary>
    public AttEmployeeDto? Employee { get; init; }

    /// <summary>Gets the labour law.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the worked minutes.</summary>
    public int WorkedMinutes { get; init; }

    /// <summary>Gets the scheduled minutes.</summary>
    public int ScheduledMinutes { get; init; }

    /// <summary>Gets the difference between worked and scheduled minutes.</summary>
    public int DeltaFlextimeMinutes { get; init; }

    /// <summary>Gets the contractual overtime.</summary>
    public int UeberstundenMinutes { get; init; }

    /// <summary>Gets the statutory overtime.</summary>
    public int UeberzeitMinutes { get; init; }

    /// <summary>Gets the Italian overtime.</summary>
    public int ItalianOvertimeMinutes { get; init; }

    /// <summary>Gets the overtime the labour law counts.</summary>
    public int OvertimeMinutes { get; init; }

    /// <summary>Gets the overtime already approved.</summary>
    public int ApprovedOvertimeMinutes { get; init; }

    /// <summary>Gets the days that wait for a decision.</summary>
    public int AnomalyDays { get; init; }

    /// <summary>Gets the correction requests that wait for a decision.</summary>
    public int PendingCorrections { get; init; }

    /// <summary>Gets a value indicating whether the month is closed.</summary>
    public bool Closed { get; init; }

    /// <summary>Gets the closure.</summary>
    public Guid? ClosureId { get; init; }

    /// <summary>Gets a value indicating whether the month can be closed.</summary>
    public bool CanClose { get; init; }
}
