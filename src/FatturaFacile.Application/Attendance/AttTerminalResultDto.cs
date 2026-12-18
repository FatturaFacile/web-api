// <copyright file="AttTerminalResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The outcome of one swipe.</summary>
public sealed record AttTerminalResultDto
{
    /// <summary>Gets the identifier the device gave the swipe.</summary>
    public string? ExternalId { get; init; }

    /// <summary>Gets the status: accepted, duplicate or rejected.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the code of the rejection.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the clock event that was written, or the one a duplicate repeats.</summary>
    public Guid? EventId { get; init; }

    /// <summary>Gets the person the badge belongs to.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the punch.</summary>
    public string? EventType { get; init; }
}
