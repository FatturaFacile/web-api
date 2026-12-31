// <copyright file="AssociationsRegistryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the meeting notices, proxies and the registry of people (T2-16).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsRegistryTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Meetings = "/api/v1/associations/meetings";

    private const string Members = "/api/v1/associations/members";

    private const string Documents = "/api/v1/associations/member-documents";

    /// <summary>Every route needs a user and the capability, and unknown records are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccessAndUnknownRecords()
    {
        var seed = await factory.SeedDeskAsync();
        var missing = Guid.NewGuid();
        using var anonymous = factory.CreateHttpsClient();
        using var reader = await factory.CreateBearerClientAsync(seed.Base.Base.World.ReaderEmail);
        foreach (var route in new[] { Members, $"{Members}/export", $"{Members}/{missing}", $"{Members}/{missing}/authorizations", $"{Documents}/expiring", $"{Documents}/{missing}/download", $"{Meetings}/{missing}/quorum" })
        {
            using var unauthenticated = await anonymous.GetAsync(route);
            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
            using var forbidden = await reader.GetAsync(route);
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        }

        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        foreach (var route in new[] { $"{Members}/{missing}", $"{Members}/{missing}/authorizations", $"{Documents}/{missing}/download", $"{Meetings}/{missing}/quorum" })
        {
            using var notFound = await owner.GetAsync(route);
            Assert.Equal(HttpStatusCode.NotFound, notFound.StatusCode);
        }

        using var member = await owner.DeleteAsync($"{Members}/{missing}");
        Assert.Equal(HttpStatusCode.NotFound, member.StatusCode);
        using var document = await owner.DeleteAsync($"{Documents}/{missing}");
        Assert.Equal(HttpStatusCode.NotFound, document.StatusCode);
        using var notice = await owner.PostAsJsonAsync($"{Meetings}/{missing}/notices", new { channel = "email", mode = "all" });
        Assert.Equal(HttpStatusCode.NotFound, notice.StatusCode);
        using var participants = await owner.PostAsJsonAsync($"{Meetings}/{missing}/participants", new { source = "members" });
        Assert.Equal(HttpStatusCode.NotFound, participants.StatusCode);
        using var proxy = await owner.PostAsJsonAsync($"{Meetings}/{missing}/proxies", new { grantor_participant_id = Guid.NewGuid(), holder_participant_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.NotFound, proxy.StatusCode);
        using var authorization = await owner.PostAsJsonAsync($"{Members}/{missing}/authorizations", new { title = "Trip", body = "Consent" });
        Assert.Equal(HttpStatusCode.NotFound, authorization.StatusCode);
    }

    /// <summary>A person is registered, listed, exported, updated and removed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Members_AreRegisteredUpdatedAndRemoved()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        using var invalid = await owner.PostAsJsonAsync(Members, new { email = "nowhere", status = "gone" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var values = new { first_name = "Ada", last_name = "=Verdi", phone = "+41790000000", tax_code = "vrdada80a01h501u", health_notes = "Asthma" };
        using var created = await owner.PostAsJsonAsync(Members, values);
        var person = await created.DataAsync(HttpStatusCode.Created);
        var path = $"{Members}/{person.GetProperty("id").GetString()}";
        Assert.Equal("VRDADA80A01H501U", person.GetProperty("tax_code").GetString());
        Assert.Equal("Asthma", person.GetProperty("health_notes").GetString());
        using var sameCode = await owner.PostAsJsonAsync(Members, new { first_name = "Eva", last_name = "Neri", tax_code = "VRDADA80A01H501U" });
        Assert.Equal(HttpStatusCode.Conflict, sameCode.StatusCode);
        using var sameContact = await owner.PostAsJsonAsync(Members, new { contact_id = person.GetProperty("contact_id").GetString() });
        Assert.Equal(HttpStatusCode.Conflict, sameContact.StatusCode);
        using var unknownField = await owner.PutAsJsonAsync(path, new { custom_fields = new { shoe = "42" } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownField.StatusCode);

        using var updated = await owner.PutAsJsonAsync(path, new { first_name = "Adele", phone = string.Empty });
        var changed = await updated.DataAsync();
        Assert.Equal("Adele", changed.GetProperty("first_name").GetString());
        Assert.Equal("=Verdi", changed.GetProperty("last_name").GetString());
        Assert.Equal(JsonValueKind.Null, changed.GetProperty("phone").ValueKind);
        using var list = await owner.GetAsync($"{Members}?search=adele&status=active");
        Assert.Equal(1, (await list.DataAsync()).GetArrayLength());
        using var shown = await owner.GetAsync(path);
        Assert.Equal(0, (await shown.DataAsync()).GetProperty("memberships").GetArrayLength());
        using var export = await owner.GetAsync($"{Members}/export?search=adele");
        var csv = await export.Content.ReadAsStringAsync();
        Assert.Contains("'=Verdi", csv, StringComparison.Ordinal);
        Assert.DoesNotContain("Asthma", csv, StringComparison.Ordinal);

        using var removed = await owner.DeleteAsync(path);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        using var gone = await owner.GetAsync(path);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>Authorizations are asked for, and the documents of a person are listed, downloaded and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AuthorizationsAndDocuments_AreManagedByTheStaff()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var path = $"{Members}/{seed.Base.Base.MinorId}/authorizations";
        using var past = await owner.PostAsJsonAsync(path, new { title = "Camp", body = "Consent", valid_until = "2000-01-01" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, past.StatusCode);
        using var asked = await owner.PostAsJsonAsync(path, new { title = "Camp", body = "Consent" });
        Assert.Equal("pending", (await asked.DataAsync(HttpStatusCode.Created)).GetProperty("status").GetString());
        using var authorizations = await owner.GetAsync(path);
        Assert.Equal(2, (await authorizations.DataAsync()).GetArrayLength());

        var documentId = seed.Base.Base.DocumentId;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var document = await db.Set<AssociationMemberDocument>().IgnoreQueryFilters().SingleAsync(d => d.Id == documentId);
            document.ExpiresOn = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5);
            _ = await db.SaveChangesAsync();
        }

        using var expiring = await owner.GetAsync($"{Documents}/expiring?days=10");
        Assert.Equal(1, (await expiring.DataAsync()).GetArrayLength());
        using var download = await owner.GetAsync($"{Documents}/{documentId}/download");
        Assert.Equal("application/pdf", download.Content.Headers.ContentType?.MediaType);
        using var removed = await owner.DeleteAsync($"{Documents}/{documentId}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
    }

    /// <summary>Participants are called, the notice is sent and proxies are limited.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Meetings_CallParticipantsSendTheNoticeAndRecordProxies()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        using var created = await owner.PostAsJsonAsync(Meetings, new { body = "assembly", title = "Spring", proxies_allowed = true });
        var path = $"{Meetings}/{(await created.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetString()}";
        using var empty = await owner.PostAsJsonAsync($"{path}/notices", new { channel = "sms", mode = "all" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        using var badSource = await owner.PostAsJsonAsync($"{path}/participants", new { source = "everyone" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSource.StatusCode);
        using var unknownType = await owner.PostAsJsonAsync($"{path}/participants", new { source = "registry_type", registry_type_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownType.StatusCode);
        using var board = await owner.PostAsJsonAsync($"{path}/participants", new { source = "board" });
        Assert.Equal(0, (await board.DataAsync()).GetProperty("added").GetInt32());

        using var person = await owner.PostAsJsonAsync(Members, new { first_name = "Piero", last_name = "Rossi", phone = "+41790000001" });
        var personId = (await person.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetString();
        var ids = new[] { personId!, seed.Base.Base.AdultId.ToString(), seed.Base.Base.MinorId.ToString() };
        using var added = await owner.PostAsJsonAsync($"{path}/participants", new { source = "selected", member_ids = ids });
        Assert.Equal(3, (await added.DataAsync()).GetProperty("added").GetInt32());

        using var letterChannel = await owner.PostAsJsonAsync($"{path}/notices", new { channel = "letter", mode = "all" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, letterChannel.StatusCode);
        using var sent = await owner.PostAsJsonAsync($"{path}/notices", new { channel = "sms", mode = "all" });
        var deliveries = (await sent.DataAsync()).EnumerateArray().ToList();
        Assert.Equal(3, deliveries.Count);
        Assert.Contains(deliveries, d => string.Equals(d.GetProperty("status").GetString(), "no_recipient", StringComparison.Ordinal));
        using var shown = await owner.GetAsync(path);
        var meeting = await shown.DataAsync();
        Assert.Equal("convened", meeting.GetProperty("status").GetString());

        var roster = meeting.GetProperty("participants").EnumerateArray().ToList();
        string Participant(string memberId) => roster.Single(p => string.Equals(p.GetProperty("member_id").GetString(), memberId, StringComparison.Ordinal)).GetProperty("id").GetString()!;
        var proxy = new { grantor_participant_id = Participant(ids[1]), holder_participant_id = Participant(ids[0]) };
        using var withoutLimit = await owner.PostAsJsonAsync($"{path}/proxies", proxy);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withoutLimit.StatusCode);
        await LimitProxiesAsync(seed, 1);
        using var fromMinor = await owner.PostAsJsonAsync($"{path}/proxies", new { grantor_participant_id = Participant(ids[2]), holder_participant_id = Participant(ids[0]) });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, fromMinor.StatusCode);
        using var granted = await owner.PostAsJsonAsync($"{path}/proxies", proxy);
        Assert.Equal("absent", (await granted.DataAsync()).GetProperty("attendance").GetString());
        using var chain = await owner.PostAsJsonAsync($"{path}/proxies", new { grantor_participant_id = Participant(ids[0]), holder_participant_id = Participant(ids[1]) });
        Assert.Equal(HttpStatusCode.Conflict, chain.StatusCode);
        using var quorum = await owner.GetAsync($"{path}/quorum?call=second");
        Assert.Equal(2, (await quorum.DataAsync()).GetProperty("eligible").GetInt32());
    }

    private async Task LimitProxiesAsync(AssociationsDeskSeed seed, int maximum)
    {
        var tenant = seed.Base.Base.World.Tenant;
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var setting = await db.Set<AssociationSetting>().IgnoreQueryFilters().SingleOrDefaultAsync(s => s.TenantId == tenant);
        if (setting is null)
        {
            setting = new AssociationSetting();
            setting.AssignTenant(tenant);
            _ = db.Add(setting);
        }

        setting.MaxProxiesPerHolder = maximum;
        _ = await db.SaveChangesAsync();
    }
}
