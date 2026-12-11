// <copyright file="ContractTemplatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The contract template endpoints of the contract authoring: the list with its filters, creation, change, deletion, the
/// preview, access and tenant isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ContractTemplatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Authoring = "/api/v1/contract-authoring";
    private const string Templates = Authoring + "/templates";

    [Fact]
    public async Task Template_IsCreated_WithItsVariablesAndOrderedClauses_AndShown()
    {
        var world = await factory.SeedInvoicingWorldAsync("TpCreate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var parties = await ApprovedClauseAsync(client, "TP-PARTIES", "Parties", "Between {{buyer}} and the seller.");
        var courts = await ApprovedClauseAsync(client, "TP-COURTS", "Courts", "Disputes go to {{city}}.");

        using var created = await client.PostAsJsonAsync(Templates, new
        {
            name = "Supply agreement",
            contract_kind = "supplier",
            status = "active",
            variables = new object[]
            {
                new { key = "buyer", label = "Buyer", required = true },
                new { key = "city", label = "City", required = false, @default = "Zurich" },
            },
            clauses = new object[] { new { clause_id = parties }, new { clause_id = courts, is_optional = true } },
        });
        var template = await created.ReportDataAsync();
        using var shown = await client.GetAtAsync($"{Templates}/{template.Id()}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("Supply agreement", "supplier", "active"), (template.GetProperty("name").GetString(), template.GetProperty("contract_kind").GetString(), template.GetProperty("status").GetString()));
        var detail = await shown.ReportDataAsync();
        var variables = detail.GetProperty("variables");
        Assert.Equal(2, variables.GetArrayLength());
        Assert.Equal(("buyer", true, null), (variables[0].GetProperty("key").GetString(), variables[0].GetProperty("required").GetBoolean(), variables[0].GetProperty("default").GetString()));
        Assert.Equal(("city", false, "Zurich"), (variables[1].GetProperty("key").GetString(), variables[1].GetProperty("required").GetBoolean(), variables[1].GetProperty("default").GetString()));
        var clauses = detail.GetProperty("clauses");
        Assert.Equal(new[] { "TP-PARTIES", "TP-COURTS" }, clauses.EnumerateArray().Select(c => c.GetProperty("code").GetString()).ToArray());
        Assert.Equal("1,2", string.Join(',', clauses.EnumerateArray().Select(c => c.GetProperty("position").GetInt32())));
        Assert.Equal("False,True", string.Join(',', clauses.EnumerateArray().Select(c => c.GetProperty("is_optional").GetBoolean())));
    }

    [Fact]
    public async Task Template_DefaultsToADraft_WithoutVariables()
    {
        var world = await factory.SeedInvoicingWorldAsync("TpDraft");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var clause = await DraftClauseAsync(client, "TP-D1", "Draft clause", "Text");

        using var created = await client.PostAsJsonAsync(Templates, new { name = "Quiet", clauses = new[] { new { clause_id = clause } } });
        var template = await created.ReportDataAsync();

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("draft", template.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, template.GetProperty("contract_kind").ValueKind);
        Assert.Equal(0, template.GetProperty("variables").GetArrayLength());
    }

    [Fact]
    public async Task Template_ValidatesTheForm_AndTheClauses()
    {
        var world = await factory.SeedInvoicingWorldAsync("TpBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var approved = await ApprovedClauseAsync(client, "TPB-OK", "Fine", "Text");
        var draft = await DraftClauseAsync(client, "TPB-DRAFT", "Not ready", "Text");

        using var empty = await client.PostAsJsonAsync(Templates, new { });
        using var badKind = await client.PostAsJsonAsync(Templates, new { name = "N", contract_kind = "partner", status = "published", clauses = new[] { new { clause_id = approved } } });
        using var noClauses = await client.PostAsJsonAsync(Templates, new { name = "N", clauses = Array.Empty<object>() });
        using var noClauseId = await client.PostAsJsonAsync(Templates, new { name = "N", clauses = new object[] { new { is_optional = true } } });
        using var unknownClause = await client.PostAsJsonAsync(Templates, new { name = "N", clauses = new[] { new { clause_id = Guid.NewGuid() } } });
        using var badVariable = await client.PostAsJsonAsync(Templates, new { name = "N", variables = new object[] { new { key = "bad key!" }, new { label = "no key" } }, clauses = new[] { new { clause_id = approved } } });
        using var duplicateVariable = await client.PostAsJsonAsync(Templates, new { name = "N", variables = new object[] { new { key = "a" }, new { key = "a" } }, clauses = new[] { new { clause_id = approved } } });
        using var longName = await client.PostAsJsonAsync(Templates, new { name = new string('n', 256), clauses = new[] { new { clause_id = approved } } });
        using var wrongTypes = await client.PostAsJsonAsync(Templates, new { name = "N", variables = "x", clauses = new object[] { new { clause_id = "not-a-uuid" } } });
        using var notApproved = await client.PostAsJsonAsync(Templates, new { name = "N", status = "active", clauses = new[] { new { clause_id = draft } } });

        (await empty.ReadJsonAsync()).AssertErrors("name", "clauses");
        (await badKind.ReadJsonAsync()).AssertErrors("contract_kind", "status");
        (await noClauses.ReadJsonAsync()).AssertErrors("clauses");
        (await noClauseId.ReadJsonAsync()).AssertErrors("clauses.0.clause_id");
        (await unknownClause.ReadJsonAsync()).AssertErrors("clauses.0.clause_id");
        (await badVariable.ReadJsonAsync()).AssertErrors("variables.0.key", "variables.1.key");
        (await duplicateVariable.ReadJsonAsync()).AssertErrors("variables.1.key");
        (await longName.ReadJsonAsync()).AssertErrors("name");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("variables", "clauses.0.clause_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notApproved.StatusCode);
    }

    [Fact]
    public async Task Template_IsChanged_ByTheFieldsThatAreSent_AndTheClausesAreReplaced()
    {
        var world = await factory.SeedInvoicingWorldAsync("TpUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await ApprovedClauseAsync(client, "TPU-1", "First", "One");
        var second = await ApprovedClauseAsync(client, "TPU-2", "Second", "Two");
        var draft = await DraftClauseAsync(client, "TPU-3", "Third", "Three");
        var template = await client.CreateAsync(Templates, new { name = "Original", contract_kind = "customer", variables = new[] { new { key = "a" } }, clauses = new[] { new { clause_id = first } } });
        var route = $"{Templates}/{template.Id()}";

        using var renamed = await client.PutAsJsonAsync(route, new { name = "Renamed" });
        using var swapped = await client.PutAsJsonAsync(route, new { clauses = new object[] { new { clause_id = second }, new { clause_id = first, is_optional = true } } });
        using var cleared = await client.PutAsJsonAsync(route, new { contract_kind = (string?)null, variables = Array.Empty<object>() });
        using var activated = await client.PutAsJsonAsync(route, new { status = "active" });
        using var blankName = await client.PutAsJsonAsync(route, new { name = string.Empty });
        using var blankStatus = await client.PutAsJsonAsync(route, new { status = (string?)null });
        using var nullClauses = await client.PutAsJsonAsync(route, new { clauses = (object?)null });
        using var unapproved = await client.PutAsJsonAsync(route, new { clauses = new[] { new { clause_id = draft } } });
        using var unknown = await client.PutAsJsonAsync($"{Templates}/{Guid.NewGuid()}", new { name = "x" });
        using var shown = await client.GetAtAsync(route);

        var afterRename = await renamed.ReportDataAsync();
        Assert.Equal(("Renamed", "customer", 1), (afterRename.GetProperty("name").GetString(), afterRename.GetProperty("contract_kind").GetString(), afterRename.GetProperty("clauses").GetArrayLength()));
        Assert.Equal(new[] { "TPU-2", "TPU-1" }, (await swapped.ReportDataAsync()).GetProperty("clauses").EnumerateArray().Select(c => c.GetProperty("code").GetString()).ToArray());
        var afterClear = await cleared.ReportDataAsync();
        Assert.Equal(JsonValueKind.Null, afterClear.GetProperty("contract_kind").ValueKind);
        Assert.Equal(0, afterClear.GetProperty("variables").GetArrayLength());
        Assert.Equal("active", (await activated.ReportDataAsync()).GetProperty("status").GetString());
        (await blankName.ReadJsonAsync()).AssertErrors("name");
        (await blankStatus.ReadJsonAsync()).AssertErrors("status");
        (await nullClauses.ReadJsonAsync()).AssertErrors("clauses");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unapproved.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(2, (await shown.ReportDataAsync()).GetProperty("clauses").GetArrayLength());
    }

    [Fact]
    public async Task ActivatingATemplate_ChecksTheClausesItAlreadyHolds()
    {
        var world = await factory.SeedInvoicingWorldAsync("TpActivate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await DraftClauseAsync(client, "TPA-1", "Not ready", "Text");
        var template = await client.CreateAsync(Templates, new { name = "Pending", clauses = new[] { new { clause_id = draft } } });

        using var refused = await client.PutAsJsonAsync($"{Templates}/{template.Id()}", new { status = "active" });
        using var approve = await client.PostAsJsonAsync($"{Authoring}/clauses/{draft}/status", new { status = "approved" });
        using var accepted = await client.PutAsJsonAsync($"{Templates}/{template.Id()}", new { status = "active" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        Assert.Equal("active", (await accepted.ReportDataAsync()).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Templates_AreListedByName_Filtered_AndDeleted()
    {
        var world = await factory.SeedInvoicingWorldAsync("TpList");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var clause = await ApprovedClauseAsync(client, "TPL-1", "Listed", "Text");
        var zeta = await client.CreateAsync(Templates, new { name = "Zeta", contract_kind = "supplier", status = "active", clauses = new[] { new { clause_id = clause } } });
        var alpha = await client.CreateAsync(Templates, new { name = "Alpha", clauses = new[] { new { clause_id = clause } } });

        using var all = await client.GetAtAsync(Templates);
        using var active = await client.GetAtAsync(Templates + "?status=active");
        using var supplier = await client.GetAtAsync(Templates + "?contract_kind=supplier");
        using var none = await client.GetAtAsync(Templates + "?contract_kind=customer");
        using var deleted = await client.DeleteAtAsync($"{Templates}/{alpha.Id()}");
        using var deletedAgain = await client.DeleteAtAsync($"{Templates}/{alpha.Id()}");
        using var gone = await client.GetAtAsync($"{Templates}/{alpha.Id()}");
        using var remaining = await client.GetAtAsync(Templates);

        var names = (await all.ReportDataAsync()).EnumerateArray().Select(t => t.GetProperty("name").GetString()).ToArray();
        Assert.Equal(new[] { "Alpha", "Zeta" }, names);
        Assert.Equal(zeta.Id(), (await active.ReportDataAsync()).EnumerateArray().Single().Id());
        Assert.Equal(zeta.Id(), (await supplier.ReportDataAsync()).EnumerateArray().Single().Id());
        Assert.Equal(0, (await none.ReportDataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(1, (await remaining.ReportDataAsync()).GetArrayLength());
    }

    [Fact]
    public async Task Preview_AssemblesTheTextWithoutStoringIt()
    {
        var world = await factory.SeedInvoicingWorldAsync("TpPreview");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var parties = await ApprovedClauseAsync(client, "TPP-1", "Parties", "Between {{buyer}} and the seller.");
        var courts = await ApprovedClauseAsync(client, "TPP-2", "Courts", "Disputes go to {{city}}.");
        var template = await client.CreateAsync(Templates, new
        {
            name = "Preview me",
            status = "active",
            variables = new object[] { new { key = "buyer", required = true }, new { key = "city", @default = "Zurich" } },
            clauses = new object[] { new { clause_id = parties }, new { clause_id = courts, is_optional = true } },
        });
        var entries = template.GetProperty("clauses");
        var optionalEntry = entries[1].Id();
        var route = $"{Templates}/{template.Id()}/preview";

        using var plain = await client.PostAsJsonAsync(route, new { variables = new { buyer = "ACME" } });
        using var withOptional = await client.PostAsJsonAsync(route, new { variables = new { buyer = "ACME", city = "Bern" }, include_optional = new[] { optionalEntry } });
        using var missing = await client.PostAsJsonAsync(route, new { });
        using var badVariables = await client.PostAsJsonAsync(route, new { variables = new { buyer = new[] { 1 } } });
        using var badRank = await client.PostAsJsonAsync(route, new { variables = new { buyer = "ACME" }, fallback_ranks = new Dictionary<Guid, int> { [parties] = 0 } });
        using var unknownRank = await client.PostAsJsonAsync(route, new { variables = new { buyer = "ACME" }, fallback_ranks = new Dictionary<Guid, int> { [parties] = 7 } });
        using var readerPreview = await reader.PostAsJsonAsync(route, new { variables = new { buyer = "ACME" } });
        using var unknown = await client.PostAsJsonAsync($"{Templates}/{Guid.NewGuid()}/preview", new { });

        Assert.Equal("Parties\nBetween ACME and the seller.", (await plain.ReportDataAsync()).GetProperty("body").GetString());
        Assert.Equal("Parties\nBetween ACME and the seller.\n\nCourts\nDisputes go to Bern.", (await withOptional.ReportDataAsync()).GetProperty("body").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        (await badVariables.ReadJsonAsync()).AssertErrors("variables");
        (await badRank.ReadJsonAsync()).AssertErrors("fallback_ranks");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownRank.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerPreview.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Preview_RefusesATemplateThatIsNotActive()
    {
        var world = await factory.SeedInvoicingWorldAsync("TpPreviewDraft");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var clause = await ApprovedClauseAsync(client, "TPD-1", "Draft", "Text");
        var template = await client.CreateAsync(Templates, new { name = "Draft only", clauses = new[] { new { clause_id = clause } } });

        using var preview = await client.PostAsJsonAsync($"{Templates}/{template.Id()}/preview", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, preview.StatusCode);
    }

    [Fact]
    public async Task Templates_AreIsolatedBetweenCompanies()
    {
        var world = await factory.SeedInvoicingWorldAsync("TpIsolation");
        var other = await factory.SeedInvoicingWorldAsync("TpIsolationOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var clause = await ApprovedClauseAsync(client, "TPI-1", "Mine", "Text");
        var template = await client.CreateAsync(Templates, new { name = "Private", status = "active", clauses = new[] { new { clause_id = clause } } });

        using var show = await stranger.GetAtAsync($"{Templates}/{template.Id()}");
        using var update = await stranger.PutAsJsonAsync($"{Templates}/{template.Id()}", new { name = "Stolen" });
        using var delete = await stranger.DeleteAtAsync($"{Templates}/{template.Id()}");
        using var preview = await stranger.PostAsJsonAsync($"{Templates}/{template.Id()}/preview", new { });
        using var foreignClause = await stranger.PostAsJsonAsync(Templates, new { name = "Borrowed", clauses = new[] { new { clause_id = clause } } });
        using var list = await stranger.GetAtAsync(Templates);

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, preview.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignClause.StatusCode);
        Assert.Equal(0, (await list.ReportDataAsync()).GetArrayLength());
    }

    [Fact]
    public async Task Templates_NeedTheContractsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("TpAccess");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "TpMember", TenantRoles.Member);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.NewGuid();

        using var memberList = await member.GetAtAsync(Templates);
        using var memberPreview = await member.PostAsJsonAsync($"{Templates}/{id}/preview", new { });
        using var readerList = await reader.GetAtAsync(Templates);
        using var readerStore = await reader.PostAsJsonAsync(Templates, new { name = "x" });
        using var readerUpdate = await reader.PutAsJsonAsync($"{Templates}/{id}", new { name = "x" });
        using var readerDelete = await reader.DeleteAtAsync($"{Templates}/{id}");
        using var anonymousList = await anonymous.GetAtAsync(Templates);

        Assert.Equal(HttpStatusCode.Forbidden, memberList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberPreview.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    [Fact]
    public async Task Template_CreateWithAnIdempotencyKey_CreatesOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("TpIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var clause = await ApprovedClauseAsync(client, "TPK-1", "Once", "Text");
        var key = "tp-" + Guid.NewGuid().ToString("N");
        var body = new { name = "Once", clauses = new[] { new { clause_id = clause } } };

        using var first = await client.PostIdempotentAsync(Templates, body, key);
        using var replay = await client.PostIdempotentAsync(Templates, body, key);
        using var listed = await client.GetAtAsync(Templates);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal((await first.ReportDataAsync()).Id(), (await replay.ReportDataAsync()).Id());
        Assert.Equal(1, (await listed.ReportDataAsync()).GetArrayLength());
    }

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
}
