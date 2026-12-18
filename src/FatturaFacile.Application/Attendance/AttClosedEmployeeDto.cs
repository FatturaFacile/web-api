// <copyright file="AttClosedEmployeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>An employee whose month was closed.</summary>
public sealed record AttClosedEmployeeDto
{
    /// <summary>Gets the person.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the closure.</summary>
    public Guid ClosureId { get; init; }

    /// <summary>Gets the approved overtime.</summary>
    public int ApprovedOvertimeMinutes { get; init; }

    /// <summary>Gets how the overtime is compensated.</summary>
    public string CompensationMode { get; init; } = string.Empty;

    /// <summary>Gets the minutes paid out.</summary>
    public int PayoutMinutes { get; init; }

    /// <summary>Gets the days closed.</summary>
    public int Days { get; init; }
}
