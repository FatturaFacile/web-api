// <copyright file="AssociationsMinutesAndNetworkTests.cs" company="Fattura Facile">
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

/// <summary>HTTP tests of the membership card and life cycle, the minutes and the affiliations (T2-18).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsMinutesAndNetworkTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Root = "/api/v1/associations";

    /// <summary>Every route needs a user and the capability, and unknown records are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccessAndUnknownRecords()
    {
        var seed = await factory.SeedDeskAsync();
        var missing = Guid.NewGuid();
        using var anonymous = factory.CreateHttpsClient();
        using var reader = await factory.CreateBearerClientAsync(seed.Base.Base.World.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        foreach (var route in new[] { $"{Root}/memberships/{missing}/card", $"{Root}/minutes/{missing}", $"{Root}/minutes/{missing}/pdf", $"{Root}/minutes/{missing}/deliveries" })
        {
            using var unauthenticated = await anonymous.GetAsync(route);
            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
            using var forbidden = await reader.GetAsync(route);
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
            using var notFound = await owner.GetAsync(route);
            Assert.Equal(HttpStatusCode.NotFound, notFound.StatusCode);
        }

        foreach (var route in new[] { $"memberships/{missing}/cease", $"memberships/{missing}/suspend", $"minutes/{missing}/approve", $"network/consents/{missing}/grant", $"network/consents/{missing}/withdraw" })
        {
            using var notFound = await owner.PostAsync($"{Root}/{route}", content: null);
            Assert.Equal(HttpStatusCode.NotFound, notFound.StatusCode);
        }

        using var renewal = await owner.PostAsJsonAsync($"{Root}/memberships/{missing}/renew", new { year_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.NotFound, renewal.StatusCode);
        using var update = await owner.PutAsJsonAsync($"{Root}/minutes/{missing}", new { title = "x" });
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        using var distribution = await owner.PostAsJsonAsync($"{Root}/minutes/{missing}/distribute", new { channel = "email", mode = "all" });
        Assert.Equal(HttpStatusCode.NotFound, distribution.StatusCode);
        foreach (var route in new[] { "network/code", "network/consents" })
        {
            using var forbidden = await reader.GetAsync($"{Root}/{route}");
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        }
    }

    /// <summary>A card is downloaded, the membership is renewed, suspended and ended.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Memberships_HaveACardAndALifeCycle()
    {
        var seed = await factory.SeedDeskAsync();
        var tenant = seed.Base.Base.World.Tenant;
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        Guid yearId;
        Guid typeId;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            yearId = (await db.Set<AssociationYear>().IgnoreQueryFilters().FirstAsync(y => y.TenantId == tenant)).Id;
            typeId = (await db.Set<AssociationMembershipType>().IgnoreQueryFilters().FirstAsync(t => t.TenantId == tenant)).Id;
        }

        var laterId = await AddAsync(tenant, new AssociationYear { Code = "later", Name = "Later", StartsOn = new DateOnly(2099, 1, 1), EndsOn = new DateOnly(2099, 12, 31) });
        using var opened = await owner.PostAsJsonAsync($"{Root}/memberships", new { member_id = seed.Base.Base.AdultId, year_id = yearId, membership_type_id = typeId });
        var path = $"{Root}/memberships/{(await opened.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetString()}";
        using var early = await owner.GetAsync($"{path}/card");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        using var activated = await owner.PostAsync($"{path}/activate", content: null);
        var number = (await activated.DataAsync()).GetProperty("card_number").GetString();
        using var card = await owner.GetAsync($"{path}/card");
        Assert.Equal("application/pdf", card.Content.Headers.ContentType?.MediaType);

        using var sameYear = await owner.PostAsJsonAsync($"{path}/renew", new { year_id = yearId });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sameYear.StatusCode);
        using var renewed = await owner.PostAsJsonAsync($"{path}/renew", new { year_id = laterId });
        var next = await renewed.DataAsync(HttpStatusCode.Created);
        Assert.Equal(number, next.GetProperty("card_number").GetString());
        Assert.Equal("active", next.GetProperty("status").GetString());
        using var twice = await owner.PostAsJsonAsync($"{path}/renew", new { year_id = laterId });
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);

        using var tooLong = await owner.PostAsJsonAsync($"{path}/suspend", new { reason = new string('x', 501) });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        using var suspended = await owner.PostAsJsonAsync($"{path}/suspend", new { reason = "Unpaid" });
        Assert.Equal("Unpaid", (await suspended.DataAsync()).GetProperty("status_reason").GetString());
        using var ceased = await owner.PostAsync($"{Root}/memberships/{next.GetProperty("id").GetString()}/cease", content: null);
        Assert.Equal(JsonValueKind.String, (await ceased.DataAsync()).GetProperty("ceased_on").ValueKind);
    }

    /// <summary>Draft minutes are edited, approved, printed and distributed; approved ones are immutable.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Minutes_AreApprovedPrintedAndDistributed()
    {
        var seed = await factory.SeedDeskAsync();
        var tenant = seed.Base.Base.World.Tenant;
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var meetingId = await AddAsync(tenant, new AssociationMeeting { Body = "board", Title = "Spring", Status = "held" });
        _ = await AddAsync(tenant, new AssociationMeetingParticipant { MeetingId = meetingId, MemberId = seed.Base.Base.AdultId });
        using var created = await owner.PostAsync($"{Root}/meetings/{meetingId}/minutes", content: null);
        var path = $"{Root}/minutes/{(await created.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetString()}";

        using var early = await owner.PostAsJsonAsync($"{path}/distribute", new { channel = "email", mode = "all" });
        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        using var empty = await owner.PutAsJsonAsync(path, new { title = string.Empty });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        using var updated = await owner.PutAsJsonAsync(path, new { body = "Agreed." });
        Assert.Equal("Agreed.", (await updated.DataAsync()).GetProperty("body").GetString());
        using var shown = await owner.GetAsync(path);
        Assert.Equal("draft", (await shown.DataAsync()).GetProperty("status").GetString());

        using var approved = await owner.PostAsync($"{path}/approve", content: null);
        Assert.StartsWith("VRB", (await approved.DataAsync()).GetProperty("number").GetString(), StringComparison.Ordinal);
        using var locked = await owner.PutAsJsonAsync(path, new { body = "Changed." });
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        using var again = await owner.PostAsync($"{path}/approve", content: null);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        using var pdf = await owner.GetAsync($"{path}/pdf");
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);

        using var invalid = await owner.PostAsJsonAsync($"{path}/distribute", new { channel = "letter", mode = "selected" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var sent = await owner.PostAsJsonAsync($"{path}/distribute", new { channel = "email", mode = "all" });
        Assert.Equal(1, (await sent.DataAsync()).GetArrayLength());
        using var deliveries = await owner.GetAsync($"{path}/deliveries");
        Assert.Equal("minutes", (await deliveries.DataAsync())[0].GetProperty("subject_type").GetString());
    }

    /// <summary>A parent asks by code; only the affiliate sees the request and decides on the consent.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Affiliations_NeedTheConsentOfTheAffiliate()
    {
        var seed = await factory.SeedDeskAsync();
        var world = seed.Base.Base.World;
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var shown = await owner.GetAsync($"{Root}/network/code");
        var own = (await shown.DataAsync()).GetProperty("affiliation_code").GetString();
        using var itself = await owner.PostAsJsonAsync($"{Root}/network/affiliates", new { affiliation_code = own });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, itself.StatusCode);
        using var unknown = await owner.PostAsJsonAsync($"{Root}/network/affiliates", new { affiliation_code = new string('a', 32) });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);

        var code = new string('b', 32);
        _ = await AddAsync(world.Foreign, new AssociationSetting { NetworkCode = code });
        using var requested = await owner.PostAsJsonAsync($"{Root}/network/affiliates", new { affiliation_code = code });
        Assert.Equal("pending", (await requested.DataAsync(HttpStatusCode.Created)).GetProperty("status").GetString());
        using var duplicate = await owner.PostAsJsonAsync($"{Root}/network/affiliates", new { affiliation_code = code });
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        using var hidden = await owner.GetAsync($"{Root}/network/consents");
        Assert.Equal(0, (await hidden.DataAsync()).GetArrayLength());

        var linkId = await AddAsync(world.Tenant, new AssociationNetworkLink { ParentTenantId = world.Foreign, RequestedAt = DateTime.UtcNow });
        using var list = await owner.GetAsync($"{Root}/network/consents");
        Assert.Equal(world.Foreign, (await list.DataAsync())[0].GetProperty("parent").GetProperty("id").GetGuid());
        using var granted = await owner.PostAsync($"{Root}/network/consents/{linkId}/grant", content: null);
        Assert.Equal("active", (await granted.DataAsync()).GetProperty("status").GetString());
        using var withdrawn = await owner.PostAsync($"{Root}/network/consents/{linkId}/withdraw", content: null);
        Assert.Equal("withdrawn", (await withdrawn.DataAsync()).GetProperty("status").GetString());
    }

    private async Task<Guid> AddAsync<T>(Guid tenant, T entity)
        where T : class, Domain.Primitives.ITenantEntity, Domain.Primitives.IEntity
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        entity.AssignTenant(tenant);
        _ = db.Add(entity);
        _ = await db.SaveChangesAsync();
        return entity.Id;
    }
}
