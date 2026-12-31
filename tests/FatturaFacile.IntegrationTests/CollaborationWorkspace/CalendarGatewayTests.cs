// <copyright file="CalendarGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Infrastructure.CollaborationWorkspace;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.CollaborationWorkspace;

/// <summary>Microsoft Graph and Google Calendar against a scripted provider.</summary>
public sealed class CalendarGatewayTests
{
    private const string Outlook = CalendarProviders.MicrosoftOutlook;

    private const string Google = CalendarProviders.GoogleCalendar;

    private static readonly DateTimeOffset Now = new(2026, 3, 1, 12, 0, 0, TimeSpan.Zero);

    private static readonly CalendarWindow Window = new(new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc));

    [Fact]
    public async Task Calendars_Microsoft_KeepsWritableCalendarsWithAnIdentifier()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(
            /*lang=json,strict*/ """{"value":[{"id":"a","name":"Work","canEdit":true},{"id":"b"},{"id":"ro","name":"Read only","canEdit":false},{"name":"No id"}]}"""));

        var calendars = await Gateway(provider).CalendarsAsync(Outlook, "token", CancellationToken.None);

        Assert.Equal([new ExternalCalendarDto("a", "Work"), new ExternalCalendarDto("b", string.Empty)], calendars);
        var request = Assert.Single(provider.Requests);
        Assert.StartsWith("https://graph.example.test/v1.0/me/calendars?", request.Target, StringComparison.Ordinal);
        Assert.Equal("Bearer token", request.Authorization);
    }

    [Fact]
    public async Task Calendars_Google_MapsTheSummary()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(
            /*lang=json,strict*/ """{"items":[{"id":"primary","summary":"Main"},{"id":"other"},{"summary":"No id"}]}"""));

        var calendars = await Gateway(provider).CalendarsAsync(Google, "token", CancellationToken.None);

        Assert.Equal([new ExternalCalendarDto("primary", "Main"), new ExternalCalendarDto("other", string.Empty)], calendars);
        Assert.StartsWith("https://calendar.example.test/v3/users/me/calendarList?", provider.Requests[0].Target, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData(/*lang=json,strict*/ """{"items":"none"}""")]
    [InlineData("not json")]
    public async Task Calendars_WithoutAList_AreEmpty(string answer)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(answer));

        var calendars = await Gateway(provider).CalendarsAsync(Google, "token", CancellationToken.None);

        Assert.Empty(calendars);
    }

    [Fact]
    public async Task Calendars_Refused_Throw()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer("{}", HttpStatusCode.Forbidden));

        var exception = await Assert.ThrowsAsync<UpstreamFailureException>(() => Gateway(provider).CalendarsAsync(Outlook, "token", CancellationToken.None));

        Assert.Equal("collab_ws_calendar_unreachable", exception.Code);
    }

    [Fact]
    public async Task Delta_Google_ReadsChangesAndCancellations()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(
            """{"nextSyncToken":"s2","items":[""" +
            """{"id":"gone","status":"cancelled"},""" +
            """{"status":"confirmed"},""" +
            """{"id":"timed","etag":"e1","status":"confirmed","summary":"Call","description":"Agenda",""" +
            """ "start":{"dateTime":"2026-01-02T10:00:00+01:00"},"end":{"dateTime":"2026-01-02T11:00:00+01:00"}},""" +
            """{"id":"day","start":{"date":"2026-01-03"},"end":{"date":"not a date"}}]}"""));

        var delta = await Gateway(provider).DeltaAsync(new CalendarAccess(Google, "token", "work"), syncToken: null, Window, CancellationToken.None);

        Assert.Equal("s2", delta.NextToken);
        Assert.False(delta.ResetRequired);
        Assert.Equal(["gone"], delta.DeletedIds);
        Assert.Collection(
            delta.Changed,
            timed =>
            {
                Assert.Equal("timed", timed.Id);
                Assert.Equal("e1", timed.Etag);
                Assert.Equal(new CalendarEventContent("Call", "Agenda", At(2, 9), At(2, 10), AllDay: false), timed.Content);
            },
            day =>
            {
                Assert.Equal("day", day.Id);
                Assert.Null(day.Etag);
                Assert.Equal(new CalendarEventContent(string.Empty, string.Empty, At(3, 0), default, AllDay: true), day.Content);
            });
        var target = Assert.Single(provider.Requests).Target;
        Assert.StartsWith("https://calendar.example.test/v3/calendars/work/events?", target, StringComparison.Ordinal);
        Assert.Contains("&timeMin=2026-01-01T00:00:00Z&timeMax=2026-02-01T00:00:00Z", target, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("s1")]
    public async Task Delta_Google_FollowsThePages(string? syncToken)
    {
        var pages = 0;
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(++pages == 1
            ? /*lang=json,strict*/ """{"nextPageToken":"p2","items":[{"id":"a","status":"cancelled"}]}"""
            : /*lang=json,strict*/ """{"nextSyncToken":"s9","items":[{"id":"b","status":"cancelled"}]}"""));

        var delta = await Gateway(provider).DeltaAsync(new CalendarAccess(Google, "token", "work"), syncToken, Window, CancellationToken.None);

        Assert.Equal(["a", "b"], delta.DeletedIds);
        Assert.Equal("s9", delta.NextToken);
        Assert.Equal(2, provider.Requests.Count);
        Assert.Contains("&pageToken=p2", provider.Requests[1].Target, StringComparison.Ordinal);
        Assert.Equal(syncToken is not null, provider.Requests[0].Target.Contains("&syncToken=s1", StringComparison.Ordinal));
        Assert.Equal(syncToken is not null, provider.Requests[1].Target.Contains("&syncToken=s1", StringComparison.Ordinal));
        Assert.Equal(syncToken is null, provider.Requests[0].Target.Contains("&timeMin=", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Delta_Google_StopsAfterTwentyPages()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(/*lang=json,strict*/ """{"nextPageToken":"again"}"""));

        var delta = await Gateway(provider).DeltaAsync(new CalendarAccess(Google, "token", "work"), syncToken: null, Window, CancellationToken.None);

        Assert.Equal(20, provider.Requests.Count);
        Assert.Null(delta.NextToken);
        Assert.Empty(delta.Changed);
    }

    [Fact]
    public async Task Delta_Microsoft_ReadsChangesAndFollowsGraphLinks()
    {
        var pages = 0;
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(++pages == 1
            ? """{"@odata.nextLink":"https://graph.example.test/v1.0/next?page=2","value":[""" +
              """{"id":"gone","@removed":{"reason":"deleted"}},""" +
              """{"id":"m","@odata.etag":"W/1","subject":"Review","body":{"content":"Notes"},"isAllDay":true,""" +
              """ "start":{"dateTime":"2026-01-04T00:00:00.0000000"},"end":{"dateTime":"2026-01-05T00:00:00.0000000"}}]}"""
            : /*lang=json,strict*/ """{"@odata.deltaLink":"https://graph.example.test/v1.0/delta?token=d","value":[{"id":"bare","@removed":"no","isAllDay":false}]}"""));

        var delta = await Gateway(provider).DeltaAsync(new CalendarAccess(Outlook, "token", "work"), syncToken: null, Window, CancellationToken.None);

        Assert.Equal(["gone"], delta.DeletedIds);
        Assert.Equal("https://graph.example.test/v1.0/delta?token=d", delta.NextToken);
        Assert.Collection(
            delta.Changed,
            full =>
            {
                Assert.Equal("W/1", full.Etag);
                Assert.Equal(new CalendarEventContent("Review", "Notes", At(4, 0), At(5, 0), AllDay: true), full.Content);
            },
            bare => Assert.Equal(new CalendarEventContent(string.Empty, string.Empty, default, default, AllDay: false), bare.Content));
        Assert.Contains(
            "/me/calendars/work/calendarView/delta?startDateTime=2026-01-01T00:00:00Z&endDateTime=2026-02-01T00:00:00Z",
            provider.Requests[0].Target,
            StringComparison.Ordinal);
        Assert.Equal("https://graph.example.test/v1.0/next?page=2", provider.Requests[1].Address.AbsoluteUri);
    }

    [Fact]
    public async Task Delta_Microsoft_ResumesFromAGraphDeltaLink()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer("{}"));

        _ = await Gateway(provider).DeltaAsync(new CalendarAccess(Outlook, "token", "work"), "https://GRAPH.example.test/v1.0/delta?token=d", Window, CancellationToken.None);

        Assert.Equal("https://graph.example.test/v1.0/delta?token=d", Assert.Single(provider.Requests).Address.AbsoluteUri);
    }

    [Theory]
    [InlineData("https://evil.example.test/v1.0/delta")]
    [InlineData("not a link")]
    [InlineData("other-scheme")]
    public async Task Delta_Microsoft_NeverSendsTheTokenElsewhere(string link)
    {
        var stored = string.Equals(link, "other-scheme", StringComparison.Ordinal)
            ? new UriBuilder(Uri.UriSchemeHttp, "graph.example.test") { Path = "v1.0/delta" }.Uri.AbsoluteUri
            : link;
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(
            /*lang=json,strict*/ """{"@odata.nextLink":"https://evil.example.test/next"}"""));

        var delta = await Gateway(provider).DeltaAsync(new CalendarAccess(Outlook, "token", "work"), stored, Window, CancellationToken.None);

        Assert.Null(delta.NextToken);
        var request = Assert.Single(provider.Requests);
        Assert.Equal("graph.example.test", request.Address.Host);
        Assert.Contains("/me/calendars/work/calendarView/delta?", request.Target, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(Outlook)]
    [InlineData(Google)]
    public async Task Delta_ExpiredToken_AsksForAReset(string provider)
    {
        using var handler = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer("{}", HttpStatusCode.Gone));
        var access = new CalendarAccess(provider, "token", "work");

        var delta = await Gateway(handler).DeltaAsync(access, "stale", Window, CancellationToken.None);
        var exception = await Assert.ThrowsAsync<UpstreamFailureException>(() => Gateway(handler).DeltaAsync(access, syncToken: null, Window, CancellationToken.None));

        Assert.True(delta.ResetRequired);
        Assert.Equal("The calendar changes cannot be read.", exception.Message);
    }

    [Fact]
    public async Task Delta_Unreachable_Throws()
    {
        using var provider = new ScriptedProviderHandler(_ => throw new HttpRequestException("down"));

        var exception = await Assert.ThrowsAsync<UpstreamFailureException>(
            () => Gateway(provider).DeltaAsync(new CalendarAccess(Google, "token", "work"), "s1", Window, CancellationToken.None));

        Assert.Equal("collab_ws_calendar_unreachable", exception.Code);
    }

    [Theory]
    [InlineData(null, "POST", "/me/calendars/work/events")]
    [InlineData("ev1", "PATCH", "/me/events/ev1")]
    public async Task Save_Microsoft_WritesTheEvent(string? eventId, string method, string path)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(
            /*lang=json,strict*/ """{"id":"new","@odata.etag":"W/2"}""", HttpStatusCode.Created));
        var content = new CalendarEventContent("Review", "Notes", At(4, 9), At(4, 10), AllDay: false, ShowAs: "tentative");

        var saved = await Gateway(provider).SaveAsync(new CalendarAccess(Outlook, "token", "work"), eventId, content, CancellationToken.None);

        Assert.Equal(new ExternalEventRef("new", "W/2"), saved);
        var request = Assert.Single(provider.Requests);
        Assert.Equal(method, request.Method.Method);
        Assert.Equal("/v1.0" + path, request.Address.AbsolutePath);
        var body = request.Json();
        Assert.Equal("Review", body.GetProperty("subject").GetString());
        Assert.Equal("Notes", body.GetProperty("body").GetProperty("content").GetString());
        Assert.Equal("2026-01-04T09:00:00", body.GetProperty("start").GetProperty("dateTime").GetString());
        Assert.Equal("UTC", body.GetProperty("end").GetProperty("timeZone").GetString());
        Assert.Equal("tentative", body.GetProperty("showAs").GetString());
        Assert.False(body.GetProperty("isAllDay").GetBoolean());
    }

    [Theory]
    [InlineData(null, false, "busy", "opaque", "/calendars/work/events")]
    [InlineData("ev1", true, "free", "transparent", "/calendars/work/events/ev1")]
    public async Task Save_Google_WritesTheEvent(string? eventId, bool allDay, string showAs, string transparency, string path)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(/*lang=json,strict*/ """{"id":"new","etag":"e2"}"""));
        var content = new CalendarEventContent("Call", "Agenda", At(4, 9), At(4, 10), allDay, showAs);

        var saved = await Gateway(provider).SaveAsync(new CalendarAccess(Google, "token", "work"), eventId, content, CancellationToken.None);

        Assert.Equal(new ExternalEventRef("new", "e2"), saved);
        var request = Assert.Single(provider.Requests);
        Assert.Equal("/v3" + path, request.Address.AbsolutePath);
        var body = request.Json();
        Assert.Equal(transparency, body.GetProperty("transparency").GetString());
        var start = body.GetProperty("start");
        Assert.Equal(allDay ? "2026-01-04" : "2026-01-04T09:00:00Z", start.GetProperty(allDay ? "date" : "dateTime").GetString());
        Assert.Equal(JsonValueKind.Object, body.GetProperty("end").ValueKind);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, /*lang=json,strict*/ """{"id":"x"}""")]
    [InlineData(HttpStatusCode.OK, "{}")]
    public async Task Save_WithoutAnAcceptedIdentifier_Throws(HttpStatusCode status, string answer)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(answer, status));
        var content = new CalendarEventContent("Call", "Agenda", At(4, 9), At(4, 10), AllDay: false);

        var exception = await Assert.ThrowsAsync<UpstreamFailureException>(
            () => Gateway(provider).SaveAsync(new CalendarAccess(Google, "token", "work"), eventId: null, content, CancellationToken.None));

        Assert.Equal("The calendar event cannot be written.", exception.Message);
    }

    [Theory]
    [InlineData(HttpStatusCode.NoContent)]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.Gone)]
    public async Task Delete_GoneOrRemoved_Succeeds(HttpStatusCode status)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(string.Empty, status));

        await Gateway(provider).DeleteAsync(new CalendarAccess(Outlook, "token", "work"), "ev1", CancellationToken.None);

        var request = Assert.Single(provider.Requests);
        Assert.Equal(HttpMethod.Delete, request.Method);
        Assert.Equal("/v1.0/me/events/ev1", request.Address.AbsolutePath);
    }

    [Theory]
    [InlineData(HttpStatusCode.MultipleChoices)]
    [InlineData(HttpStatusCode.InternalServerError)]
    public async Task Delete_Refused_Throws(HttpStatusCode status)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer("{}", status));

        var exception = await Assert.ThrowsAsync<UpstreamFailureException>(
            () => Gateway(provider).DeleteAsync(new CalendarAccess(Google, "token", "work"), "ev1", CancellationToken.None));

        Assert.Equal("The calendar event cannot be removed.", exception.Message);
    }

    [Theory]
    [InlineData(Outlook, "https://login.example.test/organizations/oauth2/v2.0/token", "ms-client")]
    [InlineData(Google, "https://google.example.test/token", "google-client")]
    public async Task Refresh_RenewsTheTokens(string provider, string address, string clientId)
    {
        using var handler = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(
            /*lang=json,strict*/ """{"access_token":"a2","refresh_token":"r2","expires_in":120}"""));

        var tokens = await Gateway(handler).RefreshAsync(provider, "r1", CancellationToken.None);

        Assert.Equal("a2", tokens["access_token"]);
        Assert.Equal("r2", tokens["refresh_token"]);
        Assert.Equal(Now.AddSeconds(120).ToString("O", CultureInfo.InvariantCulture), tokens["expires_at"]);
        var request = Assert.Single(handler.Requests);
        Assert.Equal(address, request.Address.AbsoluteUri);
        var form = request.Form();
        Assert.Equal("refresh_token", form["grant_type"]);
        Assert.Equal("r1", form["refresh_token"]);
        Assert.Equal(clientId, form["client_id"]);
        Assert.Equal("s", form["client_secret"]);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{"access_token":"a2"}""")]
    [InlineData(/*lang=json,strict*/ """{"access_token":"a2","refresh_token":"","expires_in":"120"}""")]
    public async Task Refresh_WithoutRotation_KeepsTheTokenForOneHour(string answer)
    {
        using var handler = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(answer));

        var tokens = await Gateway(handler).RefreshAsync(Google, "r1", CancellationToken.None);

        Assert.Equal("r1", tokens["refresh_token"]);
        Assert.Equal(Now.AddHours(1).ToString("O", CultureInfo.InvariantCulture), tokens["expires_at"]);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, /*lang=json,strict*/ """{"access_token":"a2"}""")]
    [InlineData(HttpStatusCode.OK, "{}")]
    [InlineData(HttpStatusCode.OK, /*lang=json,strict*/ """{"access_token":""}""")]
    public async Task Refresh_Refused_Throws(HttpStatusCode status, string answer)
    {
        using var handler = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(answer, status));

        var exception = await Assert.ThrowsAsync<UpstreamFailureException>(() => Gateway(handler).RefreshAsync(Outlook, "r1", CancellationToken.None));

        Assert.Equal("collab_ws_calendar_unreachable", exception.Code);
    }

    private static DateTime At(int day, int hour) => new(2026, 1, day, hour, 0, 0, DateTimeKind.Utc);

    private static CalendarGateway Gateway(ScriptedProviderHandler provider) =>
        new(new WorkspaceProviderHttp(provider), Options.Create(WorkspaceSettings.Create()), new FixedClock(Now));
}
