// <copyright file="GovernanceSodAndDashboardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Segregation of duties and the governance dashboard over HTTP.</summary>
/// <param name="factory">The application factory.</param>
public sealed class GovernanceSodAndDashboardTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Sod = "/api/v1/governance/sod";
    private const string Rules = Sod + "/rules";
    private const string Exceptions = Sod + "/exceptions";
    private const string Documents = Sod + "/document-rules";
    private const string Dashboard = "/api/v1/governance/dashboard";

    /// <summary>Rules are adopted once, keep their code and are private to the company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Rules_AreAdoptedOnceAndKeepTheirCode()
    {
        var world = await factory.SeedCatalogWorldAsync("GovSodRules");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "sod-member", TenantRoles.Member);
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "sod-foreign", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        using var anonymous = factory.CreateClient();
        var body = new { code = "X-1", title = "Pay and buy", duties_a = new[] { "treasury.write" }, duties_b = new[] { "procurement.write" } };

        using var seeded = await owner.PostJsonAsync(Rules + "/seed-defaults", new { });
        using var again = await owner.PostJsonAsync(Rules + "/seed-defaults", new { });
        using var created = await owner.PostIdempotentAsync(Rules, body, "gov-sod-rule-0001");
        var path = $"{Rules}/{(await created.DataAsync(HttpStatusCode.Created)).Id()}";
        using var taken = await owner.PostJsonAsync(Rules, body);
        using var invalid = await owner.PostJsonAsync(Rules, new { code = "bad code", title = "T", duties_a = Array.Empty<string>() });
        using var recoded = await owner.PutJsonAsync(path, new { code = "X-2" });
        using var updated = await owner.PutJsonAsync(path, new { severity = "block", is_active = false });
        using var inactive = await owner.GetAtAsync(Rules + "?is_active=0");
        using var forbidden = await member.GetAtAsync(Rules);
        using var hidden = await foreign.PutJsonAsync(path, new { title = "No" });
        using var unauthenticated = await anonymous.GetAsync(new Uri(Rules, UriKind.Relative));
        using var deleted = await owner.DeleteAsync(new Uri(path, UriKind.Relative));
        using var reused = await owner.PostJsonAsync(Rules, body);
        using var gone = await owner.PutJsonAsync(path, new { title = "No" });

        Assert.Equal(5, (await seeded.DataAsync()).GetProperty("created").GetInt32());
        Assert.Equal(5, (await again.DataAsync()).GetProperty("skipped").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, recoded.StatusCode);
        Assert.Equal("block", (await updated.DataAsync()).GetProperty("severity").GetString());
        Assert.Equal(1, (await inactive.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>A scan opens violations, an exception of somebody else covers them until it is revoked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Violations_FollowTheExceptions()
    {
        var world = await factory.SeedCatalogWorldAsync("GovSodScan");
        var (memberId, _) = await factory.AddMemberAsync(world.Tenant, "sod-conflicted", TenantRoles.Member, "test.pay", "test.buy");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        // The header declares the caller, which leaves the "user_id" query parameter free for the list filters
        owner.DefaultRequestHeaders.Add("X-User-Id", world.Owner.ToString());
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        using var created = await owner.PostJsonAsync(Rules, new { code = "T-1", title = "Pay and buy", severity = "block", duties_a = new[] { "test.pay" }, duties_b = new[] { "test.buy" } });
        var ruleId = (await created.DataAsync(HttpStatusCode.Created)).Id();
        var mine = Sod + "/violations?rule_id=" + ruleId;

        using var check = await owner.PostJsonAsync(Sod + "/check", new { role = "member", permissions = new[] { "test.pay", "test.buy" } });
        using var exempt = await owner.PostJsonAsync(Sod + "/check", new { role = "owner", permissions = new[] { "test.pay", "test.buy" } });
        using var noRole = await owner.PostJsonAsync(Sod + "/check", new { });
        using var scanned = await owner.PostJsonAsync(Sod + "/scan", new { });
        using var open = await owner.GetAtAsync(mine + "&status=open&user_id=" + memberId);
        var grant = new { rule_id = ruleId, user_id = memberId, justification = "Small company, reviewed monthly.", expires_at = today.AddDays(90) };
        using var self = await owner.PostJsonAsync(Exceptions, new { rule_id = ruleId, user_id = world.Owner, grant.justification, grant.expires_at });
        using var tooLong = await owner.PostJsonAsync(Exceptions, new { rule_id = ruleId, user_id = memberId, grant.justification, expires_at = today.AddYears(2) });
        using var unknownRule = await owner.PostJsonAsync(Exceptions, new { rule_id = Guid.NewGuid(), user_id = memberId, grant.justification, grant.expires_at });
        using var granted = await owner.PostIdempotentAsync(Exceptions, grant, "gov-sod-exception-0001");
        var exception = await granted.DataAsync(HttpStatusCode.Created);
        using var covered = await owner.PostJsonAsync(Sod + "/check?user_id=" + memberId, new { role = "member", permissions = new[] { "test.pay", "test.buy" } });
        using var rescanned = await owner.PostJsonAsync(Sod + "/scan", new { });
        using var excepted = await owner.GetAtAsync(mine + "&status=excepted");
        using var active = await owner.GetAtAsync(Exceptions + "?active=1&user_id=" + memberId);
        using var revoked = await owner.PostJsonAsync($"{Exceptions}/{exception.Id()}/revoke", new { });
        using var twice = await owner.PostJsonAsync($"{Exceptions}/{exception.Id()}/revoke", new { });
        using var unknown = await owner.PostJsonAsync($"{Exceptions}/{Guid.NewGuid()}/revoke", new { });
        using var reopening = await owner.PostJsonAsync(Sod + "/scan", new { });
        using var reopened = await owner.GetAtAsync(mine + "&status=open");

        Assert.True((await check.DataAsync()).GetProperty("blocked").GetBoolean());
        Assert.False((await exempt.DataAsync()).GetProperty("blocked").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noRole.StatusCode);
        Assert.Equal(HttpStatusCode.OK, scanned.StatusCode);
        Assert.Equal(1, (await open.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, self.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownRule.StatusCode);
        Assert.Equal("active", exception.GetProperty("status").GetString());
        Assert.False((await covered.DataAsync()).GetProperty("blocked").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, rescanned.StatusCode);
        Assert.Equal(1, (await excepted.DataAsync()).GetArrayLength());
        Assert.Equal(1, (await active.DataAsync()).GetArrayLength());
        Assert.Equal("revoked", (await revoked.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, reopening.StatusCode);
        Assert.Equal(1, (await reopened.DataAsync()).GetArrayLength());
    }

    /// <summary>Document rules are set per kind of document and the dashboard counts the records of the company only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DocumentRulesAndDashboard_AreScopedToTheCompany()
    {
        var world = await factory.SeedCatalogWorldAsync("GovSodDocuments");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "sod-reader", TenantRoles.Member);
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "sod-other", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);

        using var risk = await owner.PostJsonAsync("/api/v1/governance/risks", new { title = "Fraud", category = "financial", likelihood = 4, impact = 5 });
        using var saved = await owner.PutJsonAsync(Documents + "/payroll_run", new { severity = "warn", is_active = true });
        using var changed = await owner.PutJsonAsync(Documents + "/payroll_run", new { severity = "block", is_active = false });
        using var invalid = await owner.PutJsonAsync(Documents + "/journal", new { severity = "none" });
        using var unknown = await owner.PutJsonAsync(Documents + "/invoice", new { severity = "warn", is_active = true });
        using var forbidden = await member.PutJsonAsync(Documents + "/journal", new { severity = "warn", is_active = true });
        using var listed = await owner.GetAtAsync(Documents);
        using var foreignListed = await foreign.GetAtAsync(Documents);
        using var dashboard = await member.GetAtAsync(Dashboard + "?basis=inherent");
        using var empty = await foreign.GetAtAsync(Dashboard);

        Assert.Equal(HttpStatusCode.Created, risk.StatusCode);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal("block", (await changed.DataAsync()).GetProperty("severity").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(4, (await listed.DataAsync()).GetArrayLength());
        Assert.All((await foreignListed.DataAsync()).EnumerateArray(), r => Assert.False(r.GetProperty("configured").GetBoolean()));
        var figures = await dashboard.DataAsync();
        Assert.Equal("inherent", figures.GetProperty("basis").GetString());
        Assert.Equal(1, figures.GetProperty("risks").GetProperty("total").GetInt32());
        Assert.Equal(25, figures.GetProperty("risks").GetProperty("heatmap").GetArrayLength());
        Assert.Equal(0, figures.GetProperty("actions").GetProperty("due_next_30_days").GetInt32());
        Assert.Equal(0, (await empty.DataAsync()).GetProperty("risks").GetProperty("total").GetInt32());
    }
}
