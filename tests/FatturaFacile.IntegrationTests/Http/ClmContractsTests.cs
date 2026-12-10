// <copyright file="ClmContractsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The contract lifecycle management endpoints: clause templates, the contract register, versions, the e-signature
/// workflow, the termination notice, the renewal, the cancellation radar, linked records, access and tenant isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ClmContractsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Templates = "/api/v1/clm/clause-templates";
    private const string Contracts = "/api/v1/clm/contracts";

    [Fact]
    public async Task ClauseTemplates_CreateListUpdateAndDelete()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmTpl");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Templates, Template("TERM-A"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var template = await created.ReportDataAsync();
        Assert.Equal("TERM-A", template.GetProperty("code").GetString());
        Assert.Equal(1, template.GetProperty("version").GetInt32());

        using var duplicate = await client.PostAsJsonAsync(Templates, Template("TERM-A"));
        using var invalid = await client.PostAsJsonAsync(Templates, new { category = "Nope" });
        using var list = await client.GetAtAsync(Templates);
        using var updated = await client.PutAsJsonAsync($"{Templates}/{template.Id()}", new { title = "Renamed", body = "New body" });
        using var unknown = await client.PutAsJsonAsync($"{Templates}/{Guid.NewGuid()}", new { title = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("code", "category", "title", "body");
        Assert.Contains((await list.ReportDataAsync()).EnumerateArray(), r => string.Equals(r.Id(), template.Id(), StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        var revised = await updated.ReportDataAsync();
        Assert.Equal("Renamed", revised.GetProperty("title").GetString());
        Assert.Equal(2, revised.GetProperty("version").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);

        using var deleted = await client.DeleteAtAsync($"{Templates}/{template.Id()}");
        using var again = await client.DeleteAtAsync($"{Templates}/{template.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    [Fact]
    public async Task ClauseTemplates_AreIsolatedPerTenant()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmTplOwn");
        var other = await factory.SeedInvoicingWorldAsync("ClmTplOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await stranger.CreateAsync(Templates, Template("FOREIGN"));

        using var list = await client.GetAtAsync(Templates);
        using var update = await client.PutAsJsonAsync($"{Templates}/{foreign.Id()}", new { title = "Hijack" });
        using var delete = await client.DeleteAtAsync($"{Templates}/{foreign.Id()}");

        Assert.DoesNotContain((await list.ReportDataAsync()).EnumerateArray(), r => string.Equals(r.Id(), foreign.Id(), StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }

    [Fact]
    public async Task Draft_NumbersTheContract_AndSnapshotsTheClauses()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmDraft");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var template = await client.CreateAsync(Templates, Template("D-TERM", onerous: true));

        var contract = await DraftAsync(client, Draft("First", [Clause("C-1")], [template.Id()]));

        Assert.StartsWith("CTR-", contract.GetProperty("contract_number").GetString(), StringComparison.Ordinal);
        Assert.Equal("Draft", contract.GetProperty("status").GetString());
        Assert.Equal(2, contract.GetProperty("clauses_count").GetInt32());
        Assert.Equal("2027-12-01", contract.GetProperty("last_valid_cancellation_date").GetString());

        using var show = await client.GetAtAsync($"{Contracts}/{contract.Id()}");
        var detail = await show.ReportDataAsync();
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(contract.Id(), detail.GetProperty("contract").Id());
        Assert.Equal(2, detail.GetProperty("contract").GetProperty("clauses").GetArrayLength());
        Assert.True(detail.TryGetProperty("financial_summary", out _));
    }

    [Fact]
    public async Task Draft_ValidatesTheFields_AndRejectsDuplicatesAndUnknownTemplates()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmDraftBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await DraftAsync(client, Draft("Dup", number: "CTR-X-1"));

        using var empty = await client.PostAsJsonAsync(Contracts, new { });
        using var duplicate = await client.PostAsJsonAsync(Contracts, Draft("Dup2", number: "CTR-X-1"));
        using var unknownTemplate = await client.PostAsJsonAsync(Contracts, Draft("T", null, [Guid.NewGuid().ToString()]));
        using var backwards = await client.PostAsJsonAsync(Contracts, Draft("Back", end: "2025-01-01"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("title", "counterparty_type", "category", "effective_date", "renewal_type");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownTemplate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
    }

    [Fact]
    public async Task Draft_WithAnIdempotencyKey_DraftsOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "clm-" + Guid.NewGuid().ToString("N");
        var body = Draft("Once");

        using var first = await client.PostIdempotentAsync(Contracts, body, key);
        using var replay = await client.PostIdempotentAsync(Contracts, body, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal((await first.ReportDataAsync()).Id(), (await replay.ReportDataAsync()).Id());
    }

    [Fact]
    public async Task Index_FiltersAndPages_ButNeverCrossesTenants()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmIndex");
        var other = await factory.SeedInvoicingWorldAsync("ClmIndexOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var mine = await DraftAsync(client, Draft("Alpha contract"));
        _ = await DraftAsync(client, Draft("Beta contract"));
        var foreign = await DraftAsync(stranger, Draft("Foreign contract"));

        using var all = await client.GetAtAsync(Contracts);
        using var search = await client.GetAtAsync(Contracts + "?search=Alpha");
        using var status = await client.GetAtAsync(Contracts + "?status=Active&counterparty_type=Customer&currency=EUR&governing_law=IT_CC&category=SalesMsa&indexation_rule=None&requires_double_signature_art_1341=false&deadline_within_days=5000&radar_bucket=safe");
        using var paged = await client.GetAtAsync(Contracts + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(Contracts + "?grid_values=status");

        var rows = (await all.ReportDataAsync()).EnumerateArray().ToList();
        Assert.Contains(rows, r => string.Equals(r.Id(), mine.Id(), StringComparison.Ordinal));
        Assert.DoesNotContain(rows, r => string.Equals(r.Id(), foreign.Id(), StringComparison.Ordinal));
        Assert.Single((await search.ReportDataAsync()).EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, status.StatusCode);
        Assert.Equal(1, (await paged.ReadJsonAsync()).GetProperty("meta").GetProperty("per_page").GetInt32());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Show_AndUpdate_RespectTheTenantAndTheStatus()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmUpdate");
        var other = await factory.SeedInvoicingWorldAsync("ClmUpdateOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var contract = await DraftAsync(client, Draft("Editable", [Clause("U-1")]));

        using var updated = await client.PutAsJsonAsync($"{Contracts}/{contract.Id()}", new
        {
            title = "Edited",
            status = "InNegotiation",
            change_summary = "Negotiation started",
            clauses = new[] { Clause("U-2") },
        });
        using var foreignShow = await stranger.GetAtAsync($"{Contracts}/{contract.Id()}");
        using var foreignUpdate = await stranger.PutAsJsonAsync($"{Contracts}/{contract.Id()}", new { title = "Hijack" });
        using var badStatus = await client.PutAsJsonAsync($"{Contracts}/{contract.Id()}", new { status = "Nope", title = new string('t', 300) });
        using var unknown = await client.GetAtAsync($"{Contracts}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        var result = await updated.ReportDataAsync();
        Assert.Equal("Edited", result.GetProperty("title").GetString());
        Assert.Equal("InNegotiation", result.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Versions_AreNumberedAndHashed()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmVersion");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contract = await DraftAsync(client, Draft("Versioned", [Clause("V-1")]));

        using var first = await client.PostAsJsonAsync($"{Contracts}/{contract.Id()}/versions", new { change_summary = "Manual snapshot", diff_payload = new { field = "title" } });
        using var second = await client.PostAsJsonAsync($"{Contracts}/{contract.Id()}/versions", new { change_summary = "Second" });
        using var invalid = await client.PostAsJsonAsync($"{Contracts}/{contract.Id()}/versions", new { });
        using var unknown = await client.PostAsJsonAsync($"{Contracts}/{Guid.NewGuid()}/versions", new { change_summary = "x" });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var one = await first.ReportDataAsync();
        var two = await second.ReportDataAsync();
        Assert.Equal(one.GetProperty("version_number").GetInt32() + 1, two.GetProperty("version_number").GetInt32());
        Assert.Equal(64, one.GetProperty("content_hash").GetString()!.Length);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Signature_FlowWithoutTheSecondSignature_ActivatesTheContract()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmSign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contract = await DraftAsync(client, Draft("To sign", [Clause("S-1")]));
        var route = $"{Contracts}/{contract.Id()}";

        using var early = await client.PostAsJsonAsync(route + "/signatures/primary", new { });
        using var invalid = await client.PostAsJsonAsync(route + "/send-signature", new { signer_email = "bad" });
        using var sent = await client.PostAsJsonAsync(route + "/send-signature", Signer());
        using var resent = await client.PostAsJsonAsync(route + "/send-signature", Signer());
        using var notRequired = await client.PostAsJsonAsync(route + "/signatures/double-art-1341", new { acknowledged_clause_ids = new[] { Guid.NewGuid() }, acknowledgment_confirmed = true });
        using var primary = await client.PostAsJsonAsync(route + "/signatures/primary", new { signer_name = "Mario Rossi" });
        using var again = await client.PostAsJsonAsync(route + "/signatures/primary", new { });
        using var show = await client.GetAtAsync(route);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, sent.StatusCode);
        Assert.Equal("PendingSignature", (await sent.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, resent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notRequired.StatusCode);
        Assert.Equal(HttpStatusCode.OK, primary.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        var detail = await show.ReportDataAsync();
        Assert.Equal("Active", detail.GetProperty("contract").GetProperty("status").GetString());
        Assert.Equal(64, (await primary.ReportDataAsync()).GetProperty("primary_signature_hash").GetString()!.Length);
    }

    [Fact]
    public async Task Signature_FlowWithTheSecondSignature_NeedsEveryOnerousClause()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmDouble");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contract = await DraftAsync(client, Draft("Onerous", [Clause("O-1", onerous: true), Clause("O-2", onerous: true), Clause("O-3")], null, double1341: true));
        var route = $"{Contracts}/{contract.Id()}";
        using var detail = await client.GetAtAsync(route);
        var clauses = (await detail.ReportDataAsync()).GetProperty("contract").GetProperty("clauses").EnumerateArray().ToList();
        var onerous = clauses.Where(c => c.GetProperty("is_onerous_art_1341").GetBoolean()).Select(c => c.Id()).ToList();

        using var sent = await client.PostAsJsonAsync(route + "/send-signature", Signer());
        using var tooEarly = await client.PostAsJsonAsync(route + "/signatures/double-art-1341", new { acknowledged_clause_ids = onerous, acknowledgment_confirmed = true });
        using var primary = await client.PostAsJsonAsync(route + "/signatures/primary", new { });
        using var unconfirmed = await client.PostAsJsonAsync(route + "/signatures/double-art-1341", new { acknowledged_clause_ids = onerous, acknowledgment_confirmed = false });
        using var partial = await client.PostAsJsonAsync(route + "/signatures/double-art-1341", new { acknowledged_clause_ids = onerous.Take(1).ToList(), acknowledgment_confirmed = true });
        using var missing = await client.PostAsJsonAsync(route + "/signatures/double-art-1341", new { });
        using var complete = await client.PostAsJsonAsync(route + "/signatures/double-art-1341", new { acknowledged_clause_ids = onerous, acknowledgment_confirmed = true, acknowledgment_text = "I approve", signer_name = "Mario Rossi" });

        Assert.Equal(HttpStatusCode.OK, sent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooEarly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, primary.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unconfirmed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, partial.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, complete.StatusCode);
        using var final = await client.GetAtAsync(route);
        Assert.Equal("Active", (await final.ReportDataAsync()).GetProperty("contract").GetProperty("status").GetString());
    }

    [Fact]
    public async Task TerminationNotice_IsRecorded_AndTheDeadlineCanBeEnforced()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmNotice");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var late = await ActivateAsync(client, "Late notice");
        var timely = await ActivateAsync(client, "Timely notice");
        var draft = await DraftAsync(client, Draft("Not active"));

        using var invalid = await client.PostAsJsonAsync($"{Contracts}/{timely}/termination-notice", new { notice_method = "Nope" });
        using var wrongStatus = await client.PostAsJsonAsync($"{Contracts}/{draft.Id()}/termination-notice", new { notice_sent_date = "2026-06-01", notice_method = "PEC" });
        using var strict = await client.PostAsJsonAsync($"{Contracts}/{late}/termination-notice", new { notice_sent_date = "2028-02-01", notice_method = "PEC", strict_deadline_check = true });
        using var lax = await client.PostAsJsonAsync($"{Contracts}/{late}/termination-notice", new { notice_sent_date = "2028-02-01", notice_method = "Email", protocol_reference = "PROT-1" });
        using var ok = await client.PostAsJsonAsync($"{Contracts}/{timely}/termination-notice", new { notice_sent_date = "2026-06-01", notice_method = "RegisteredMail", strict_deadline_check = true });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongStatus.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, strict.StatusCode);
        Assert.Equal(HttpStatusCode.OK, lax.StatusCode);
        var flagged = await lax.ReportDataAsync();
        Assert.Equal("NoticeGiven", flagged.GetProperty("status").GetString());
        Assert.True(flagged.GetProperty("notice_is_late").GetBoolean());
        Assert.Equal("PROT-1", flagged.GetProperty("notice_protocol_reference").GetString());
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        Assert.False((await ok.ReportDataAsync()).GetProperty("notice_is_late").GetBoolean());
    }

    [Fact]
    public async Task Renewal_ExtendsTheTerm_AndAppliesTheIndexation()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmRenew");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await ActivateAsync(client, "Renewable", "IT_ISTAT_FOI");
        var draft = await DraftAsync(client, Draft("Draft renew"));

        using var wrongStatus = await client.PostAsJsonAsync($"{Contracts}/{draft.Id()}/renew-index", new { new_end_date = "2029-12-31" });
        using var nothing = await client.PostAsJsonAsync($"{Contracts}/{id}/renew-index", new { });
        using var earlier = await client.PostAsJsonAsync($"{Contracts}/{id}/renew-index", new { new_end_date = "2026-01-01" });
        using var tooMuch = await client.PostAsJsonAsync($"{Contracts}/{id}/renew-index", new { new_end_date = "2029-12-31", indexation_percentage = 150 });
        using var renewed = await client.PostAsJsonAsync($"{Contracts}/{id}/renew-index", new { new_end_date = "2029-12-31", indexation_percentage = 2.5 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongStatus.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, earlier.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(HttpStatusCode.OK, renewed.StatusCode);
        var contract = await renewed.ReportDataAsync();
        Assert.Equal("2029-12-31", contract.GetProperty("initial_end_date").GetString());
        Assert.Equal("2029-12-01", contract.GetProperty("last_valid_cancellation_date").GetString());
        Assert.Equal("1025.0000", contract.GetProperty("total_contract_value").GetString());
    }

    [Fact]
    public async Task Radar_GroupsTheContractsByTheirNoticeDeadline()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmRadar");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await ActivateAsync(client, "Radar contract");

        using var radar = await client.GetAtAsync(Contracts + "/cancellation-radar?as_of=2027-11-15");
        using var today = await client.GetAtAsync(Contracts + "/cancellation-radar");
        using var filtered = await client.GetAtAsync(Contracts + $"/cancellation-radar?as_of=2027-11-15&legal_entity_id={Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, radar.StatusCode);
        var body = (await radar.ReportDataAsync()).GetRawText();
        Assert.Contains(id.ToString(), body, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, today.StatusCode);
        Assert.DoesNotContain(id.ToString(), (await filtered.ReportDataAsync()).GetRawText(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task LinkedRecords_RejectUnknownRecords_AndUnknownLinks()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmLink");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contract = await DraftAsync(client, Draft("Linked"));
        var route = $"{Contracts}/{contract.Id()}/links";

        using var invalid = await client.PostAsJsonAsync(route, new { module_code = "NOPE" });
        using var unknownRecord = await client.PostAsJsonAsync(route, new { module_code = "MOD_039_SUBSCRIPTION", linked_entity_id = Guid.NewGuid(), sync_indexation = true });
        using var unknownContract = await client.PostAsJsonAsync($"{Contracts}/{Guid.NewGuid()}/links", new { module_code = "MOD_022_ACCRUAL", linked_entity_id = Guid.NewGuid() });
        using var detach = await client.DeleteAtAsync($"{route}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownRecord.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownContract.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, detach.StatusCode);
    }

    [Fact]
    public async Task Access_NeedsTheContractsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmAccess");
        var (_, adminEmail) = await factory.AddMemberAsync(world.Tenant, "ClmAdmin", TenantRoles.Admin);
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "ClmMember", TenantRoles.Member);
        using var admin = await factory.CreateBearerClientAsync(adminEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var adminDrafts = await admin.PostAsJsonAsync(Contracts, Draft("Admin contract"));
        using var memberRead = await member.GetAtAsync(Contracts);
        using var memberWrite = await member.PostAsJsonAsync(Contracts, Draft("Member contract"));
        using var readerRead = await reader.GetAtAsync(Templates);
        using var readerWrite = await reader.PostAsJsonAsync(Templates, Template("RDR"));
        using var unauthenticated = await anonymous.GetAtAsync(Contracts);

        Assert.Equal(HttpStatusCode.Created, adminDrafts.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    private static async Task<Guid> ActivateAsync(HttpClient client, string title, string rule = "None")
    {
        var contract = await DraftAsync(client, Draft(title, [Clause("A-1")], rule: rule));
        var route = $"{Contracts}/{contract.Id()}";
        using var sent = await client.PostAsJsonAsync(route + "/send-signature", Signer());
        using var signed = await client.PostAsJsonAsync(route + "/signatures/primary", new { });
        Assert.Equal(HttpStatusCode.OK, sent.StatusCode);
        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        return Guid.Parse(contract.Id());
    }

    private static object Template(string code, bool onerous = false) => new
    {
        code,
        category = "Termination",
        title = "Termination " + code,
        body = "Either party may terminate with notice.",
        is_onerous_art_1341 = onerous,
        governing_law = "IT_CC",
        title_translations = new { it = "Recesso " + code, de = "Kuendigung " + code },
    };

    private static object Draft(string title, object[]? clauses = null, string[]? templates = null, bool double1341 = false, string? number = null, string end = "2027-12-31", string rule = "None") => new
    {
        title,
        counterparty_type = "Customer",
        counterparty_name = "Acme AG",
        category = "SalesMsa",
        effective_date = "2026-01-01",
        contract_number = number,
        initial_end_date = end,
        renewal_type = "FixedTerm",
        termination_notice_days = 30,
        total_contract_value = 1000,
        currency = "EUR",
        indexation_rule = rule,
        governing_law = "IT_CC",
        requires_double_signature_art_1341 = double1341,
        clause_template_ids = templates ?? [],
        custom_clauses = clauses ?? [],
    };

    private static object Clause(string code, bool onerous = false) => new
    {
        clause_code = code,
        category = "Other",
        title = "Clause " + code,
        body = "Body of " + code,
        is_onerous_art_1341 = onerous,
    };

    private static async Task<JsonElement> DraftAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Contracts, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await response.ReportDataAsync();
    }

    private static object Signer() => new { signer_name = "Mario Rossi", signer_email = "mario@example.com", jurisdiction = "eIDAS" };
}
