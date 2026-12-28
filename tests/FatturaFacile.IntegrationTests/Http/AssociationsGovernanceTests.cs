// <copyright file="AssociationsGovernanceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of board decisions, ballots, bookings, books and the access log (T2-9).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsGovernanceTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Admin = "/api/v1/associations";

    /// <summary>Every route needs a user; writes need the write level and stay inside the company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccessAndTenant()
    {
        var seed = await factory.SeedGovernanceAsync();
        var other = await factory.SeedGovernanceAsync();
        using var anonymous = factory.CreateHttpsClient();
        foreach (var path in new[] { "access-logs", $"ballots/{seed.OpenBallotId}", "bookings", "books/members", "books/members/csv", "archive" })
        {
            using var response = await anonymous.GetAsync($"{Admin}/{path}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        using var reader = await factory.CreateBearerClientAsync(seed.Base.World.ReaderEmail);
        foreach (var path in new[]
        {
            $"access-devices/{Guid.NewGuid()}/rotate-secret",
            $"ballots/{seed.OpenBallotId}/open",
            $"ballots/{seed.OpenBallotId}/close",
            $"authorizations/{seed.Base.AuthorizationId}/revoke",
            $"bookings/{Guid.NewGuid()}/cancel",
        })
        {
            using var response = await reader.PostAsync($"{Admin}/{path}", content: null);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        using var removal = await reader.DeleteAsync($"{Admin}/agenda-items/{seed.FreeItemId}");
        Assert.Equal(HttpStatusCode.Forbidden, removal.StatusCode);

        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);
        foreach (var path in new[] { $"ballots/{other.OpenBallotId}/open", $"authorizations/{other.Base.AuthorizationId}/revoke", $"access-devices/{Guid.NewGuid()}/rotate-secret" })
        {
            using var response = await owner.PostAsync($"{Admin}/{path}", content: null);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        using var foreignBallot = await owner.GetAsync($"{Admin}/ballots/{other.OpenBallotId}");
        Assert.Equal(HttpStatusCode.NotFound, foreignBallot.StatusCode);
        using var foreignItem = await owner.DeleteAsync($"{Admin}/agenda-items/{other.FreeItemId}");
        Assert.Equal(HttpStatusCode.NotFound, foreignItem.StatusCode);
        using var foreignRoom = await owner.PostAsJsonAsync($"{Admin}/bookings", Booking(other.ResourceId, 10, 11));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignRoom.StatusCode);
    }

    /// <summary>The secret of a reader is replaced, the log is filtered and an authorization is revoked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AccessAndAuthorizations_Work()
    {
        var seed = await factory.SeedGovernanceAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);

        using var created = await owner.PostAsJsonAsync($"{Admin}/access-devices", new { area_id = seed.Base.AreaId, name = "Gate" });
        var device = await created.DataAsync(HttpStatusCode.Created);
        using var rotated = await owner.PostAsync($"{Admin}/access-devices/{device.GetProperty("id").GetString()}/rotate-secret", content: null);
        var secret = (await rotated.DataAsync()).GetProperty("secret").GetString();
        Assert.Equal(48, secret!.Length);
        Assert.NotEqual(device.GetProperty("secret").GetString(), secret);

        using var logs = await owner.GetAsync($"{Admin}/access-logs?area_id={seed.Base.AreaId}&member_id={seed.Base.AdultId}&decision=allow");
        Assert.Equal(1, (await logs.DataAsync()).GetArrayLength());
        using var denied = await owner.GetAsync($"{Admin}/access-logs?decision=deny");
        Assert.Equal(0, (await denied.DataAsync()).GetArrayLength());

        using var revoked = await owner.PostAsync($"{Admin}/authorizations/{seed.Base.AuthorizationId}/revoke", content: null);
        Assert.Equal("revoked", (await revoked.DataAsync()).GetProperty("status").GetString());
    }

    /// <summary>A ballot opens in session, takes one vote per person and closes with its result.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Ballots_RunTheirCycle()
    {
        var seed = await factory.SeedGovernanceAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);
        var ballot = $"{Admin}/ballots/{seed.OpenBallotId}";
        var vote = new { participant_id = seed.ParticipantId, choice = "yes" };

        using var early = await owner.PostAsync($"{Admin}/ballots/{seed.EarlyBallotId}/open", content: null);
        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        using var notOpen = await owner.PostAsJsonAsync($"{ballot}/votes", vote);
        Assert.Equal(HttpStatusCode.Conflict, notOpen.StatusCode);
        using var notClosable = await owner.PostAsync($"{ballot}/close", content: null);
        Assert.Equal(HttpStatusCode.Conflict, notClosable.StatusCode);

        using var opened = await owner.PostAsync($"{ballot}/open", content: null);
        Assert.Equal("open", (await opened.DataAsync()).GetProperty("status").GetString());
        using var again = await owner.PostAsync($"{ballot}/open", content: null);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);

        using var empty = await owner.PostAsJsonAsync($"{ballot}/votes", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        using var badChoice = await owner.PostAsJsonAsync($"{ballot}/votes", new { participant_id = seed.ParticipantId, choice = "maybe" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badChoice.StatusCode);
        using var stranger = await owner.PostAsJsonAsync($"{ballot}/votes", new { participant_id = Guid.NewGuid(), choice = "yes" });
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        using var cast = await owner.PostAsJsonAsync($"{ballot}/votes", vote);
        Assert.Equal(HttpStatusCode.Created, cast.StatusCode);
        using var twice = await owner.PostAsJsonAsync($"{ballot}/votes", vote);
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);

        using var shown = await owner.GetAsync(ballot);
        var data = await shown.DataAsync();
        Assert.Equal(1, data.GetProperty("voters").GetInt32());
        Assert.Equal(1, data.GetProperty("live_results").GetProperty("counts").GetProperty("yes").GetInt32());

        using var closed = await owner.PostAsync($"{ballot}/close", content: null);
        var result = (await closed.DataAsync()).GetProperty("results");
        Assert.Equal("approved", result.GetProperty("outcome").GetString());
        Assert.Equal(1, result.GetProperty("by_person").GetArrayLength());

        var secret = $"{Admin}/ballots/{seed.SecretBallotId}";
        using var refused = await owner.PostAsJsonAsync($"{secret}/votes", vote);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        using var hidden = await owner.GetAsync(secret);
        Assert.Equal(JsonValueKind.Null, (await hidden.DataAsync()).GetProperty("live_results").ValueKind);
    }

    /// <summary>Bookings of a room never overlap and can be cancelled.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Bookings_RefuseOverlaps()
    {
        var seed = await factory.SeedGovernanceAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);

        using var backwards = await owner.PostAsJsonAsync($"{Admin}/bookings", Booking(seed.ResourceId, 11, 10));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        using var inactive = await owner.PostAsJsonAsync($"{Admin}/bookings", Booking(seed.ClosedResourceId, 10, 11));
        Assert.Equal(HttpStatusCode.Conflict, inactive.StatusCode);

        using var first = await owner.PostAsJsonAsync($"{Admin}/bookings", Booking(seed.ResourceId, 10, 12));
        var booking = await first.DataAsync(HttpStatusCode.Created);
        using var overlap = await owner.PostAsJsonAsync($"{Admin}/bookings", Booking(seed.ResourceId, 11, 13));
        Assert.Equal(HttpStatusCode.Conflict, overlap.StatusCode);
        using var adjacent = await owner.PostAsJsonAsync($"{Admin}/bookings", Booking(seed.ResourceId, 12, 13));
        Assert.Equal(HttpStatusCode.Created, adjacent.StatusCode);

        using var cancelled = await owner.PostAsync($"{Admin}/bookings/{booking.GetProperty("id").GetString()}/cancel", content: null);
        Assert.Equal("cancelled", (await cancelled.DataAsync()).GetProperty("status").GetString());
        using var list = await owner.GetAsync($"{Admin}/bookings?resource_id={seed.ResourceId}&from=2030-05-01T00:00:00Z&to=2030-05-02T00:00:00Z");
        Assert.Equal(1, (await list.DataAsync()).GetArrayLength());
        using var missing = await owner.PostAsync($"{Admin}/bookings/{Guid.NewGuid()}/cancel", content: null);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>The books come from the live records, the CSV is safe for spreadsheets and the archive is searchable.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task BooksAndArchive_ReadTheRecords()
    {
        var seed = await factory.SeedGovernanceAsync();
        using var client = await factory.CreateBearerClientAsync(seed.Base.World.ReaderEmail);
        var year = DateTime.UtcNow.Year.ToString(CultureInfo.InvariantCulture);

        foreach (var book in new[] { "members", "volunteers", "meetings", "protocol" })
        {
            using var response = await client.GetAsync($"{Admin}/books/{book}?year={year}");
            var data = await response.DataAsync();
            Assert.True(data.GetProperty("rows").GetArrayLength() > 0, book);
            Assert.Equal(data.GetProperty("headers").GetArrayLength(), data.GetProperty("rows")[0].GetArrayLength());
        }

        using var unknown = await client.GetAsync($"{Admin}/books/secrets");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        using var csv = await client.GetAsync($"{Admin}/books/protocol/csv");
        Assert.Equal("text/csv", csv.Content.Headers.ContentType?.MediaType);
        Assert.Contains("'=Town hall", await csv.Content.ReadAsStringAsync(), StringComparison.Ordinal);

        using var archive = await client.GetAsync($"{Admin}/archive?q=ASSEMBLY");
        Assert.Equal(2, (await archive.DataAsync()).GetArrayLength());
        using var byMember = await client.GetAsync($"{Admin}/archive?member_id={seed.Base.AdultId}&body=assembly&from={year}-01-01&to={year}-12-31");
        Assert.Equal(2, (await byMember.DataAsync()).GetArrayLength());
        using var register = await client.GetAsync($"{Admin}/archive?q=municipality");
        Assert.Equal("protocol", (await register.DataAsync())[0].GetProperty("type").GetString());
        using var invalid = await client.GetAsync($"{Admin}/archive?body=club");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    /// <summary>A board application goes on the agenda and the decision of the session is applied once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task BoardDecision_AppliesToTheApplication()
    {
        var seed = await factory.SeedGovernanceAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient();
        var publicForm = $"/api/v1/association-public/enrolment/{seed.Base.BoardFormToken}";

        using var content = new MultipartFormDataContent();
        foreach (var (key, value) in new[]
        {
            ("first_name", "Nora"), ("last_name", "Verdi"), ("email", "nora@example.com"), ("birth_date", "1990-01-01"),
            ("tax_code", "BRD1"), ("privacy_accepted", "1"), ("extra[size]", "M"),
        })
        {
            content.Add(new StringContent(value), key);
        }

        using var submitted = await anonymous.PostAsync(publicForm, content);
        var code = (await submitted.DataAsync(HttpStatusCode.Created)).GetProperty("tracking_code").GetString();

        using var book = await owner.GetAsync($"{Admin}/archive?q=Nora");
        var meetingId = (await book.DataAsync())[0].GetProperty("id").GetGuid();
        Assert.Equal(seed.DraftMeetingId, meetingId);

        var items = await factory.AgendaItemsAsync(meetingId);
        var point = items.Single(i => i.ApplicationId is not null);
        Assert.Equal(2, point.Position);
        var decision = $"{Admin}/agenda-items/{point.Id}/decision";

        using var noBody = await owner.PostAsJsonAsync(decision, new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBody.StatusCode);
        using var tooEarly = await owner.PostAsJsonAsync(decision, new { approved = true });
        Assert.Equal(HttpStatusCode.Conflict, tooEarly.StatusCode);
        using var kept = await owner.DeleteAsync($"{Admin}/agenda-items/{point.Id}");
        Assert.Equal(HttpStatusCode.Conflict, kept.StatusCode);
        using var plain = await owner.PostAsJsonAsync($"{Admin}/agenda-items/{seed.FreeItemId}/decision", new { approved = true });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, plain.StatusCode);

        await factory.HoldMeetingAsync(meetingId);
        using var decided = await owner.PostAsJsonAsync(decision, new { approved = true, notes = "Welcome" });
        Assert.Equal("approved", (await decided.DataAsync()).GetProperty("decision").GetString());
        using var repeated = await owner.PostAsJsonAsync(decision, new { approved = false });
        Assert.Equal(HttpStatusCode.Conflict, repeated.StatusCode);
        using var tracked = await anonymous.GetAsync($"{publicForm}/applications/{code}");
        Assert.Equal("approved", (await tracked.DataAsync()).GetProperty("status").GetString());
        using var locked = await owner.DeleteAsync($"{Admin}/agenda-items/{seed.FreeItemId}");
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
    }

    /// <summary>A point without application leaves the agenda of a meeting in preparation.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AgendaItem_IsRemoved()
    {
        var seed = await factory.SeedGovernanceAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);
        using var removed = await owner.DeleteAsync($"{Admin}/agenda-items/{seed.FreeItemId}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        using var again = await owner.DeleteAsync($"{Admin}/agenda-items/{seed.FreeItemId}");
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    private static object Booking(Guid resource, int from, int to) => new
    {
        resource_id = resource,
        starts_at = new DateTime(2030, 5, 1, from, 0, 0, DateTimeKind.Utc),
        ends_at = new DateTime(2030, 5, 1, to, 0, 0, DateTimeKind.Utc),
        title = "Training",
    };
}
