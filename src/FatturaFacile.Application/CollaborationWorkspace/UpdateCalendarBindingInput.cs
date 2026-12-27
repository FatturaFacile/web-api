// <copyright file="UpdateCalendarBindingInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The body that changes a binding; absent values stay.</summary>
public sealed record UpdateCalendarBindingInput
{
    /// <summary>Gets the direction.</summary>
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
