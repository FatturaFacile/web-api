// <copyright file="AuditLedgerReadEndpointTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AuditLedgerReadEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AuditLedgerTestSupport.Root;

    [Fact]
    public async Task EveryEndpoint_RequiresAuthentication()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        foreach (var path in new[] { Root, Root + "/integrity", Root + "/archive", AuditLedgerTestSupport.History + "/Invoice/inv-1", Root + "/exports/" + Guid.NewGuid(), Root + "/exports/" + Guid.NewGuid() + "/download" })
        {
            using var response = await anonymous.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        foreach (var path in new[] { Root + "/integrity/verify", Root + "/exports" })
        {
            using var response = await anonymous.PostAsJsonAsync(path, new { });
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        using var mutation = await anonymous.PutAsJsonAsync(Root + "/" + Guid.NewGuid(), new { });
        Assert.Equal(HttpStatusCode.Unauthorized, mutation.StatusCode);
    }

    [Fact]
    public async Task Search_ListsTheEntriesOfTheCompanyNewestFirst()
    {
        var world = await factory.SeedAuditWorldAsync("Search");
        await factory.SeedAuditEntriesAsync(world.Tenant, 3);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.ReadJsonAsync();
        var rows = body.GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal([3, 2, 1], rows.Select(r => r.GetProperty("sequence").GetInt32()));
        Assert.Equal("UPDATED", rows[0].GetProperty("action").GetString());
        Assert.Equal("crud", rows[0].GetProperty("category").GetString());
        Assert.Equal("INVOICING", rows[0].GetProperty("module").GetString());
        Assert.Equal(world.Tenant, rows[0].GetProperty("tenant_id").GetGuid());
        Assert.Equal(2, rows[0].GetProperty("hash_version").GetInt32());
        Assert.Equal(64, rows[0].GetProperty("hash").GetString()!.Length);
        Assert.Equal(rows[1].GetProperty("hash").GetString(), rows[0].GetProperty("previous_hash").GetString());
        Assert.Equal("draft", rows[0].GetProperty("changes").GetProperty("new").GetProperty("status").GetString());
        Assert.Equal("api", rows[0].GetProperty("context").GetProperty("channel").GetString());
        Assert.Equal(50, body.GetProperty("meta").GetProperty("limit").GetInt32());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("meta").GetProperty("next_cursor").ValueKind);
    }

    [Fact]
    public async Task Search_PagesWithACursorAndFilters()
    {
        var world = await factory.SeedAuditWorldAsync("Paging");
        await factory.SeedAuditEntriesAsync(world.Tenant, 5);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await client.GetAtAsync(Root + "?limit=2");
        var cursor = (await first.ReadJsonAsync()).GetProperty("meta").GetProperty("next_cursor").GetString();
        using var second = await client.GetAtAsync(Root + "?limit=2&cursor=" + Uri.EscapeDataString(cursor!));
        using var created = await client.GetAtAsync(Root + "?action=created");
        using var nothing = await client.GetAtAsync(Root + "?resource_type=Contact&channel=api&category=crud&ip=203.0.113.9");
        using var window = await client.GetAtAsync(Root + "?from=2020-01-01&to=2020-12-31");

        Assert.Equal([5, 4], (await DataAsync(first)).Select(r => r.GetProperty("sequence").GetInt32()));
        Assert.Equal([3, 2], (await DataAsync(second)).Select(r => r.GetProperty("sequence").GetInt32()));
        Assert.Single(await DataAsync(created));
        Assert.Empty(await DataAsync(nothing));
        Assert.Empty(await DataAsync(window));
    }

    [Theory]
    [InlineData("limit=0")]
    [InlineData("limit=201")]
    [InlineData("from=09/12/2026")]
    [InlineData("from=2026-02-01&to=2026-01-01")]
    [InlineData("from=2025-01-01&to=2026-06-01")]
    [InlineData("company_id=nope")]
    [InlineData("channel=fax")]
    [InlineData("category=other")]
    [InlineData("ip=999.0.0.1")]
    public async Task Search_RefusesInvalidParameters(string query)
    {
        var world = await factory.SeedAuditWorldAsync("Invalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Root + "?" + query);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).TryGetProperty("errors", out _));
    }

    [Fact]
    public async Task Search_IsIsolatedPerCompanyAndRestrictedToAuditors()
    {
        var world = await factory.SeedAuditWorldAsync("Isolation");
        await factory.SeedAuditEntriesAsync(world.Tenant, 2);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        using var auditor = await factory.CreateBearerClientAsync(world.AuditorEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var foreignList = await foreign.GetAtAsync(Root);
        using var auditorList = await auditor.GetAtAsync(Root);
        using var memberList = await member.GetAtAsync(Root);

        Assert.Empty(await DataAsync(foreignList));
        Assert.Equal(2, (await DataAsync(auditorList)).Length);
        Assert.Equal(HttpStatusCode.Forbidden, memberList.StatusCode);
    }

    [Fact]
    public async Task History_ListsTheChangesOfOneRecord()
    {
        var world = await factory.SeedAuditWorldAsync("History");
        await factory.SeedAuditEntriesAsync(world.Tenant, 2, "Invoice", "inv-1");
        await factory.SeedAuditEntriesAsync(world.Tenant, 1, "Invoice", "inv-2");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var response = await client.GetAtAsync(AuditLedgerTestSupport.History + "/invoice/inv-1");
        using var memberResponse = await member.GetAtAsync(AuditLedgerTestSupport.History + "/Invoice/inv-1");
        using var empty = await client.GetAtAsync(AuditLedgerTestSupport.History + "/Contact/none");

        var rows = await DataAsync(response);
        Assert.Equal(2, rows.Length);
        Assert.Equal("UPDATED", rows[0].GetProperty("action").GetString());
        Assert.Equal("api", rows[0].GetProperty("channel").GetString());
        Assert.Equal(["total", "status"], rows[0].GetProperty("changed_fields").EnumerateArray().Select(f => f.GetString()));
        Assert.True(rows[0].TryGetProperty("changes", out _));
        Assert.Equal(HttpStatusCode.OK, memberResponse.StatusCode);
        Assert.Empty(await DataAsync(empty));
    }

    [Fact]
    public async Task History_IsRefusedForUnknownTypesAndUnreadableModulesAndOtherCompanies()
    {
        var world = await factory.SeedAuditWorldAsync("HistoryDenied");
        await factory.SeedAuditEntriesAsync(world.Tenant, 1, "Invoice", "inv-1");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);

        using var unknown = await owner.GetAtAsync(AuditLedgerTestSupport.History + "/Spaceship/1");
        using var users = await member.GetAtAsync(AuditLedgerTestSupport.History + "/User/" + Guid.NewGuid());
        using var otherCompany = await foreign.GetAtAsync(AuditLedgerTestSupport.History + "/Invoice/inv-1");

        Assert.Equal(HttpStatusCode.Forbidden, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, users.StatusCode);
        Assert.Equal("audit_history_forbidden", (await users.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, otherCompany.StatusCode);
        Assert.Empty(await DataAsync(otherCompany));
    }

    [Fact]
    public async Task Integrity_IsNeverVerifiedThenValidThenBroken()
    {
        var world = await factory.SeedAuditWorldAsync("Integrity");
        await factory.SeedAuditEntriesAsync(world.Tenant, 3);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var before = await owner.GetAtAsync(Root + "/integrity");
        using var verified = await owner.PostAsJsonAsync(Root + "/integrity/verify", new { });
        using var after = await owner.GetAtAsync(Root + "/integrity");
        await factory.TamperWithAuditEntryAsync(world.Tenant, 2);
        using var broken = await owner.PostAsJsonAsync(Root + "/integrity/verify", new { });
        using var final = await owner.GetAtAsync(Root + "/integrity");

        var initial = (await before.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("never_verified", initial.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, initial.GetProperty("last_run").ValueKind);
        Assert.Equal(JsonValueKind.Number, initial.GetProperty("tail").GetProperty("sequence").ValueKind);
        Assert.Equal(HttpStatusCode.Accepted, verified.StatusCode);
        var run = (await verified.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("completed", run.GetProperty("status").GetString());
        Assert.Equal("valid", run.GetProperty("outcome").GetString());
        Assert.Equal(3, run.GetProperty("verified_entries").GetInt32());
        Assert.Equal("manual", run.GetProperty("trigger").GetString());
        var status = (await after.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("valid", status.GetProperty("status").GetString());
        Assert.Equal(4, status.GetProperty("tail").GetProperty("sequence").GetInt32());
        Assert.Equal("valid", status.GetProperty("last_run").GetProperty("outcome").GetString());
        Assert.Equal(HttpStatusCode.Accepted, broken.StatusCode);
        var brokenRun = (await broken.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("broken_at", brokenRun.GetProperty("outcome").GetString());
        Assert.Equal(2, brokenRun.GetProperty("broken_at_sequence").GetInt32());
        Assert.Equal("broken_at", (await final.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Verify_NeedsTheVerifyPermissionAndRefusesAConcurrentRun()
    {
        var world = await factory.SeedAuditWorldAsync("Verify");
        using var auditor = await factory.CreateBearerClientAsync(world.AuditorEmail);
        using var verifier = await factory.CreateBearerClientAsync(world.VerifierEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var denied = await auditor.PostAsJsonAsync(Root + "/integrity/verify", new { });
        using var memberDenied = await member.PostAsJsonAsync(Root + "/integrity/verify", new { });
        using var allowed = await verifier.PostAsJsonAsync(Root + "/integrity/verify", new { });
        await factory.AddRunningAuditRunAsync(world.Tenant);
        using var conflict = await verifier.PostAsJsonAsync(Root + "/integrity/verify", new { });
        using var running = await verifier.GetAtAsync(Root + "/integrity");

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberDenied.StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, allowed.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);
        Assert.Equal("audit_verification_running", (await conflict.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("running", (await running.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Integrity_IsClosedToMembersWithoutThePermission()
    {
        var world = await factory.SeedAuditWorldAsync("IntegrityDenied");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var response = await member.GetAtAsync(Root + "/integrity");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Archive_ListsTheRestoresAndTheirEntries()
    {
        var world = await factory.SeedAuditWorldAsync("Archive");
        await factory.SeedAuditEntriesAsync(world.Tenant, 3);
        var restore = await factory.ArchiveAuditEntriesAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);

        using var list = await client.GetAtAsync(Root + "/archive");
        using var entries = await client.GetAtAsync(Root + $"/archive?restore_id={restore}&limit=2&verify=1");
        using var next = await client.GetAtAsync(Root + $"/archive?restore_id={restore}&limit=2&cursor=2");
        using var foreignList = await foreign.GetAtAsync(Root + "/archive");
        using var foreignEntries = await foreign.GetAtAsync(Root + $"/archive?restore_id={restore}");

        var restores = await DataAsync(list);
        Assert.Equal(restore, Assert.Single(restores).GetProperty("restore_id").GetGuid());
        Assert.Equal(3, restores[0].GetProperty("entries").GetInt32());
        var page = await entries.ReadJsonAsync();
        Assert.Equal([1, 2], page.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("sequence").GetInt32()));
        Assert.Equal("2", page.GetProperty("meta").GetProperty("next_cursor").GetString());
        Assert.Equal(restore, page.GetProperty("meta").GetProperty("restore_id").GetGuid());
        Assert.Equal("valid", page.GetProperty("meta").GetProperty("verification").GetProperty("outcome").GetString());
        Assert.Equal([3], (await DataAsync(next)).Select(r => r.GetProperty("sequence").GetInt32()));
        Assert.Empty(await DataAsync(foreignList));
        Assert.Empty(await DataAsync(foreignEntries));
    }

    [Theory]
    [InlineData("restore_id=nope")]
    [InlineData("cursor=12a")]
    [InlineData("limit=501")]
    [InlineData("verify=maybe")]
    public async Task Archive_RefusesInvalidParametersAndMembersWithoutThePermission(string query)
    {
        var world = await factory.SeedAuditWorldAsync("ArchiveInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var invalid = await owner.GetAtAsync(Root + "/archive?" + query);
        using var denied = await member.GetAtAsync(Root + "/archive");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    private static async Task<JsonElement[]> DataAsync(HttpResponseMessage response)
    {
        var body = await response.ReadJsonAsync();
        return [.. body.GetProperty("data").EnumerateArray()];
    }
}
