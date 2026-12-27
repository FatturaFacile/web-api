// <copyright file="CalendarDelta.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>What changed in a calendar since the last token.</summary>
public sealed record CalendarDelta
{
    /// <summary>Gets the changed events.</summary>
    public IReadOnlyList<ExternalCalendarEvent> Changed { get; init; } = [];

    /// <summary>Gets the identifiers of the deleted events.</summary>
    public IReadOnlyList<string> DeletedIds { get; init; } = [];

    /// <summary>Gets the token of the next listing.</summary>
    public string? NextToken { get; init; }

    /// <summary>Gets a value indicating whether the token expired and a full listing is needed.</summary>
    public bool ResetRequired { get; init; }
}
