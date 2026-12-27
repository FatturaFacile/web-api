// <copyright file="ContractAuthoringTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The contract authoring endpoints: the clause library with its versions, states and fallbacks, the review comments and the
/// negotiation rounds, access and tenant isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ContractAuthoringTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Clauses = "/api/v1/contract-authoring/clauses";
    private const string Authoring = "/api/v1/contract-authoring";

    [Fact]
    public async Task Clause_IsCreatedWithItsFirstVersion_AndShownWithTheDetail()
    {
        var world = await factory.SeedInvoicingWorldAsync("CaClause");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Clauses, Clause("LIAB-1"));
        var clause = await created.ReportDataAsync();
        using var shown = await client.GetAtAsync($"{Clauses}/{clause.Id()}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("LIAB-1", "draft", 1, "First wording"), (clause.GetProperty("code").GetString(), clause.GetProperty("status").GetString(), clause.GetProperty("current_version_no").GetInt32(), clause.GetProperty("current_body").GetString()));
        var detail = await shown.ReportDataAsync();
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(1, detail.GetProperty("versions").GetArrayLength());
        Assert.Equal(0, detail.GetProperty("fallbacks").GetArrayLength());
        Assert.Equal("initial", detail.GetProperty("versions")[0].GetProperty("change_note").GetString());
    }

    [Fact]
    public async Task Clause_ValidatesTheForm_AndTheUniqueCode()
    {
        var world = await factory.SeedInvoicingWorldAsync("CaClauseBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync(Clauses, Clause("DUP"));

        using var duplicate = await client.PostAsJsonAsync(Clauses, Clause("DUP"));
        using var empty = await client.PostAsJsonAsync(Clauses, new { });
        using var unknown = await client.GetAtAsync($"{Clauses}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        (await duplicate.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("code", "title", "body");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Clause_UpdateChangesTheDescriptiveFields_AndTheWordingChangesThroughVersions()
    {
        var world = await factory.SeedInvoicingWorldAsync("CaUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var clause = await client.CreateAsync(Clauses, Clause("UPD"));
        var route = $"{Clauses}/{clause.Id()}";

        using var renamed = await client.PutAsJsonAsync(route, new { title = "Renamed" });
        using var cleared = await client.PutAsJsonAsync(route, new { category = (string?)null });
        using var recoded = await client.PutAsJsonAsync(route, new { code = "UPD-2", category = "Other" });
        using var emptyTitle = await client.PutAsJsonAsync(route, new { title = (string?)null, code = new string('c', 61) });
        using var unknown = await client.PutAsJsonAsync($"{Clauses}/{Guid.NewGuid()}", new { title = "x" });
        using var second = await client.PostAsJsonAsync(route + "/versions", new { body = "Second wording", change_note = "tightened" });
        using var third = await client.PostAsJsonAsync(route + "/versions", new { body = "Third wording" });
        using var noBody = await client.PostAsJsonAsync(route + "/versions", new { });
        using var missing = await client.PostAsJsonAsync($"{Clauses}/{Guid.NewGuid()}/versions", new { body = "x" });

        Assert.Equal("Renamed", (await renamed.ReportDataAsync()).GetProperty("title").GetString());
        Assert.Equal(JsonValueKind.Null, (await cleared.ReportDataAsync()).GetProperty("category").ValueKind);
        var changed = await recoded.ReportDataAsync();
        Assert.Equal(("UPD-2", "Other", "Renamed"), (changed.GetProperty("code").GetString(), changed.GetProperty("category").GetString(), changed.GetProperty("title").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyTitle.StatusCode);
        (await emptyTitle.ReadJsonAsync()).AssertErrors("title", "code");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(2, (await second.ReportDataAsync()).GetProperty("current_version_no").GetInt32());
        var latest = await third.ReportDataAsync();
        Assert.Equal((3, "Third wording", 3), (latest.GetProperty("current_version_no").GetInt32(), latest.GetProperty("current_body").GetString(), latest.GetProperty("versions").GetArrayLength()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBody.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Clause_StatusFollowsTheLegacyRules()
    {
        var world = await factory.SeedInvoicingWorldAsync("CaStatus");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var clause = await client.CreateAsync(Clauses, Clause("STAT"));
        var route = $"{Clauses}/{clause.Id()}";

        using var invalid = await client.PostAsJsonAsync(route + "/status", new { status = "published" });
        using var missing = await client.PostAsJsonAsync(route + "/status", new { });
        using var approved = await client.PostAsJsonAsync(route + "/status", new { status = "approved" });
        using var retired = await client.PostAsJsonAsync(route + "/status", new { status = "retired" });
        using var reused = await client.PostAsJsonAsync(route + "/status", new { status = "draft" });
        using var retiredAgain = await client.PostAsJsonAsync(route + "/status", new { status = "retired" });
        using var noVersions = await client.PostAsJsonAsync(route + "/versions", new { body = "late" });
        using var unknown = await client.PostAsJsonAsync($"{Clauses}/{Guid.NewGuid()}/status", new { status = "approved" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal("approved", (await approved.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal("retired", (await retired.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
        Assert.Equal(HttpStatusCode.OK, retiredAgain.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noVersions.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Clause_FallbacksAreRanked_AndCanBeRemoved()
    {
        var world = await factory.SeedInvoicingWorldAsync("CaFallback");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var clause = await client.CreateAsync(Clauses, Clause("FALL"));
        var route = $"{Clauses}/{clause.Id()}/fallbacks";

        using var first = await client.PostAsJsonAsync(route, new { title = "Soft", body = "Softer wording" });
        using var second = await client.PostAsJsonAsync(route, new { title = "Softest", body = "Softest wording", requires_approval = true });
        using var tenth = await client.PostAsJsonAsync(route, new { title = "Tenth", body = "Tenth wording", rank = 10 });
        using var taken = await client.PostAsJsonAsync(route, new { title = "Again", body = "x", rank = 10 });
        using var invalid = await client.PostAsJsonAsync(route, new { rank = 51 });
        using var unknownClause = await client.PostAsJsonAsync($"{Clauses}/{Guid.NewGuid()}/fallbacks", new { title = "t", body = "b" });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        var ranks = (await tenth.ReportDataAsync()).GetProperty("fallbacks").EnumerateArray().ToList();
        Assert.Equal("1,2,10", string.Join(',', ranks.Select(f => f.GetProperty("rank").GetInt32())));
        Assert.Equal("False,True,False", string.Join(',', ranks.Select(f => f.GetProperty("requires_approval").GetBoolean())));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("title", "body", "rank");
        Assert.Equal(HttpStatusCode.NotFound, unknownClause.StatusCode);

        var fallbackId = ranks[0].Id();
        using var removed = await client.DeleteAtAsync($"{route}/{fallbackId}");
        using var removedAgain = await client.DeleteAtAsync($"{route}/{fallbackId}");
        using var wrongClause = await client.DeleteAtAsync($"{Clauses}/{Guid.NewGuid()}/fallbacks/{ranks[1].Id()}");
        using var detail = await client.GetAtAsync($"{Clauses}/{clause.Id()}");
        using var reused = await client.PostAsJsonAsync(route, new { title = "Rank one again", body = "x", rank = 1 });

        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, removedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, wrongClause.StatusCode);
        Assert.Equal(2, (await detail.ReportDataAsync()).GetProperty("fallbacks").GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, reused.StatusCode);
    }

    [Fact]
    public async Task Clauses_AreListedAndFiltered_ButNeverAcrossTenants()
    {
        var world = await factory.SeedInvoicingWorldAsync("CaList");
        var other = await factory.SeedInvoicingWorldAsync("CaListOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var mine = await client.CreateAsync(Clauses, Clause("ALPHA", category: "Risk"));
        var approved = await client.CreateAsync(Clauses, Clause("BETA", category: "Pay"));
        _ = await client.PostAsJsonAsync($"{Clauses}/{approved.Id()}/status", new { status = "approved" });
        var foreign = await stranger.CreateAsync(Clauses, Clause("FOREIGN"));

        using var all = await client.GetAtAsync(Clauses);
        using var byStatus = await client.GetAtAsync(Clauses + "?status=approved");
        using var byCategory = await client.GetAtAsync(Clauses + "?category=Risk");
        using var search = await client.GetAtAsync(Clauses + "?q=alp");
        using var paged = await client.GetAtAsync(Clauses + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(Clauses + "?grid_values=status");
        using var show = await stranger.GetAtAsync($"{Clauses}/{mine.Id()}");
        using var update = await stranger.PutAsJsonAsync($"{Clauses}/{mine.Id()}", new { title = "Hijack" });
        using var version = await stranger.PostAsJsonAsync($"{Clauses}/{mine.Id()}/versions", new { body = "x" });
        using var status = await stranger.PostAsJsonAsync($"{Clauses}/{mine.Id()}/status", new { status = "retired" });
        using var fallback = await stranger.PostAsJsonAsync($"{Clauses}/{mine.Id()}/fallbacks", new { title = "t", body = "b" });

        var rows = (await all.ReportDataAsync()).EnumerateArray().Select(r => r.Id()).ToList();
        Assert.Equal(new[] { mine.Id(), approved.Id() }, rows);
        Assert.DoesNotContain(foreign.Id(), rows);
        Assert.Equal(approved.Id(), Assert.Single((await byStatus.ReportDataAsync()).EnumerateArray()).Id());
        Assert.Equal(mine.Id(), Assert.Single((await byCategory.ReportDataAsync()).EnumerateArray()).Id());
        Assert.Equal(mine.Id(), Assert.Single((await search.ReportDataAsync()).EnumerateArray()).Id());
        Assert.Equal(1, (await paged.ReadJsonAsync()).GetProperty("meta").GetProperty("per_page").GetInt32());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, version.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, status.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, fallback.StatusCode);
    }

    [Fact]
    public async Task Clause_CreateWithAnIdempotencyKey_CreatesOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("CaIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "ca-" + Guid.NewGuid().ToString("N");
        var body = Clause("IDEM");

        using var first = await client.PostIdempotentAsync(Clauses, body, key);
        using var replay = await client.PostIdempotentAsync(Clauses, body, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal((await first.ReportDataAsync()).Id(), (await replay.ReportDataAsync()).Id());
    }

    [Fact]
    public async Task Comment_IsResolvedOnce_AndOnlyInItsOwnCompany()
    {
        var world = await factory.SeedInvoicingWorldAsync("CaComment");
        var other = await factory.SeedInvoicingWorldAsync("CaCommentOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var comment = await SeedCommentAsync(world.Tenant);

        using var foreign = await stranger.PostAsJsonAsync($"{Authoring}/contract-comments/{comment}/resolve", new { });
        using var resolved = await client.PostAsJsonAsync($"{Authoring}/contract-comments/{comment}/resolve", new { });
        using var again = await client.PostAsJsonAsync($"{Authoring}/contract-comments/{comment}/resolve", new { });
        using var unknown = await client.PostAsJsonAsync($"{Authoring}/contract-comments/{Guid.NewGuid()}/resolve", new { });

        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.OK, resolved.StatusCode);
        var data = await resolved.ReportDataAsync();
        Assert.Equal("resolved", data.GetProperty("status").GetString());
        Assert.Equal(world.Owner.ToString(), data.GetProperty("resolved_by").GetString(), ignoreCase: true);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("resolved_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Rounds_OpenOneAtATime_ForASupplierContract()
    {
        var world = await factory.SeedInvoicingWorldAsync("CaRounds");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var supplier = await factory.AddSupplierAsync(world.Tenant, "CA-SUP");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, "CA-1");
        var route = $"{Authoring}/contracts/supplier/{contract}/rounds";

        using var empty = await client.GetAtAsync(route);
        using var opened = await client.PostAsJsonAsync(route, new { summary = "Kick-off" });
        using var secondWhileOpen = await client.PostAsJsonAsync(route, new { });
        using var tooLong = await client.PostAsJsonAsync(route, new { summary = new string('s', 2001) });
        using var listed = await client.GetAtAsync(route);

        Assert.Equal(0, (await empty.ReportDataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, opened.StatusCode);
        var round = await opened.ReportDataAsync();
        Assert.Equal((1, "open", "supplier", "Kick-off"), (round.GetProperty("round_no").GetInt32(), round.GetProperty("status").GetString(), round.GetProperty("contract_kind").GetString(), round.GetProperty("summary").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, secondWhileOpen.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(round.Id(), Assert.Single((await listed.ReportDataAsync()).EnumerateArray()).Id());

        await CloseRoundAsync(Guid.Parse(round.Id()));
        using var next = await client.PostAsJsonAsync(route, new { });
        using var after = await client.GetAtAsync(route);

        Assert.Equal(2, (await next.ReportDataAsync()).GetProperty("round_no").GetInt32());
        Assert.Equal("2,1", string.Join(',', (await after.ReportDataAsync()).EnumerateArray().Select(r => r.GetProperty("round_no").GetInt32())));
    }

    [Fact]
    public async Task Rounds_NeedAnExistingContractOfAKnownKind_InTheSameCompany()
    {
        var world = await factory.SeedInvoicingWorldAsync("CaRoundsBad");
        var other = await factory.SeedInvoicingWorldAsync("CaRoundsOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var supplier = await factory.AddSupplierAsync(world.Tenant, "CA-SUP2");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, "CA-2");

        using var unknownSupplier = await client.GetAtAsync($"{Authoring}/contracts/supplier/{Guid.NewGuid()}/rounds");
        using var customer = await client.PostAsJsonAsync($"{Authoring}/contracts/customer/{Guid.NewGuid()}/rounds", new { });
        using var unknownKind = await client.GetAtAsync($"{Authoring}/contracts/partner/{contract}/rounds");
        using var foreignList = await stranger.GetAtAsync($"{Authoring}/contracts/supplier/{contract}/rounds");
        using var foreignOpen = await stranger.PostAsJsonAsync($"{Authoring}/contracts/supplier/{contract}/rounds", new { });

        Assert.Equal(HttpStatusCode.NotFound, unknownSupplier.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, customer.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownKind.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignOpen.StatusCode);
    }

    [Fact]
    public async Task Access_NeedsTheContractsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("CaAccess");
        var (_, adminEmail) = await factory.AddMemberAsync(world.Tenant, "CaAdmin", TenantRoles.Admin);
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "CaMember", TenantRoles.Member);
        using var admin = await factory.CreateBearerClientAsync(adminEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var adminCreates = await admin.PostAsJsonAsync(Clauses, Clause("ADM"));
        using var memberRead = await member.GetAtAsync(Clauses);
        using var memberWrite = await member.PostAsJsonAsync(Clauses, Clause("MEM"));
        using var readerRead = await reader.GetAtAsync(Clauses);
        using var readerRounds = await reader.GetAtAsync($"{Authoring}/contracts/supplier/{Guid.NewGuid()}/rounds");
        using var readerResolve = await reader.PostAsJsonAsync($"{Authoring}/contract-comments/{Guid.NewGuid()}/resolve", new { });
        using var unauthenticated = await anonymous.GetAtAsync(Clauses);

        Assert.Equal(HttpStatusCode.Created, adminCreates.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRounds.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerResolve.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    private static object Clause(string code, string? category = "Risk") => new
    {
        code,
        title = "Clause " + code,
        category,
        body = "First wording",
        change_note = "initial",
    };

    private Task<Guid> SeedCommentAsync(Guid tenantId) => factory.InGlobalScopeAsync(async ctx =>
    {
        var version = new ContractDocumentVersion(ContractKinds.Supplier, Guid.NewGuid(), 1, "Body", ContractDocumentVersion.EditSource, new string('a', 64));
        version.AssignTenant(tenantId);
        var comment = new ContractComment(version.Id, null, 2, "Please reword");
        comment.AssignTenant(tenantId);
        ctx.Set<ContractDocumentVersion>().Add(version);
        ctx.Set<ContractComment>().Add(comment);
        await ctx.SaveChangesAsync();
        return comment.Id;
    });

    private Task CloseRoundAsync(Guid roundId) => factory.InGlobalScopeAsync(async ctx =>
    {
        var round = await ctx.Set<ContractNegotiationRound>().IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == roundId);
        round!.Close(ContractRoundOutcomes.Agreed, null, DateTime.UtcNow);
        await ctx.SaveChangesAsync();
        return true;
    });
}
