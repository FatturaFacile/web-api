// <copyright file="ContractRedliningTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The redlining endpoints of the contract authoring: the versions of a contract text with the template assembly and the
/// comparison, the review comments, the closing of negotiation rounds, access and tenant isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ContractRedliningTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Authoring = "/api/v1/contract-authoring";

    [Fact]
    public async Task Versions_AreNumbered_ListedNewestFirst_AndShownWithTheirBody()
    {
        var (world, contract) = await SeedContractAsync("RlList");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var route = VersionsRoute(contract);

        using var empty = await client.GetAtAsync(route);
        using var first = await client.PostAsJsonAsync(route, new { body = "Line one\nLine two", notes = "first draft" });
        using var second = await client.PostAsJsonAsync(route, new { body = "Line one\nLine 2", source = "counterparty" });
        using var listed = await client.GetAtAsync(route);

        Assert.Equal(0, (await empty.ReportDataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var one = await first.ReportDataAsync();
        Assert.Equal((1, "edit", "first draft", "supplier"), (one.GetProperty("version_no").GetInt32(), one.GetProperty("source").GetString(), one.GetProperty("notes").GetString(), one.GetProperty("contract_kind").GetString()));
        Assert.Equal(64, one.GetProperty("body_hash").GetString()!.Length);
        Assert.Equal(world.Owner.ToString(), one.GetProperty("author_id").GetString(), ignoreCase: true);
        var two = await second.ReportDataAsync();
        Assert.Equal((2, "counterparty"), (two.GetProperty("version_no").GetInt32(), two.GetProperty("source").GetString()));
        var rows = (await listed.ReportDataAsync()).EnumerateArray().ToList();
        Assert.Equal("2,1", string.Join(',', rows.Select(r => r.GetProperty("version_no").GetInt32())));

        using var shown = await client.GetAtAsync($"{Authoring}/document-versions/{one.Id()}");
        using var unknown = await client.GetAtAsync($"{Authoring}/document-versions/{Guid.NewGuid()}");
        Assert.Equal("Line one\nLine two", (await shown.ReportDataAsync()).GetProperty("body").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Versions_ValidateTheForm_AndNeedAnExistingContract()
    {
        var (world, contract) = await SeedContractAsync("RlBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var route = VersionsRoute(contract);

        using var empty = await client.PostAsJsonAsync(route, new { });
        using var badSource = await client.PostAsJsonAsync(route, new { body = "x", source = "template" });
        using var longNotes = await client.PostAsJsonAsync(route, new { body = "x", notes = new string('n', 501) });
        using var noContract = await client.PostAsJsonAsync($"{Authoring}/contracts/supplier/{Guid.NewGuid()}/versions", new { body = "x" });
        using var customer = await client.GetAtAsync($"{Authoring}/contracts/customer/{Guid.NewGuid()}/versions");
        using var unknownKind = await client.GetAtAsync($"{Authoring}/contracts/partner/{contract}/versions");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("body");
        (await badSource.ReadJsonAsync()).AssertErrors("source");
        (await longNotes.ReadJsonAsync()).AssertErrors("notes");
        Assert.Equal(HttpStatusCode.NotFound, noContract.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, customer.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownKind.StatusCode);
    }

    [Fact]
    public async Task Versions_JoinTheOpenRound_AndCountTheOpenComments()
    {
        var (world, contract) = await SeedContractAsync("RlRound");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rounds = $"{Authoring}/contracts/supplier/{contract}/rounds";
        var route = VersionsRoute(contract);
        using var before = await client.PostAsJsonAsync(route, new { body = "before" });
        var round = await client.CreateAsync(rounds, new { summary = "Round one" });
        using var during = await client.PostAsJsonAsync(route, new { body = "during" });
        var commented = await during.ReportDataAsync();
        using var firstComment = await client.PostAsJsonAsync($"{Authoring}/document-versions/{commented.Id()}/comments", new { body = "Open one" });
        using var secondComment = await client.PostAsJsonAsync($"{Authoring}/document-versions/{commented.Id()}/comments", new { body = "Open two", line_number = 2 });
        var resolvable = await secondComment.ReportDataAsync();
        using var resolved = await client.PostAsJsonAsync($"{Authoring}/contract-comments/{resolvable.Id()}/resolve", new { });

        using var listed = await client.GetAtAsync(route);

        Assert.Equal(JsonValueKind.Null, (await before.ReportDataAsync()).GetProperty("round_id").ValueKind);
        Assert.Equal(round.Id(), commented.GetProperty("round_id").GetString());
        var rows = (await listed.ReportDataAsync()).EnumerateArray().ToList();
        Assert.Equal((1, 0), (rows[0].GetProperty("open_comments").GetInt32(), rows[1].GetProperty("open_comments").GetInt32()));
        Assert.Equal(HttpStatusCode.OK, resolved.StatusCode);
    }

    [Fact]
    public async Task Versions_AreComparedLineByLine()
    {
        var (world, contract) = await SeedContractAsync("RlDiff");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var route = VersionsRoute(contract);
        _ = await client.CreateAsync(route, new { body = "a\nb" });
        _ = await client.CreateAsync(route, new { body = "a\nc\nd" });

        using var diff = await client.GetAtAsync($"{route}/compare?from=1&to=2");
        using var missingTo = await client.GetAtAsync($"{route}/compare?from=1");
        using var zero = await client.GetAtAsync($"{route}/compare?from=0&to=2");
        using var unknown = await client.GetAtAsync($"{route}/compare?from=1&to=9");
        using var noContract = await client.GetAtAsync($"{Authoring}/contracts/supplier/{Guid.NewGuid()}/versions/compare?from=1&to=2");

        var data = await diff.ReportDataAsync();
        Assert.Equal((1, 2, 2, 1), (data.GetProperty("from").GetInt32(), data.GetProperty("to").GetInt32(), data.GetProperty("added").GetInt32(), data.GetProperty("removed").GetInt32()));
        Assert.Equal("equal:a,removed:b,added:c,added:d", string.Join(',', data.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("type").GetString() + ":" + l.GetProperty("text").GetString())));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingTo.StatusCode);
        (await missingTo.ReadJsonAsync()).AssertErrors("to");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, zero.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noContract.StatusCode);
    }

    [Fact]
    public async Task FromTemplate_AssemblesTheApprovedClauses_WithTheVariables()
    {
        var (world, contract) = await SeedContractAsync("RlTemplate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var intro = await ApprovedClauseAsync(client, "T-INTRO", "Parties", "Between {{party}} and the buyer.");
        var optional = await ApprovedClauseAsync(client, "T-OPT", "Arbitration", "Disputes go to {{city}}.");
        var (template, entries) = await SeedTemplateAsync(world.Tenant, /*lang=json,strict*/ """[{"key":"party","required":true},{"key":"city","default":"Lugano"}]""", ContractTemplateStatuses.Active, null, (intro, false), (optional, true));
        var route = VersionsRoute(contract) + "/from-template";

        using var without = await client.PostAsJsonAsync(route, new { template_id = template, variables = new { party = "ACME" } });
        using var with = await client.PostAsJsonAsync(route, new { template_id = template, variables = new { party = "ACME", city = "Zurich" }, include_optional = new[] { entries[1] } });
        using var missing = await client.PostAsJsonAsync(route, new { template_id = template });

        Assert.Equal(HttpStatusCode.Created, without.StatusCode);
        var plain = await without.ReportDataAsync();
        Assert.Equal("Parties\nBetween ACME and the buyer.", plain.GetProperty("body").GetString());
        Assert.Equal(("template", template.ToString()), (plain.GetProperty("source").GetString(), plain.GetProperty("template_id").GetString()));
        Assert.Equal("Parties\nBetween ACME and the buyer.\n\nArbitration\nDisputes go to Zurich.", (await with.ReportDataAsync()).GetProperty("body").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
    }

    [Fact]
    public async Task FromTemplate_RefusesTemplatesThatCannotBeUsed()
    {
        var (world, contract) = await SeedContractAsync("RlTemplateBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var other = await factory.SeedInvoicingWorldAsync("RlTemplateOther");
        var approved = await ApprovedClauseAsync(client, "TB-OK", "Fine", "Fine text.");
        var draft = await DraftClauseAsync(client, "TB-DRAFT", "Not ready", "Draft text.");
        var (inactive, _) = await SeedTemplateAsync(world.Tenant, null, ContractTemplateStatuses.Draft, null, (approved, false));
        var (customerOnly, _) = await SeedTemplateAsync(world.Tenant, null, ContractTemplateStatuses.Active, ContractKinds.Customer, (approved, false));
        var (unapproved, _) = await SeedTemplateAsync(world.Tenant, null, ContractTemplateStatuses.Active, null, (draft, false));
        var (foreign, _) = await SeedTemplateAsync(other.Tenant, null, ContractTemplateStatuses.Active, null);
        var route = VersionsRoute(contract) + "/from-template";

        using var inactiveResponse = await client.PostAsJsonAsync(route, new { template_id = inactive });
        using var kindResponse = await client.PostAsJsonAsync(route, new { template_id = customerOnly });
        using var unapprovedResponse = await client.PostAsJsonAsync(route, new { template_id = unapproved });
        using var foreignResponse = await client.PostAsJsonAsync(route, new { template_id = foreign });
        using var noTemplate = await client.PostAsJsonAsync(route, new { });
        using var badVariables = await client.PostAsJsonAsync(route, new { template_id = inactive, variables = new { a = new[] { 1 } } });
        using var badRank = await client.PostAsJsonAsync(route, new { template_id = inactive, fallback_ranks = new Dictionary<Guid, int> { [approved] = 0 } });
        using var noContract = await client.PostAsJsonAsync($"{Authoring}/contracts/supplier/{Guid.NewGuid()}/versions/from-template", new { template_id = inactive });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, inactiveResponse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, kindResponse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unapprovedResponse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignResponse.StatusCode);
        (await foreignResponse.ReadJsonAsync()).AssertErrors("template_id");
        (await noTemplate.ReadJsonAsync()).AssertErrors("template_id");
        (await badVariables.ReadJsonAsync()).AssertErrors("variables");
        (await badRank.ReadJsonAsync()).AssertErrors("fallback_ranks");
        Assert.Equal(HttpStatusCode.NotFound, noContract.StatusCode);
    }

    [Fact]
    public async Task FromTemplate_UsesAFallbackWording_ByRank()
    {
        var (world, contract) = await SeedContractAsync("RlFallback");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var clause = await ApprovedClauseAsync(client, "FB-1", "Liability", "Strict wording");
        using var fallback = await client.PostAsJsonAsync($"{Authoring}/clauses/{clause}/fallbacks", new { title = "Soft", body = "Softer wording", rank = 2 });
        var (template, _) = await SeedTemplateAsync(world.Tenant, null, ContractTemplateStatuses.Active, null, (clause, false));
        var route = VersionsRoute(contract) + "/from-template";

        using var chosen = await client.PostAsJsonAsync(route, new { template_id = template, fallback_ranks = new Dictionary<Guid, int> { [clause] = 2 } });
        using var unknownRank = await client.PostAsJsonAsync(route, new { template_id = template, fallback_ranks = new Dictionary<Guid, int> { [clause] = 5 } });

        Assert.Equal("Liability\nSofter wording", (await chosen.ReportDataAsync()).GetProperty("body").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownRank.StatusCode);
    }

    [Fact]
    public async Task Comments_AreAddedListedAndResolved_OnAVersion()
    {
        var (world, contract) = await SeedContractAsync("RlComments");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var version = await client.CreateAsync(VersionsRoute(contract), new { body = "Text" });
        var route = $"{Authoring}/document-versions/{version.Id()}/comments";

        using var empty = await client.GetAtAsync(route);
        using var anchored = await client.PostAsJsonAsync(route, new { body = "Reword this", line_number = 3 });
        using var general = await client.PostAsJsonAsync(route, new { body = "General remark" });
        using var noBody = await client.PostAsJsonAsync(route, new { });
        using var badLine = await client.PostAsJsonAsync(route, new { body = "x", line_number = 0 });
        using var tooLong = await client.PostAsJsonAsync(route, new { body = new string('c', 5001) });
        using var unknown = await client.PostAsJsonAsync($"{Authoring}/document-versions/{Guid.NewGuid()}/comments", new { body = "x" });
        using var unknownList = await client.GetAtAsync($"{Authoring}/document-versions/{Guid.NewGuid()}/comments");
        using var listed = await client.GetAtAsync(route);

        Assert.Equal(0, (await empty.ReportDataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, anchored.StatusCode);
        var comment = await anchored.ReportDataAsync();
        Assert.Equal(("open", 3, "Reword this", version.Id()), (comment.GetProperty("status").GetString(), comment.GetProperty("line_number").GetInt32(), comment.GetProperty("body").GetString(), comment.GetProperty("document_version_id").GetString()));
        Assert.Equal(JsonValueKind.Null, (await general.ReportDataAsync()).GetProperty("line_number").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBody.StatusCode);
        (await noBody.ReadJsonAsync()).AssertErrors("body");
        (await badLine.ReadJsonAsync()).AssertErrors("line_number");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownList.StatusCode);
        Assert.Equal(2, (await listed.ReportDataAsync()).GetArrayLength());

        using var resolved = await client.PostAsJsonAsync($"{Authoring}/contract-comments/{comment.Id()}/resolve", new { });
        Assert.Equal("resolved", (await resolved.ReportDataAsync()).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Rounds_AreClosedOnceWithAnOutcome()
    {
        var (world, contract) = await SeedContractAsync("RlClose");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rounds = $"{Authoring}/contracts/supplier/{contract}/rounds";
        var round = await client.CreateAsync(rounds, new { summary = "Opening" });
        var route = $"{Authoring}/negotiation-rounds/{round.Id()}/close";

        using var noOutcome = await client.PostAsJsonAsync(route, new { });
        using var badOutcome = await client.PostAsJsonAsync(route, new { outcome = "maybe" });
        using var longSummary = await client.PostAsJsonAsync(route, new { outcome = "agreed", summary = new string('s', 2001) });
        using var closed = await client.PostAsJsonAsync(route, new { outcome = "countered", summary = "They countered" });
        using var again = await client.PostAsJsonAsync(route, new { outcome = "agreed" });
        using var unknown = await client.PostAsJsonAsync($"{Authoring}/negotiation-rounds/{Guid.NewGuid()}/close", new { outcome = "agreed" });
        using var next = await client.PostAsJsonAsync(rounds, new { });

        (await noOutcome.ReadJsonAsync()).AssertErrors("outcome");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badOutcome.StatusCode);
        (await longSummary.ReadJsonAsync()).AssertErrors("summary");
        var data = await closed.ReportDataAsync();
        Assert.Equal(("closed", "countered", "They countered"), (data.GetProperty("status").GetString(), data.GetProperty("outcome").GetString(), data.GetProperty("summary").GetString()));
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("closed_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Created, next.StatusCode);
    }

    [Fact]
    public async Task Redlining_StaysInsideTheCompany()
    {
        var (world, contract) = await SeedContractAsync("RlTenant");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var other = await factory.SeedInvoicingWorldAsync("RlTenantOther");
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var version = await client.CreateAsync(VersionsRoute(contract), new { body = "Secret" });
        var round = await client.CreateAsync($"{Authoring}/contracts/supplier/{contract}/rounds", new { });

        using var list = await stranger.GetAtAsync(VersionsRoute(contract));
        using var show = await stranger.GetAtAsync($"{Authoring}/document-versions/{version.Id()}");
        using var comments = await stranger.GetAtAsync($"{Authoring}/document-versions/{version.Id()}/comments");
        using var comment = await stranger.PostAsJsonAsync($"{Authoring}/document-versions/{version.Id()}/comments", new { body = "x" });
        using var close = await stranger.PostAsJsonAsync($"{Authoring}/negotiation-rounds/{round.Id()}/close", new { outcome = "agreed" });
        using var store = await stranger.PostAsJsonAsync(VersionsRoute(contract), new { body = "x" });

        Assert.Equal(HttpStatusCode.NotFound, list.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, comments.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, comment.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, close.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, store.StatusCode);
        Assert.NotEqual(world.Tenant, other.Tenant);
    }

    [Fact]
    public async Task Redlining_NeedsTheContractsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("RlAccess");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "RlMember", TenantRoles.Member);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.NewGuid();
        var versions = $"{Authoring}/contracts/supplier/{id}/versions";

        using var memberList = await member.GetAtAsync(versions);
        using var memberWrite = await member.PostAsJsonAsync(versions, new { body = "x" });
        using var readerList = await reader.GetAtAsync(versions);
        using var readerCompare = await reader.GetAtAsync(versions + "/compare?from=1&to=2");
        using var readerWrite = await reader.PostAsJsonAsync(versions, new { body = "x" });
        using var readerTemplate = await reader.PostAsJsonAsync(versions + "/from-template", new { template_id = id });
        using var readerShow = await reader.GetAtAsync($"{Authoring}/document-versions/{id}");
        using var readerComment = await reader.PostAsJsonAsync($"{Authoring}/document-versions/{id}/comments", new { body = "x" });
        using var readerClose = await reader.PostAsJsonAsync($"{Authoring}/negotiation-rounds/{id}/close", new { outcome = "agreed" });
        using var unauthenticated = await anonymous.GetAtAsync(versions);

        Assert.Equal(HttpStatusCode.Forbidden, memberList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCompare.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerTemplate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerComment.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerClose.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    [Fact]
    public async Task Version_CreateWithAnIdempotencyKey_CreatesOnce()
    {
        var (world, contract) = await SeedContractAsync("RlIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "rl-" + Guid.NewGuid().ToString("N");
        var body = new { body = "Once" };

        using var first = await client.PostIdempotentAsync(VersionsRoute(contract), body, key);
        using var replay = await client.PostIdempotentAsync(VersionsRoute(contract), body, key);
        using var listed = await client.GetAtAsync(VersionsRoute(contract));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal((await first.ReportDataAsync()).Id(), (await replay.ReportDataAsync()).Id());
        Assert.Equal(1, (await listed.ReportDataAsync()).GetArrayLength());
    }

    private static string VersionsRoute(Guid contract) => $"{Authoring}/contracts/supplier/{contract}/versions";

    private static async Task<Guid> ApprovedClauseAsync(HttpClient client, string code, string title, string body)
    {
        var clause = await DraftClauseAsync(client, code, title, body);
        using var approved = await client.PostAsJsonAsync($"{Authoring}/clauses/{clause}/status", new { status = "approved" });
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        return clause;
    }

    private static async Task<Guid> DraftClauseAsync(HttpClient client, string code, string title, string body)
    {
        var created = await client.CreateAsync($"{Authoring}/clauses", new { code, title, body });
        return Guid.Parse(created.Id());
    }

    private async Task<(CatalogWorld World, Guid Contract)> SeedContractAsync(string name)
    {
        var world = await factory.SeedInvoicingWorldAsync(name);
        var supplier = await factory.AddSupplierAsync(world.Tenant, name + "-SUP");
        var contract = await factory.AddContractAsync(world.Tenant, supplier, name + "-1");
        return (world, contract);
    }

    private Task<(Guid Template, List<Guid> Entries)> SeedTemplateAsync(Guid tenantId, string? variables, string status, string? kind, params (Guid Clause, bool Optional)[] clauses) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var template = new ContractTemplate("Template", kind, status, variables);
            template.AssignTenant(tenantId);
            ctx.Set<ContractTemplate>().Add(template);
            var entries = new List<Guid>();
            var position = 1;
            foreach (var (clause, optional) in clauses)
            {
                var entry = new ContractTemplateClause(template.Id, clause, position++, optional);
                entry.AssignTenant(tenantId);
                ctx.Set<ContractTemplateClause>().Add(entry);
                entries.Add(entry.Id);
            }

            await ctx.SaveChangesAsync();
            return (template.Id, entries);
        });
}
