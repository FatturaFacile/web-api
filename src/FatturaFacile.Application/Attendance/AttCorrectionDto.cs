// <copyright file="AttCorrectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>A correction request.</summary>
public sealed record AttCorrectionDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the person.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the employee.</summary>
    public AttEmployeeDto? Employee { get; init; }

    /// <summary>Gets the local day.</summary>
    public string WorkDate { get; init; } = string.Empty;

    /// <summary>Gets the requested event.</summary>
    public string RequestedEventType { get; init; } = string.Empty;

    /// <summary>Gets the requested instant.</summary>
    public string? RequestedTimestamp { get; init; }

    /// <summary>Gets the requested duration.</summary>
    public int? RequestedDurationMinutes { get; init; }

    /// <summary>Gets the requested work mode.</summary>
    public string RequestedWorkMode { get; init; } = string.Empty;

    /// <summary>Gets the reason.</summary>
    public string ReasonCode { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets who asked.</summary>
    public Guid? RequestedByUserId { get; init; }

    /// <summary>Gets who decided.</summary>
    public Guid? ReviewedByUserId { get; init; }

    /// <summary>Gets the instant of the decision.</summary>
    public string? ReviewedAt { get; init; }

    /// <summary>Gets why it was rejected.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets the record that was written.</summary>
    public Guid? ResultingEventId { get; init; }

    /// <summary>Gets the instant of the request.</summary>
    public string? CreatedAt { get; init; }
}
