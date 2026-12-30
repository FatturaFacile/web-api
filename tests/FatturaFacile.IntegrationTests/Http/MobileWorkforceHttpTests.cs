// <copyright file="MobileWorkforceHttpTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class MobileWorkforceHttpTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Sites = MobileTestSupport.Root + "/work-sites";

    private const string Shifts = MobileTestSupport.Root + "/shifts";

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        foreach (var path in new[] { Sites, Shifts, MobileTestSupport.Root + "/tenants", MobileTestSupport.Root + "/sync", MobileTestSupport.Root + "/payslips" })
        {
            using var response = await client.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        using var parse = await client.SendJsonAsync(HttpMethod.Post, MobileTestSupport.Root + "/receipts/parse", new { text = "x" });
        Assert.Equal(HttpStatusCode.Unauthorized, parse.StatusCode);
    }

    [Fact]
    public async Task WorkSites_CanBeCreatedChangedListedAndDeletedByAnAdministrator()
    {
        var world = await factory.SeedMobileWorldAsync("mob-sites");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var stranger = await factory.CreateBearerClientAsync(world.StrangerEmail);

        var id = await CreateSiteAsync(owner, "Depot");
        _ = await CreateSiteAsync(owner, "Closed", active: false);
        using var listed = await member.GetAtAsync(Sites);
        using var renamed = await owner.SendJsonAsync(HttpMethod.Put, Sites + "/" + id, new { name = "Main depot", radius_meters = 200 });
        using var tooSmall = await owner.SendJsonAsync(HttpMethod.Put, Sites + "/" + id, new { radius_meters = 5 });
        using var emptied = await owner.SendJsonAsync(HttpMethod.Put, Sites + "/" + id, new { name = (string?)null });
        using var missing = await owner.SendJsonAsync(HttpMethod.Put, Sites + "/" + Guid.NewGuid(), new { name = "x" });
        using var foreign = await stranger.SendJsonAsync(HttpMethod.Put, Sites + "/" + id, new { name = "hijack" });
        using var foreignDelete = await stranger.DeleteAtAsync(Sites + "/" + id);
        using var removed = await owner.DeleteAtAsync(Sites + "/" + id);
        using var removedAgain = await owner.DeleteAtAsync(Sites + "/" + id);
        using var after = await member.GetAtAsync(Sites);

        var rows = (await DataOf(listed)).EnumerateArray().ToList();
        Assert.Equal("Depot", Assert.Single(rows).GetProperty("name").GetString());
        Assert.Equal(150, rows[0].GetProperty("radius_meters").GetInt32());
        Assert.True(rows[0].GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
        var data = await DataOf(renamed);
        Assert.Equal("Main depot", data.GetProperty("name").GetString());
        Assert.Equal(200, data.GetProperty("radius_meters").GetInt32());
        Assert.Equal(46.01m, data.GetProperty("latitude").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooSmall.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptied.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, removedAgain.StatusCode);
        Assert.Empty((await DataOf(after)).EnumerateArray());
    }

    [Fact]
    public async Task WorkSites_RefuseMembersWithoutTheRightAndInvalidBodies()
    {
        var world = await factory.SeedMobileWorldAsync("mob-sites2");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var id = await CreateSiteAsync(owner);

        using var create = await member.SendJsonAsync(HttpMethod.Post, Sites, new { name = "x", latitude = 1, longitude = 2 });
        using var update = await member.SendJsonAsync(HttpMethod.Put, Sites + "/" + id, new { name = "x" });
        using var delete = await member.DeleteAtAsync(Sites + "/" + id);
        using var list = await denied.GetAtAsync(Sites);
        using var empty = await owner.SendJsonAsync(HttpMethod.Post, Sites, new { name = string.Empty, latitude = 100, longitude = "far" });
        using var wrongType = await owner.SendJsonAsync(HttpMethod.Post, Sites, new { name = 5, latitude = 1, longitude = 2 });

        Assert.Equal(HttpStatusCode.Forbidden, create.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, list.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
    }

    [Fact]
    public async Task Shifts_AreScheduledByAdministrators_AndSeenByTheEmployee()
    {
        var world = await factory.SeedMobileWorldAsync("mob-shifts");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var stranger = await factory.CreateBearerClientAsync(world.StrangerEmail);
        // Callers declare who they are in the header, so the "user_id" of the query string only filters the list
        owner.DefaultRequestHeaders.Add("X-User-Id", world.OwnerId.ToString());
        member.DefaultRequestHeaders.Add("X-User-Id", world.MemberId.ToString());
        var site = await CreateSiteAsync(owner, "Plant");
        var start = DateTime.UtcNow.AddDays(1);

        using var created = await owner.SendJsonAsync(HttpMethod.Post, Shifts, new { user_id = world.MemberId, work_site_id = site, starts_at = Iso(start), ends_at = Iso(start.AddHours(8)), notes = "Early" });
        using var other = await owner.SendJsonAsync(HttpMethod.Post, Shifts, new { user_id = world.OwnerId, starts_at = Iso(start), ends_at = Iso(start.AddHours(4)), shift_type = "night" });
        using var mine = await member.GetAtAsync(Shifts);
        using var windowed = await member.GetAtAsync(Shifts + "?from=2020-01-01&to=2020-02-01");
        using var snooping = await member.GetAtAsync(Shifts + "?user_id=" + world.OwnerId);
        using var asAdmin = await owner.GetAtAsync(Shifts + "?user_id=" + world.MemberId);
        using var ownById = await member.GetAtAsync(Shifts + "?user_id=" + world.MemberId);
        using var backwards = await member.GetAtAsync(Shifts + "?from=2026-02-01&to=2026-01-01");
        using var notADate = await member.GetAtAsync(Shifts + "?from=yesterday");

        var shift = await DataOf(created);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("regular", shift.GetProperty("shift_type").GetString());
        Assert.Equal("Plant", shift.GetProperty("work_site").GetProperty("name").GetString());
        Assert.Equal("Early", shift.GetProperty("notes").GetString());
        Assert.Equal(HttpStatusCode.Created, other.StatusCode);
        var own = (await DataOf(mine)).EnumerateArray().ToList();
        Assert.Equal(IdOf(shift), IdOf(Assert.Single(own)));
        Assert.Equal(world.MemberId, own[0].GetProperty("user_id").GetGuid());
        Assert.Empty((await DataOf(windowed)).EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, snooping.StatusCode);
        Assert.Single((await DataOf(asAdmin)).EnumerateArray());
        Assert.Single((await DataOf(ownById)).EnumerateArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notADate.StatusCode);

        using var foreignDelete = await stranger.DeleteAtAsync(Shifts + "/" + IdOf(shift));
        using var removed = await owner.DeleteAtAsync(Shifts + "/" + IdOf(shift));
        using var removedAgain = await owner.DeleteAtAsync(Shifts + "/" + IdOf(shift));
        using var memberDelete = await member.DeleteAtAsync(Shifts + "/" + IdOf(shift));
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, removedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberDelete.StatusCode);
    }

    [Fact]
    public async Task Shifts_RefuseMembersWithoutTheRightAndInvalidBodies()
    {
        var world = await factory.SeedMobileWorldAsync("mob-shifts2");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var start = DateTime.UtcNow.AddDays(1);
        var body = new { user_id = world.MemberId, starts_at = Iso(start), ends_at = Iso(start.AddHours(1)) };

        using var forbidden = await member.SendJsonAsync(HttpMethod.Post, Shifts, body);
        using var backwards = await owner.SendJsonAsync(HttpMethod.Post, Shifts, new { user_id = world.MemberId, starts_at = Iso(start), ends_at = Iso(start.AddHours(-1)) });
        using var unknownUser = await owner.SendJsonAsync(HttpMethod.Post, Shifts, new { user_id = Guid.NewGuid(), starts_at = Iso(start), ends_at = Iso(start.AddHours(1)) });
        using var foreignUser = await owner.SendJsonAsync(HttpMethod.Post, Shifts, new { user_id = world.StrangerId, starts_at = Iso(start), ends_at = Iso(start.AddHours(1)) });
        using var unknownSite = await owner.SendJsonAsync(HttpMethod.Post, Shifts, new { user_id = world.MemberId, work_site_id = Guid.NewGuid(), starts_at = Iso(start), ends_at = Iso(start.AddHours(1)) });
        using var badType = await owner.SendJsonAsync(HttpMethod.Post, Shifts, new { user_id = world.MemberId, starts_at = Iso(start), ends_at = Iso(start.AddHours(1)), shift_type = "weekend" });
        using var notAUuid = await owner.SendJsonAsync(HttpMethod.Post, Shifts, new { user_id = "me", starts_at = Iso(start), ends_at = Iso(start.AddHours(1)) });

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownUser.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignUser.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownSite.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAUuid.StatusCode);
    }

    [Fact]
    public async Task Bootstrap_ReportsTheWorkSitesAndTheUpcomingShiftsOfTheUser()
    {
        var world = await factory.SeedMobileWorldAsync("mob-boot");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        _ = await CreateSiteAsync(owner, "Plant");
        _ = await CreateSiteAsync(owner, "Closed", active: false);
        var start = DateTime.UtcNow.AddHours(2);
        using var shift = await owner.SendJsonAsync(HttpMethod.Post, Shifts, new { user_id = world.MemberId, starts_at = Iso(start), ends_at = Iso(start.AddHours(8)) });
        Assert.Equal(HttpStatusCode.Created, shift.StatusCode);

        using var response = await member.GetAtAsync(MobileTestSupport.Root + "/bootstrap");

        var attendance = (await DataOf(response)).GetProperty("attendance");
        Assert.Equal("Plant", Assert.Single(attendance.GetProperty("work_sites").EnumerateArray()).GetProperty("name").GetString());
        Assert.Single(attendance.GetProperty("upcoming_shifts").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, attendance.GetProperty("open_entry").ValueKind);
    }

    [Fact]
    public async Task Tenants_ListTheCompaniesOfTheUser()
    {
        var world = await factory.SeedMobileWorldAsync("mob-tenants");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var response = await member.GetAtAsync(MobileTestSupport.Root + "/tenants");
        using var forbidden = await denied.GetAtAsync(MobileTestSupport.Root + "/tenants");

        var rows = (await DataOf(response)).EnumerateArray().ToList();
        Assert.Equal(world.TenantId, Assert.Single(rows).GetProperty("tenant_id").GetGuid());
        Assert.Equal("member", rows[0].GetProperty("role").GetString());
        Assert.False(rows[0].GetProperty("suspended").GetBoolean());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Receipts_AreParsedIntoExpenseFields()
    {
        var world = await factory.SeedMobileWorldAsync("mob-receipt");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var ok = await member.SendJsonAsync(HttpMethod.Post, MobileTestSupport.Root + "/receipts/parse", new { text = "Migros Lugano\nCHE-123.456.789 MWST\nQuittung 12.03.26\nTotal CHF 45.90\nMWST 8.1% 3.44" });
        using var missing = await member.SendJsonAsync(HttpMethod.Post, MobileTestSupport.Root + "/receipts/parse", new { });
        using var wrongType = await member.SendJsonAsync(HttpMethod.Post, MobileTestSupport.Root + "/receipts/parse", new { text = 12 });
        using var tooLong = await member.SendJsonAsync(HttpMethod.Post, MobileTestSupport.Root + "/receipts/parse", new { text = new string('x', 10001) });

        var data = await DataOf(ok);
        Assert.Equal("Migros Lugano", data.GetProperty("vendor").GetString());
        Assert.Equal("2026-03-12", data.GetProperty("date").GetString());
        Assert.Equal(45.90m, data.GetProperty("total").GetDecimal());
        Assert.Equal("CHF", data.GetProperty("currency").GetString());
        Assert.Equal(3.44m, data.GetProperty("vat_amount").GetDecimal());
        Assert.Equal(1m, data.GetProperty("confidence").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
    }

    private static string Iso(DateTime value) => value.ToString("O", CultureInfo.InvariantCulture);

    private static Guid IdOf(JsonElement data) => data.GetProperty("id").GetGuid();

    private static async Task<JsonElement> DataOf(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("data").Clone();

    private static async Task<Guid> CreateSiteAsync(HttpClient owner, string name = "Plant", bool active = true)
    {
        using var response = await owner.SendJsonAsync(HttpMethod.Post, Sites, new { name, latitude = 46.01, longitude = 8.96, is_active = active });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return IdOf(await DataOf(response));
    }
}
