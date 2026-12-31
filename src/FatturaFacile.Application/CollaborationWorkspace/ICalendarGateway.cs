// <copyright file="ICalendarGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The calendars of Outlook 365 and Google. A provider that cannot be reached or refuses raises an upstream failure (502).</summary>
public interface ICalendarGateway
{
    /// <summary>Lists the calendars the account can write.</summary>
    /// <param name="provider">The calendar provider.</param>
    /// <param name="token">The access token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The calendars.</returns>
    public Task<IReadOnlyList<ExternalCalendarDto>> CalendarsAsync(string provider, string token, CancellationToken cancellationToken);

    /// <summary>Lists what changed.</summary>
    /// <param name="access">The calendar.</param>
    /// <param name="syncToken">The token of the last listing; null lists the window.</param>
    /// <param name="window">The window of a full listing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changes.</returns>
    public Task<CalendarDelta> DeltaAsync(CalendarAccess access, string? syncToken, CalendarWindow window, CancellationToken cancellationToken);

    /// <summary>Creates an event, or changes it when an identifier is given.</summary>
    /// <param name="access">The calendar.</param>
    /// <param name="eventId">The event to change; null creates one.</param>
    /// <param name="content">What it says.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The written event.</returns>
    public Task<ExternalEventRef> SaveAsync(CalendarAccess access, string? eventId, CalendarEventContent content, CancellationToken cancellationToken);

    /// <summary>Deletes an event; one that is already gone counts as deleted.</summary>
    /// <param name="access">The calendar.</param>
    /// <param name="eventId">The event.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task DeleteAsync(CalendarAccess access, string eventId, CancellationToken cancellationToken);

    /// <summary>Renews an access token.</summary>
    /// <param name="provider">The calendar provider.</param>
    /// <param name="refreshToken">The refresh token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new tokens with the keys access_token, refresh_token and expires_at.</returns>
    public Task<IReadOnlyDictionary<string, string>> RefreshAsync(string provider, string refreshToken, CancellationToken cancellationToken);
}
