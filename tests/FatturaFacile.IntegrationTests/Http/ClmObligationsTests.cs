// <copyright file="ClmObligationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The CLM obligation endpoints: the compliance dashboard, the creation, the change, the completion with its recurrence, the
/// waiver, access and tenant isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ClmObligationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Contracts = "/api/v1/clm/contracts";
    private const string Obligations = "/api/v1/clm/obligations";

    [Fact]
    public async Task Create_StartsPending_AndTheOwnerDefaultsToTheCaller()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmObCreate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contract = await DraftAsync(client, "With obligations");

        using var created = await client.PostAsJsonAsync($"{Contracts}/{contract}/obligations", Obligation("Send the report", "2027-03-01"));

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var obligation = await created.ReportDataAsync();
        Assert.Equal("Pending", obligation.GetProperty("status").GetString());
        Assert.Equal("2027-03-01", obligation.GetProperty("due_date").GetString());
        Assert.Equal(world.Owner.ToString(), obligation.GetProperty("owner_user_id").GetString(), ignoreCase: true);
        Assert.Equal(contract, obligation.GetProperty("contract_id").GetString());
    }

    [Fact]
    public async Task Create_ValidatesTheForm_AndTheContract()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmObBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contract = await DraftAsync(client, "Bad obligations");
        var route = $"{Contracts}/{contract}/obligations";

        using var empty = await client.PostAsJsonAsync(route, new { });
        using var invalid = await client.PostAsJsonAsync(route, new { title = "x", obligation_type = "Nope", due_date = "2027-03-01", recurrence_rule = "FREQ=HOURLY", status = "Nope" });
        using var wrongType = await client.PostAsJsonAsync(route, new { title = 5, obligation_type = "Deliverable", due_date = "not a date" });
        using var unknown = await client.PostAsJsonAsync($"{Contracts}/{Guid.NewGuid()}/obligations", Obligation("x", "2027-03-01"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("title", "obligation_type", "due_date");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("obligation_type", "recurrence_rule", "status");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_CreatesOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmObIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contract = await DraftAsync(client, "Idempotent");
        var key = "clm-ob-" + Guid.NewGuid().ToString("N");
        var route = $"{Contracts}/{contract}/obligations";
        var body = Obligation("Once", "2027-03-01");

        using var first = await client.PostIdempotentAsync(route, body, key);
        using var replay = await client.PostIdempotentAsync(route, body, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal((await first.ReportDataAsync()).Id(), (await replay.ReportDataAsync()).Id());
    }

    [Fact]
    public async Task Update_ChangesTheSentFields_AndKeepsTheOthers()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmObUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contract = await DraftAsync(client, "Updatable");
        var obligation = await CreateObligationAsync(client, contract, "Original", "2027-03-01");

        using var updated = await client.PutAsJsonAsync($"{Obligations}/{obligation.Id()}", new { title = "Renamed", status = "InProgress", description = "More", due_date = "2027-04-01" });
        using var untouched = await client.PutAsJsonAsync($"{Obligations}/{obligation.Id()}", new { });
        using var emptyTitle = await client.PutAsJsonAsync($"{Obligations}/{obligation.Id()}", new { title = (string?)null });
        using var invalid = await client.PutAsJsonAsync($"{Obligations}/{obligation.Id()}", new { status = "Nope", obligation_type = "Nope", recurrence_rule = "x=y" });
        using var unknown = await client.PutAsJsonAsync($"{Obligations}/{Guid.NewGuid()}", new { title = "x" });

        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        var changed = await updated.ReportDataAsync();
        Assert.Equal(("Renamed", "InProgress", "More", "2027-04-01"), (changed.GetProperty("title").GetString(), changed.GetProperty("status").GetString(), changed.GetProperty("description").GetString(), changed.GetProperty("due_date").GetString()));
        Assert.Equal("Renamed", (await untouched.ReportDataAsync()).GetProperty("title").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyTitle.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("status", "obligation_type", "recurrence_rule");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Complete_ClosesTheObligation_AndARecurringOneSpawnsTheNext()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmObComplete");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contract = await DraftAsync(client, "Completable");
        var recurring = await CreateObligationAsync(client, contract, "Monthly report", "2027-01-31", "FREQ=MONTHLY");
        var plain = await CreateObligationAsync(client, contract, "One off", "2027-01-31");

        using var completed = await client.PostAsJsonAsync($"{Obligations}/{recurring.Id()}/complete", new { completion_notes = "Sent" });
        using var again = await client.PostAsJsonAsync($"{Obligations}/{recurring.Id()}/complete", new { });
        using var oneOff = await client.PostAsJsonAsync($"{Obligations}/{plain.Id()}/complete", new { evidence_document_id = Guid.NewGuid() });
        using var tooLong = await client.PostAsJsonAsync($"{Obligations}/{plain.Id()}/complete", new { completion_notes = new string('n', 2001) });
        using var unknown = await client.PostAsJsonAsync($"{Obligations}/{Guid.NewGuid()}/complete", new { });
        using var listed = await client.GetAtAsync($"{Obligations}/compliance?contract_id={contract}");

        Assert.Equal(HttpStatusCode.OK, completed.StatusCode);
        var done = await completed.ReportDataAsync();
        Assert.Equal(("Completed", "Sent"), (done.GetProperty("status").GetString(), done.GetProperty("completion_notes").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.OK, oneOff.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        var items = (await listed.ReportDataAsync()).GetProperty("items").EnumerateArray().ToList();
        var next = Assert.Single(items, i => string.Equals(i.GetProperty("parent_obligation_id").GetString(), recurring.Id(), StringComparison.Ordinal));
        Assert.Equal(("Pending", "2027-02-28", "Monthly report"), (next.GetProperty("status").GetString(), next.GetProperty("due_date").GetString(), next.GetProperty("title").GetString()));
        Assert.Equal(3, items.Count);
    }

    [Fact]
    public async Task Waive_ClosesWithoutSpawning_AndRefusesAClosedObligation()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmObWaive");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contract = await DraftAsync(client, "Waivable");
        var recurring = await CreateObligationAsync(client, contract, "Recurring", "2027-01-31", "FREQ=MONTHLY");
        var completedOne = await CreateObligationAsync(client, contract, "Done", "2027-01-31");
        using var completed = await client.PostAsJsonAsync($"{Obligations}/{completedOne.Id()}/complete", new { });

        using var waived = await client.PostAsJsonAsync($"{Obligations}/{recurring.Id()}/waive", new { completion_notes = "Not needed", evidence_document_id = Guid.NewGuid() });
        using var again = await client.PostAsJsonAsync($"{Obligations}/{recurring.Id()}/waive", new { });
        using var afterComplete = await client.PostAsJsonAsync($"{Obligations}/{completedOne.Id()}/waive", new { });
        using var unknown = await client.PostAsJsonAsync($"{Obligations}/{Guid.NewGuid()}/waive", new { });
        using var listed = await client.GetAtAsync($"{Obligations}/compliance?contract_id={contract}");

        Assert.Equal(HttpStatusCode.OK, waived.StatusCode);
        var result = await waived.ReportDataAsync();
        Assert.Equal(("Waived", "Not needed"), (result.GetProperty("status").GetString(), result.GetProperty("completion_notes").GetString()));
        Assert.Equal(JsonValueKind.Null, result.GetProperty("evidence_document_id").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, afterComplete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(2, (await listed.ReportDataAsync()).GetProperty("items").GetArrayLength());
    }

    [Fact]
    public async Task Compliance_CountsTheObligations_AndFiltersTheList()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmObCompliance");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contract = await DraftAsync(client, "Dashboard");
        var other = await DraftAsync(client, "Other dashboard");
        var done = await CreateObligationAsync(client, contract, "Done", "2027-01-10");
        var pending = await CreateObligationAsync(client, contract, "Pending", "2027-01-20", type: "PriceReview");
        var waived = await CreateObligationAsync(client, contract, "Waived", "2027-01-30");
        _ = await CreateObligationAsync(client, other, "Elsewhere", "2027-02-01");
        using var completes = await client.PostAsJsonAsync($"{Obligations}/{done.Id()}/complete", new { });
        using var waives = await client.PostAsJsonAsync($"{Obligations}/{waived.Id()}/waive", new { });

        using var all = await client.GetAtAsync($"{Obligations}/compliance?contract_id={contract}");
        using var byStatus = await client.GetAtAsync($"{Obligations}/compliance?contract_id={contract}&status=Pending");
        using var byType = await client.GetAtAsync($"{Obligations}/compliance?contract_id={contract}&obligation_type=PriceReview");
        using var byOwner = await client.GetAtAsync($"{Obligations}/compliance?owner_user_id={world.Owner}&contract_id={contract}");
        using var otherOwner = await client.GetAtAsync($"{Obligations}/compliance?owner_user_id={Guid.NewGuid()}");
        using var due = await client.GetAtAsync($"{Obligations}/compliance?contract_id={contract}&due_within_days=36500");
        using var overdue = await client.GetAtAsync($"{Obligations}/compliance?contract_id={contract}&due_within_days=0");
        using var paged = await client.GetAtAsync($"{Obligations}/compliance?per_page=1&page=2");
        using var values = await client.GetAtAsync($"{Obligations}/compliance?grid_values=status");
        using var everything = await client.GetAtAsync($"{Obligations}/compliance");

        var data = await all.ReportDataAsync();
        var summary = data.GetProperty("summary");
        Assert.Equal((3, 1, 0, 1, 0, 1), (summary.GetProperty("total").GetInt32(), summary.GetProperty("pending").GetInt32(), summary.GetProperty("in_progress").GetInt32(), summary.GetProperty("completed").GetInt32(), summary.GetProperty("overdue").GetInt32(), summary.GetProperty("waived").GetInt32()));
        Assert.Equal(50m, summary.GetProperty("compliance_rate_pct").GetDecimal());
        Assert.Equal(new[] { "Done", "Pending", "Waived" }, data.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("title").GetString()).ToArray());
        Assert.Equal("Dashboard", data.GetProperty("items")[0].GetProperty("contract_title").GetString());
        Assert.Equal(pending.Id(), Assert.Single((await byStatus.ReportDataAsync()).GetProperty("items").EnumerateArray()).Id());
        Assert.Equal(pending.Id(), Assert.Single((await byType.ReportDataAsync()).GetProperty("items").EnumerateArray()).Id());
        Assert.Equal(3, (await byOwner.ReportDataAsync()).GetProperty("items").GetArrayLength());
        var strangers = await otherOwner.ReportDataAsync();
        Assert.Equal(0, strangers.GetProperty("summary").GetProperty("total").GetInt32());
        Assert.Equal(100m, strangers.GetProperty("summary").GetProperty("compliance_rate_pct").GetDecimal());
        Assert.Equal(HttpStatusCode.OK, due.StatusCode);
        Assert.Equal(HttpStatusCode.OK, overdue.StatusCode);
        Assert.Equal(1, (await paged.ReadJsonAsync()).GetProperty("meta").GetProperty("per_page").GetInt32());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(4, (await everything.ReportDataAsync()).GetProperty("summary").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.OK, completes.StatusCode);
        Assert.Equal(HttpStatusCode.OK, waives.StatusCode);
    }

    [Fact]
    public async Task Obligations_AreIsolatedPerTenant()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmObOwn");
        var other = await factory.SeedInvoicingWorldAsync("ClmObOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var contract = await DraftAsync(client, "Mine");
        var obligation = await CreateObligationAsync(client, contract, "Private", "2027-03-01");

        using var create = await stranger.PostAsJsonAsync($"{Contracts}/{contract}/obligations", Obligation("Hijack", "2027-03-01"));
        using var update = await stranger.PutAsJsonAsync($"{Obligations}/{obligation.Id()}", new { title = "Hijack" });
        using var complete = await stranger.PostAsJsonAsync($"{Obligations}/{obligation.Id()}/complete", new { });
        using var waive = await stranger.PostAsJsonAsync($"{Obligations}/{obligation.Id()}/waive", new { });
        using var list = await stranger.GetAtAsync($"{Obligations}/compliance");

        Assert.Equal(HttpStatusCode.NotFound, create.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, complete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, waive.StatusCode);
        Assert.Equal(0, (await list.ReportDataAsync()).GetProperty("summary").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Access_NeedsTheContractsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("ClmObAccess");
        var (_, adminEmail) = await factory.AddMemberAsync(world.Tenant, "ClmObAdmin", TenantRoles.Admin);
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "ClmObMember", TenantRoles.Member);
        using var admin = await factory.CreateBearerClientAsync(adminEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var contract = await DraftAsync(admin, "Guarded");

        using var adminCreates = await admin.PostAsJsonAsync($"{Contracts}/{contract}/obligations", Obligation("Admin", "2027-03-01"));
        using var memberRead = await member.GetAtAsync($"{Obligations}/compliance");
        using var memberWrite = await member.PostAsJsonAsync($"{Contracts}/{contract}/obligations", Obligation("Member", "2027-03-01"));
        using var readerRead = await reader.GetAtAsync($"{Obligations}/compliance");
        using var readerWrite = await reader.PostAsJsonAsync($"{Obligations}/{Guid.NewGuid()}/complete", new { });
        using var unauthenticated = await anonymous.GetAtAsync($"{Obligations}/compliance");

        Assert.Equal(HttpStatusCode.Created, adminCreates.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    private static object Obligation(string title, string due, string type = "Deliverable", string? rule = null) => new
    {
        title,
        obligation_type = type,
        due_date = due,
        recurrence_rule = rule,
    };

    private static async Task<string> DraftAsync(HttpClient client, string title)
    {
        using var response = await client.PostAsJsonAsync(Contracts, new
        {
            title,
            counterparty_type = "Customer",
            counterparty_name = "Acme AG",
            category = "SalesMsa",
            effective_date = "2026-01-01",
            initial_end_date = "2027-12-31",
            renewal_type = "FixedTerm",
            termination_notice_days = 30,
            total_contract_value = 1000,
            currency = "EUR",
            indexation_rule = "None",
            governing_law = "IT_CC",
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReportDataAsync()).Id();
    }

    private static async Task<JsonElement> CreateObligationAsync(HttpClient client, string contract, string title, string due, string? rule = null, string type = "Deliverable")
    {
        using var response = await client.PostAsJsonAsync($"{Contracts}/{contract}/obligations", Obligation(title, due, type, rule));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await response.ReportDataAsync();
    }
}
