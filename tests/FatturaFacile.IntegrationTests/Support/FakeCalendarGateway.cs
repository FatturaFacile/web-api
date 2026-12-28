// <copyright file="FakeCalendarGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Stands in for Outlook and Google calendars.</summary>
public sealed class FakeCalendarGateway : ICalendarGateway
{
    /// <summary>Gets or sets a value indicating whether the provider fails.</summary>
    public bool Fail { get; set; }

    /// <summary>Gets or sets the next changes reported.</summary>
    public CalendarDelta Delta { get; set; } = new() { NextToken = "next" };

    /// <summary>Gets the events written.</summary>
    public IList<CalendarEventContent> Saved { get; } = [];

    /// <summary>Gets the events deleted.</summary>
    public IList<string> Deleted { get; } = [];

    /// <inheritdoc/>
    public Task<IReadOnlyList<ExternalCalendarDto>> CalendarsAsync(string provider, string token, CancellationToken cancellationToken) =>
        Fail ? throw Down() : Task.FromResult<IReadOnlyList<ExternalCalendarDto>>([new ExternalCalendarDto("cal-1", "Work")]);

    /// <inheritdoc/>
    public Task<CalendarDelta> DeltaAsync(CalendarAccess access, string? syncToken, CalendarWindow window, CancellationToken cancellationToken) =>
        Fail ? throw Down() : Task.FromResult(Delta);

    /// <inheritdoc/>
    public Task<ExternalEventRef> SaveAsync(CalendarAccess access, string? eventId, CalendarEventContent content, CancellationToken cancellationToken)
    {
        Saved.Add(content);
        return Task.FromResult(new ExternalEventRef(eventId ?? ("event-" + Saved.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)), "etag"));
    }

    /// <inheritdoc/>
    public Task DeleteAsync(CalendarAccess access, string eventId, CancellationToken cancellationToken)
    {
        Deleted.Add(eventId);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, string>> RefreshAsync(string provider, string refreshToken, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<string, string>>(new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["access_token"] = "renewed",
            ["refresh_token"] = refreshToken,
            ["expires_at"] = DateTimeOffset.UtcNow.AddHours(1).ToString("O", System.Globalization.CultureInfo.InvariantCulture),
        });

    private static UpstreamFailureException Down() => new("collab_ws_calendar_unreachable", "Down.");
}
