// <copyright file="AttAuditLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>An entry of the history of the working time.</summary>
public sealed record AttAuditLogDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the record.</summary>
    public Guid? TimeEntryId { get; init; }

    /// <summary>Gets the person.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets what happened.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>Gets the values before, as JSON.</summary>
    public string? OldValues { get; init; }

    /// <summary>Gets the values after, as JSON.</summary>
    public string? NewValues { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets who acted.</summary>
    public Guid? PerformedByUserId { get; init; }

    /// <summary>Gets the instant.</summary>
    public string PerformedAt { get; init; } = string.Empty;

    /// <summary>Gets the address of the caller.</summary>
    public string? IpAddress { get; init; }

    /// <summary>Gets the browser of the caller.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Gets the name of who acted.</summary>
    public string? PerformedByName { get; init; }

    /// <summary>Gets the kind of record the entry is about.</summary>
    public string EntityType { get; init; } = string.Empty;

    /// <summary>Gets the person the entry is about.</summary>
    public AttEmployeeDto? Employee { get; init; }
}
