// <copyright file="CalendarProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CollaborationWorkspace;

/// <summary>The calendars a user can bind.</summary>
public static class CalendarProviders
{
    /// <summary>Outlook through Microsoft Graph.</summary>
    public const string MicrosoftOutlook = "microsoft_graph_outlook";

    /// <summary>Google Calendar.</summary>
    public const string GoogleCalendar = "google_calendar";

    /// <summary>The longest provider value.</summary>
    public const int MaxLength = 40;
}
