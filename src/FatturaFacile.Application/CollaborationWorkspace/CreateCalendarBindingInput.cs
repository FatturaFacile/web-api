// <copyright file="CreateCalendarBindingInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The body that binds a calendar.</summary>
public sealed record CreateCalendarBindingInput
{
    /// <summary>Gets the calendar provider.</summary>
    public string? Provider { get; init; }

    /// <summary>Gets the calendar.</summary>
    public string? ExternalCalendarId { get; init; }

    /// <summary>Gets the name; the provider's one by default.</summary>
    public string? ExternalCalendarName { get; init; }

    /// <summary>Gets the direction; both ways by default.</summary>
    public string? SyncDirection { get; init; }

    /// <summary>Gets a value indicating whether CRM meetings are synchronised.</summary>
    public bool? SyncCrmMeetings { get; init; }

    /// <summary>Gets a value indicating whether field visits are synchronised.</summary>
    public bool? SyncFieldServiceVisits { get; init; }

    /// <summary>Gets a value indicating whether absences are synchronised.</summary>
    public bool? SyncApprovedLeaves { get; init; }

    /// <summary>Gets a value indicating whether tax deadlines are synchronised.</summary>
    public bool? SyncTaxDeadlines { get; init; }
}
