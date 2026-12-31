// <copyright file="ExternalCalendarEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>An event a delta listing reports as changed.</summary>
/// <param name="Id">The identifier at the provider.</param>
/// <param name="Etag">The version tag.</param>
/// <param name="Content">What it says now.</param>
public sealed record ExternalCalendarEvent(string Id, string? Etag, CalendarEventContent Content);
