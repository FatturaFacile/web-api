// <copyright file="AssociationsMeetingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the meetings (T2-15) and of the internal fee documents that never reach SDI.</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsMeetingsTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Admin = "/api/v1/associations";

    private const string Meetings = "/api/v1/associations/meetings";

    /// <summary>Every route needs a user and the capability, and unknown meetings are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccessAndUnknownRecords()
    {
        var seed = await factory.SeedDeskAsync();
        var path = $"{Meetings}/{Guid.NewGuid()}";
        using var anonymous = factory.CreateHttpsClient();
        using var reader = await factory.CreateBearerClientAsync(seed.Base.Base.World.ReaderEmail);
        foreach (var route in new[] { Meetings, path, $"{path}/deliveries", $"{path}/letter" })
        {
            using var unauthenticated = await anonymous.GetAsync(route);
            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
            using var forbidden = await reader.GetAsync(route);
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        }

        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        foreach (var route in new[] { path, $"{path}/deliveries", $"{path}/letter" })
        {
            using var missing = await owner.GetAsync(route);
            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        }

        foreach (var action in new[] { "cancel", "close", "minutes" })
        {
            using var missing = await owner.PostAsync($"{path}/{action}", content: null);
            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        }

        using var removed = await owner.DeleteAsync(path);
        Assert.Equal(HttpStatusCode.NotFound, removed.StatusCode);
    }

    /// <summary>A meeting is prepared, updated, listed and deleted while it is a draft.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Meetings_ArePreparedUpdatedAndDeleted()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        using var invalid = await owner.PostAsJsonAsync(Meetings, new { body = "club", online_url = "nowhere" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var created = await owner.PostAsJsonAsync(Meetings, new { body = "board", title = "March", location = "Office" });
        var path = $"{Meetings}/{(await created.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetString()}";

        using var updated = await owner.PutAsJsonAsync(path, new { title = "April" });
        var meeting = await updated.DataAsync();
        Assert.Equal("April", meeting.GetProperty("title").GetString());
        Assert.Equal("Office", meeting.GetProperty("location").GetString());
        using var list = await owner.GetAsync($"{Meetings}?body=board&status=draft");
        Assert.True((await list.DataAsync()).GetArrayLength() > 0);

        using var item = await owner.PostAsJsonAsync($"{path}/agenda-items", new { title = "Budget" });
        Assert.Equal(1, (await item.DataAsync(HttpStatusCode.Created)).GetProperty("position").GetInt32());
        using var upload = new MultipartFormDataContent { { new ByteArrayContent("%PDF-1.4"u8.ToArray()), "file", "budget.pdf" } };
        using var attached = await owner.PostAsync($"{path}/attachments", upload);
        Assert.Equal(HttpStatusCode.Created, attached.StatusCode);
        using var show = await owner.GetAsync(path);
        var shown = await show.DataAsync();
        Assert.Equal(1, shown.GetProperty("agenda_items").GetArrayLength());
        Assert.Equal(1, shown.GetProperty("attachments").GetArrayLength());

        using var removed = await owner.DeleteAsync(path);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
    }

    /// <summary>The letters convene the meeting, which is then held with the quorum, voted on, minuted and closed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Meetings_AreConvenedHeldAndClosed()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var meetingId = await AddAsync(seed, new AssociationMeeting { Body = "assembly", Title = "Spring", FirstCallQuorumPercent = 100m });
        var participant = await AddAsync(seed, new AssociationMeetingParticipant { MeetingId = meetingId, MemberId = seed.Base.Base.AdultId });
        var path = $"{Meetings}/{meetingId}";

        using var early = await owner.PostAsJsonAsync($"{path}/hold", new { call = "first" });
        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        using var letter = await owner.GetAsync($"{path}/letter");
        Assert.Equal("application/pdf", letter.Content.Headers.ContentType?.MediaType);
        using var deliveries = await owner.GetAsync($"{path}/deliveries");
        Assert.Equal("printed", (await deliveries.DataAsync())[0].GetProperty("status").GetString());

        using var withoutQuorum = await owner.PostAsJsonAsync($"{path}/hold", new { call = "first" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withoutQuorum.StatusCode);
        using var attendance = await owner.PostAsJsonAsync($"{path}/attendance", new { entries = new[] { new { participant_id = participant, attendance = "present" } } });
        Assert.True((await attendance.DataAsync()).GetProperty("reached").GetBoolean());
        using var held = await owner.PostAsJsonAsync($"{path}/hold", new { call = "first" });
        Assert.Equal("held", (await held.DataAsync()).GetProperty("status").GetString());

        using var badBallot = await owner.PostAsJsonAsync($"{path}/ballots", new { question = "Ok?", majority_rule = "qualified" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badBallot.StatusCode);
        using var ballot = await owner.PostAsJsonAsync($"{path}/ballots", new { question = "Ok?" });
        Assert.Equal(3, (await ballot.DataAsync(HttpStatusCode.Created)).GetProperty("options").GetArrayLength());

        using var minutes = await owner.PostAsync($"{path}/minutes", content: null);
        Assert.Equal(JsonValueKind.String, (await minutes.DataAsync(HttpStatusCode.Created)).GetProperty("body").ValueKind);
        using var twice = await owner.PostAsync($"{path}/minutes", content: null);
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        using var cancel = await owner.PostAsync($"{path}/cancel", content: null);
        Assert.Equal(HttpStatusCode.Conflict, cancel.StatusCode);
        using var closed = await owner.PostAsync($"{path}/close", content: null);
        Assert.Equal("closed", (await closed.DataAsync()).GetProperty("status").GetString());
    }

    /// <summary>The document of a fee payment is internal: it is refused by every transmission to SDI.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task FeeDocuments_AreNeverSentToSdi()
    {
        var seed = await factory.SeedDeskAsync();
        var year = DateTime.UtcNow.Year;
        _ = await factory.SeedPostingLedgerAsync(seed.Base.Base.World.Tenant, year, year);
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var today = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        using var paid = await owner.PostAsJsonAsync($"{Admin}/instalments/{seed.Base.Base.InstalmentId}/payments", new { amount = "120.00", paid_on = today, method = "cash" });
        var number = (await paid.DataAsync(HttpStatusCode.Created)).GetProperty("receipt").GetProperty("number").GetString()!;

        Invoice document;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            document = await db.Set<Invoice>().IgnoreQueryFilters().AsNoTracking().SingleAsync(i => i.InvoiceNumber == number);
        }

        Assert.True(document.ExcludedFromSdi);
        using var send = await owner.PostAsync($"/api/v1/sales/invoices/{document.Id}/send-sdi", content: null);
        Assert.False(send.IsSuccessStatusCode);
    }

    private async Task<Guid> AddAsync<T>(AssociationsDeskSeed seed, T entity)
        where T : Domain.Primitives.BaseEnterpriseEntity
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (entity is Domain.Primitives.ITenantEntity owned)
        {
            owned.AssignTenant(seed.Base.Base.World.Tenant);
        }

        _ = db.Add(entity);
        _ = await db.SaveChangesAsync();
        return entity.Id;
    }
}
