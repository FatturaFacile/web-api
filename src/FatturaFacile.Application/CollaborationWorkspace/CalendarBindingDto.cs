// <copyright file="CalendarBindingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>A bound calendar.</summary>
public sealed record CalendarBindingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the member.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the calendar provider.</summary>
    public string Provider { get; init; } = string.Empty;

    /// <summary>Gets the calendar.</summary>
    public string ExternalCalendarId { get; init; } = string.Empty;

    /// <summary>Gets the name of the calendar.</summary>
    public string? ExternalCalendarName { get; init; }

    /// <summary>Gets the direction.</summary>
    public string SyncDirection { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether CRM meetings are synchronised.</summary>
    public bool SyncCrmMeetings { get; init; }

    /// <summary>Gets a value indicating whether field visits are synchronised.</summary>
    public bool SyncFieldServiceVisits { get; init; }

    /// <summary>Gets a value indicating whether absences are synchronised.</summary>
    public bool SyncApprovedLeaves { get; init; }

    /// <summary>Gets a value indicating whether tax deadlines are synchronised.</summary>
    public bool SyncTaxDeadlines { get; init; }

    /// <summary>Gets the last synchronisation.</summary>
    public DateTime? LastSyncedAt { get; init; }

    /// <summary>Gets why it failed.</summary>
    public string? LastSyncError { get; init; }

    /// <summary>Gets when it was bound.</summary>
    public DateTime? CreatedAt { get; init; }
}
