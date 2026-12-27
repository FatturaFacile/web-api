// <copyright file="CalendarGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.CollaborationWorkspace;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.CollaborationWorkspace;

/// <summary>Microsoft Graph and Google Calendar over HTTP.</summary>
/// <param name="http">The provider calls.</param>
/// <param name="options">The settings.</param>
/// <param name="clock">The clock.</param>
public sealed class CalendarGateway(WorkspaceProviderHttp http, IOptions<CollaborationWorkspaceOptions> options, TimeProvider clock) : ICalendarGateway
{
    private const string DateTimeFormat = "yyyy-MM-dd'T'HH:mm:ss";

    private const int MaxPages = 20;

    /// <inheritdoc/>
    public Task<IReadOnlyList<ExternalCalendarDto>> CalendarsAsync(string provider, string token, CancellationToken cancellationToken) =>
        IsMicrosoft(provider) ? MicrosoftCalendarsAsync(token, cancellationToken) : GoogleCalendarsAsync(token, cancellationToken);

    /// <inheritdoc/>
    public Task<CalendarDelta> DeltaAsync(CalendarAccess access, string? syncToken, CalendarWindow window, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(access);
        ArgumentNullException.ThrowIfNull(window);
        return DeltaCoreAsync(access, syncToken, window, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ExternalEventRef> SaveAsync(CalendarAccess access, string? eventId, CalendarEventContent content, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(access);
        ArgumentNullException.ThrowIfNull(content);
        return SaveCoreAsync(access, eventId, content, cancellationToken);
    }

    /// <inheritdoc/>
    public Task DeleteAsync(CalendarAccess access, string eventId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(access);
        ArgumentNullException.ThrowIfNull(eventId);
        return DeleteCoreAsync(access, eventId, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyDictionary<string, string>> RefreshAsync(string provider, string refreshToken, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        var microsoft = IsMicrosoft(provider);
        var form = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["grant_type"] = "refresh_token",
            ["refresh_token"] = refreshToken,
            ["client_id"] = microsoft ? settings.Teams.ClientId : settings.Google.ClientId,
            ["client_secret"] = microsoft ? settings.Teams.ClientSecret : settings.Google.ClientSecret,
        };
        var address = microsoft ? WorkspaceProviderHttp.Join(settings.Teams.LoginBaseUrl, "organizations/oauth2/v2.0/token") : settings.Google.TokenUrl;
        var (status, body) = await http.SubmitAsync(address, form, cancellationToken).ConfigureAwait(false);
        if (status != 200 || WorkspaceProviderHttp.Text(body, "access_token") is not { Length: > 0 } access)
        {
            throw Unreachable("The calendar access could not be renewed: the account must be linked again.");
        }

        var seconds = body.TryGetProperty("expires_in", out var value) && value.ValueKind == JsonValueKind.Number ? value.GetInt32() : 3600;
        return new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["access_token"] = access,
            ["refresh_token"] = WorkspaceProviderHttp.Text(body, "refresh_token") is { Length: > 0 } rotated ? rotated : refreshToken,
            ["expires_at"] = clock.GetUtcNow().AddSeconds(seconds).ToString("O", CultureInfo.InvariantCulture),
        };
    }

    private static bool IsMicrosoft(string provider) => string.Equals(provider, CalendarProviders.MicrosoftOutlook, StringComparison.Ordinal);

    private static UpstreamFailureException Unreachable(string message) => new("collab_ws_calendar_unreachable", message);

    private static bool IsSuccess(int status) => status is >= 200 and < 300;

    private static string Utc(DateTime value) => value.ToString(DateTimeFormat, CultureInfo.InvariantCulture);

    private static IEnumerable<JsonElement> Items(JsonElement body, string name) =>
        body.ValueKind == JsonValueKind.Object && body.TryGetProperty(name, out var list) && list.ValueKind == JsonValueKind.Array
            ? [.. list.EnumerateArray()]
            : [];

    private static JsonElement Child(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var child) ? child : default;

    private static DateTime Moment(JsonElement when)
    {
        var text = WorkspaceProviderHttp.Text(when, "dateTime") ?? WorkspaceProviderHttp.Text(when, "date");
        return DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var moment) ? moment : default;
    }

    private static JsonObject Body(bool microsoft, CalendarEventContent content) => microsoft ? MicrosoftBody(content) : GoogleBody(content);

    private static JsonObject MicrosoftBody(CalendarEventContent content) => new()
    {
        ["subject"] = content.Summary,
        ["body"] = new JsonObject { ["contentType"] = "text", ["content"] = content.Description },
        ["start"] = new JsonObject { ["dateTime"] = Utc(content.Start), ["timeZone"] = "UTC" },
        ["end"] = new JsonObject { ["dateTime"] = Utc(content.End), ["timeZone"] = "UTC" },
        ["isAllDay"] = content.AllDay,
        ["showAs"] = content.ShowAs,
    };

    private static JsonObject GoogleBody(CalendarEventContent content) => new()
    {
        ["summary"] = content.Summary,
        ["description"] = content.Description,
        ["start"] = GoogleMoment(content.Start, content.AllDay),
        ["end"] = GoogleMoment(content.End, content.AllDay),
        ["transparency"] = string.Equals(content.ShowAs, "free", StringComparison.Ordinal) ? "transparent" : "opaque",
    };

    private static JsonObject GoogleMoment(DateTime value, bool allDay) => allDay
        ? new JsonObject { ["date"] = value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) }
        : new JsonObject { ["dateTime"] = Utc(value) + "Z" };

    private static void Collect(JsonElement item, bool microsoft, List<ExternalCalendarEvent> changed, List<string> deleted)
    {
        if (WorkspaceProviderHttp.Text(item, "id") is not { } id)
        {
            return;
        }

        var removed = microsoft
            ? Child(item, "@removed").ValueKind == JsonValueKind.Object
            : string.Equals(WorkspaceProviderHttp.Text(item, "status"), "cancelled", StringComparison.Ordinal);
        if (removed)
        {
            deleted.Add(id);
            return;
        }

        var start = Child(item, "start");
        var content = new CalendarEventContent(
            WorkspaceProviderHttp.Text(item, microsoft ? "subject" : "summary") ?? string.Empty,
            (microsoft ? WorkspaceProviderHttp.Text(Child(item, "body"), "content") : WorkspaceProviderHttp.Text(item, "description")) ?? string.Empty,
            Moment(start),
            Moment(Child(item, "end")),
            microsoft ? Child(item, "isAllDay").ValueKind == JsonValueKind.True : WorkspaceProviderHttp.Text(start, "date") is not null);
        changed.Add(new ExternalCalendarEvent(id, WorkspaceProviderHttp.Text(item, microsoft ? "@odata.etag" : "etag"), content));
    }

    private Uri Google(string path) => WorkspaceProviderHttp.Join(options.Value.Google.CalendarBaseUrl, path);

    private Uri Graph(string path) => WorkspaceProviderHttp.Join(options.Value.Teams.GraphBaseUrl, path);

    private async Task<JsonElement> GetAsync(Uri address, string token, CancellationToken cancellationToken)
    {
        var (status, body) = await http.ReadAsync(address, token, cancellationToken).ConfigureAwait(false);
        return IsSuccess(status) ? body : throw Unreachable("The calendar provider refused the request.");
    }

    private async Task<IReadOnlyList<ExternalCalendarDto>> MicrosoftCalendarsAsync(string token, CancellationToken cancellationToken)
    {
        var body = await GetAsync(Graph("me/calendars?$top=100&$select=id,name,canEdit"), token, cancellationToken).ConfigureAwait(false);
        return
        [
            .. Items(body, "value")
                .Where(c => Child(c, "canEdit").ValueKind != JsonValueKind.False)
                .Select(c => new ExternalCalendarDto(WorkspaceProviderHttp.Text(c, "id") ?? string.Empty, WorkspaceProviderHttp.Text(c, "name") ?? string.Empty))
                .Where(c => c.Id.Length > 0),
        ];
    }

    private async Task<IReadOnlyList<ExternalCalendarDto>> GoogleCalendarsAsync(string token, CancellationToken cancellationToken)
    {
        var body = await GetAsync(Google("users/me/calendarList?minAccessRole=writer&maxResults=250"), token, cancellationToken).ConfigureAwait(false);
        return
        [
            .. Items(body, "items")
                .Select(c => new ExternalCalendarDto(WorkspaceProviderHttp.Text(c, "id") ?? string.Empty, WorkspaceProviderHttp.Text(c, "summary") ?? string.Empty))
                .Where(c => c.Id.Length > 0),
        ];
    }

    private async Task<CalendarDelta> DeltaCoreAsync(CalendarAccess access, string? syncToken, CalendarWindow window, CancellationToken cancellationToken)
    {
        var microsoft = IsMicrosoft(access.Provider);
        var from = Utc(window.From) + "Z";
        var to = Utc(window.To) + "Z";
        var events = "calendars/" + Uri.EscapeDataString(access.CalendarId) + "/events?singleEvents=true&showDeleted=true&maxResults=250";
        var address = FirstAddress(access, syncToken, from, to, events);

        List<ExternalCalendarEvent> changed = [];
        List<string> deleted = [];
        string? next = null;
        for (var page = 0; page < MaxPages; page++)
        {
            var (status, body) = await http.ReadAsync(address, access.Token, cancellationToken).ConfigureAwait(false);
            if (status == 410 && syncToken is not null)
            {
                return new CalendarDelta { ResetRequired = true };
            }

            if (!IsSuccess(status))
            {
                throw Unreachable("The calendar changes cannot be read.");
            }

            foreach (var item in Items(body, microsoft ? "value" : "items"))
            {
                Collect(item, microsoft, changed, deleted);
            }

            if (microsoft)
            {
                next = WorkspaceProviderHttp.Text(body, "@odata.deltaLink");
                if (WorkspaceProviderHttp.Text(body, "@odata.nextLink") is not { } more || Follows(more) is not { } following)
                {
                    break;
                }

                address = following;
            }
            else
            {
                next = WorkspaceProviderHttp.Text(body, "nextSyncToken");
                if (WorkspaceProviderHttp.Text(body, "nextPageToken") is not { } more)
                {
                    break;
                }

                address = Google(events + "&pageToken=" + Uri.EscapeDataString(more) + (syncToken is null ? string.Empty : "&syncToken=" + Uri.EscapeDataString(syncToken)));
            }
        }

        return new CalendarDelta { Changed = changed, DeletedIds = deleted, NextToken = next };
    }

    private Uri FirstAddress(CalendarAccess access, string? syncToken, string from, string to, string events)
    {
        if (!IsMicrosoft(access.Provider))
        {
            var filter = syncToken is null
                ? "&timeMin=" + Uri.EscapeDataString(from) + "&timeMax=" + Uri.EscapeDataString(to)
                : "&syncToken=" + Uri.EscapeDataString(syncToken);
            return Google(events + filter);
        }

        var window = "/calendarView/delta?startDateTime=" + Uri.EscapeDataString(from) + "&endDateTime=" + Uri.EscapeDataString(to);
        return (syncToken is null ? null : Follows(syncToken)) ?? Graph("me/calendars/" + Uri.EscapeDataString(access.CalendarId) + window);
    }

    /// <summary>Accepts a link only on the Graph host: the access token is never sent elsewhere.</summary>
    /// <param name="link">The link Graph or the stored token gives.</param>
    /// <returns>The address; null when it points elsewhere.</returns>
    private Uri? Follows(string link)
    {
        var graph = options.Value.Teams.GraphBaseUrl;
        return Uri.TryCreate(link, UriKind.Absolute, out var address)
            && string.Equals(address.Host, graph.Host, StringComparison.OrdinalIgnoreCase)
            && string.Equals(address.Scheme, graph.Scheme, StringComparison.Ordinal)
                ? address
                : null;
    }

    private Uri EventAddress(CalendarAccess access, string? eventId)
    {
        var suffix = eventId is null ? string.Empty : "/" + Uri.EscapeDataString(eventId);
        var calendar = Uri.EscapeDataString(access.CalendarId);
        var graph = eventId is null ? "me/calendars/" + calendar + "/events" : "me/events" + suffix;
        return IsMicrosoft(access.Provider) ? Graph(graph) : Google("calendars/" + calendar + "/events" + suffix);
    }

    private async Task<ExternalEventRef> SaveCoreAsync(CalendarAccess access, string? eventId, CalendarEventContent content, CancellationToken cancellationToken)
    {
        var microsoft = IsMicrosoft(access.Provider);
        var method = eventId is null ? HttpMethod.Post : HttpMethod.Patch;
        var etag = microsoft ? "@odata.etag" : "etag";
        var (status, body) = await http.SendJsonAsync(method, EventAddress(access, eventId), access.Token, Body(microsoft, content), cancellationToken).ConfigureAwait(false);
        return IsSuccess(status) && WorkspaceProviderHttp.Text(body, "id") is { } id
            ? new ExternalEventRef(id, WorkspaceProviderHttp.Text(body, etag))
            : throw Unreachable("The calendar event cannot be written.");
    }

    private async Task DeleteCoreAsync(CalendarAccess access, string eventId, CancellationToken cancellationToken)
    {
        var (status, _) = await http.SendJsonAsync(HttpMethod.Delete, EventAddress(access, eventId), access.Token, body: null, cancellationToken).ConfigureAwait(false);
        if (!IsSuccess(status) && status is not (404 or 410))
        {
            throw Unreachable("The calendar event cannot be removed.");
        }
    }
}
