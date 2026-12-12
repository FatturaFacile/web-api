// <copyright file="RebateAccrualRunsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The accrual runs of the supplier rebate agreements: the run of a period with its ledger entry and its invoices, the idempotency and the
/// lock of the periods, the reversal of the latest run, and the access and isolation rules.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class RebateAccrualRunsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/rebates";

    private static readonly DateOnly Start = new(2026, 1, 1);

    private static readonly DateOnly End = new(2026, 12, 31);

    [Fact]
    public async Task Run_AccruesThePeriod_BooksTheLedger_AttributesTheInvoices_AndIsIdempotent()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbRun");
        var accounts = await factory.SeedPostingLedgerAsync(world.Tenant, 2026, DateTime.UtcNow.Year + 2);
        var supplier = await factory.AddContactAsync(world.Tenant, "Run Supplier");
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-1", Net = 1000m });
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-2", Net = 200m, DocumentType = "TD04" });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await RunAgreementAsync(client, "RUN-1", supplier, accounts);
        using var plan = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/contributions", new { kind = "marketing", description = "Flyer", amount = 10, due_on = "2026-02-15" });

        using var created = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { period_end = "2026-03-31" });
        var run = await created.ReportDataAsync();
        using var replay = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { period_end = "2026-03-31" });
        using var locked = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { period_end = "2026-02-28" });
        using var listed = await client.GetAtAsync($"{Root}/agreements/{agreement}/accrual-runs");
        using var contributions = await client.GetAtAsync($"{Root}/agreements/{agreement}/contributions");
        using var accruals = await client.GetAtAsync($"{Root}/agreements/{agreement}/accruals");

        Assert.Equal(HttpStatusCode.Created, plan.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("posted", "2026-03-01", "2026-03-31"), (run.GetProperty("status").GetString(), run.GetProperty("period_start").GetString(), run.GetProperty("period_end").GetString()));
        Assert.Equal((800m, 50m, 50m), (run.Money("base_amount"), run.Money("cumulative_rebate"), run.Money("delta_amount")));
        Assert.NotEqual(JsonValueKind.Null, run.GetProperty("journal_entry_id").ValueKind);
        Assert.Equal([-200m, 1000m], [.. run.GetProperty("lines").EnumerateArray().Select(l => l.Money("net_amount")).Order()]);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal(run.GetProperty("id").GetString(), (await replay.ReportDataAsync()).GetProperty("id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        (await locked.ReadJsonAsync()).AssertErrors("period_end");
        Assert.Single((await listed.ReportDataAsync()).EnumerateArray());
        Assert.Equal("accrued", (await contributions.ReportDataAsync())[0].GetProperty("status").GetString());
        var accrual = Assert.Single((await accruals.ReportDataAsync()).EnumerateArray());
        Assert.Equal((50m, "accrued"), (accrual.Money("rebate_amount"), accrual.GetProperty("status").GetString()));
    }

    [Fact]
    public async Task Reverse_UndoesTheLatestRun_ReleasesTheContributions_AndTheLedgerEntryIsReversed()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbReverse");
        var accounts = await factory.SeedPostingLedgerAsync(world.Tenant, 2026, DateTime.UtcNow.Year + 2);
        var supplier = await factory.AddContactAsync(world.Tenant, "Reverse Supplier");
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-1", Net = 1000m });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await RunAgreementAsync(client, "REV-1", supplier, accounts);
        using var plan = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/contributions", new { kind = "listing", description = "Fee", amount = 10, due_on = "2026-02-15" });
        using var march = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { period_end = "2026-03-31" });
        var first = (await march.ReportDataAsync()).GetProperty("id").GetString();
        using var april = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { period_end = "2026-04-30" });
        var latest = await april.ReportDataAsync();

        using var notLatest = await client.PostAsJsonAsync($"{Root}/accrual-runs/{first}/reverse", new { reason = "Too early" });
        using var noReason = await client.PostAsJsonAsync($"{Root}/accrual-runs/{latest.GetProperty("id").GetString()}/reverse", new { });
        using var undoApril = await client.PostAsJsonAsync($"{Root}/accrual-runs/{latest.GetProperty("id").GetString()}/reverse", new { reason = "Wrong data" });
        using var undoAprilAgain = await client.PostAsJsonAsync($"{Root}/accrual-runs/{latest.GetProperty("id").GetString()}/reverse", new { reason = "Again" });
        using var undoMarch = await client.PostAsJsonAsync($"{Root}/accrual-runs/{first}/reverse", new { reason = "Wrong period" });
        using var contributions = await client.GetAtAsync($"{Root}/agreements/{agreement}/contributions");
        using var accruals = await client.GetAtAsync($"{Root}/agreements/{agreement}/accruals");
        using var shown = await client.GetAtAsync($"{Root}/agreements/{agreement}");
        using var rerun = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { period_end = "2026-03-31" });
        using var unknown = await client.PostAsJsonAsync($"{Root}/accrual-runs/{Guid.NewGuid()}/reverse", new { reason = "None" });

        Assert.Equal(HttpStatusCode.Created, plan.StatusCode);
        Assert.Equal(0m, latest.Money("delta_amount"));
        Assert.Equal(JsonValueKind.Null, latest.GetProperty("journal_entry_id").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notLatest.StatusCode);
        (await notLatest.ReadJsonAsync()).AssertErrors("run");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        (await noReason.ReadJsonAsync()).AssertErrors("reason");
        Assert.Equal(HttpStatusCode.OK, undoApril.StatusCode);
        Assert.Equal("reversed", (await undoApril.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, undoAprilAgain.StatusCode);
        Assert.Equal(HttpStatusCode.OK, undoMarch.StatusCode);
        var undone = await undoMarch.ReportDataAsync();
        Assert.Equal(("reversed", "Wrong period"), (undone.GetProperty("status").GetString(), undone.GetProperty("reversal_reason").GetString()));
        Assert.NotEqual(JsonValueKind.Null, undone.GetProperty("reversal_journal_entry_id").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, undone.GetProperty("reversed_at").ValueKind);
        var contribution = (await contributions.ReportDataAsync())[0];
        Assert.Equal(("planned", JsonValueKind.Null), (contribution.GetProperty("status").GetString(), contribution.GetProperty("accrual_id").ValueKind));
        Assert.All((await accruals.ReportDataAsync()).EnumerateArray(), a => Assert.Equal("reversed", a.GetProperty("status").GetString()));
        Assert.Equal(0m, (await shown.ReportDataAsync()).Money("open_rebate"));
        Assert.Equal(HttpStatusCode.Created, rerun.StatusCode);
        Assert.Equal(60m, (await rerun.ReportDataAsync()).Money("delta_amount"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Run_OfANegativeDelta_BooksTheOppositeSidesOfTheLedger()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbRunNegative");
        var accounts = await factory.SeedPostingLedgerAsync(world.Tenant, 2026, DateTime.UtcNow.Year + 2);
        var supplier = await factory.AddContactAsync(world.Tenant, "Negative Supplier");
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-1", Net = 1000m });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await RunAgreementAsync(client, "NEG-1", supplier, accounts);
        using var march = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { period_end = "2026-03-31" });
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-CN", Net = 600m, DocumentType = "TD04" });

        using var april = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { period_end = "2026-04-30" });

        Assert.Equal(50m, (await march.ReportDataAsync()).Money("delta_amount"));
        var run = await april.ReportDataAsync();
        Assert.Equal((400m, 20m, -30m), (run.Money("base_amount"), run.Money("cumulative_rebate"), run.Money("delta_amount")));
        Assert.NotEqual(JsonValueKind.Null, run.GetProperty("journal_entry_id").ValueKind);
    }

    [Fact]
    public async Task Reverse_RefusesARunWhoseAccrualsAreAlreadySettled()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbReverseSettled");
        var supplier = await factory.AddContactAsync(world.Tenant, "Settled Supplier");
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-1", Net = 1000m });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await client.CreateActiveAgreementAsync("RST-1", supplier, "purchase", Start, End);
        using var run = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { period_end = "2026-03-31" });
        var posted = await run.ReportDataAsync();
        using var settle = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/settle", new { });

        using var reverse = await client.PostAsJsonAsync($"{Root}/accrual-runs/{posted.GetProperty("id").GetString()}/reverse", new { reason = "Too late" });

        Assert.Equal(JsonValueKind.Null, posted.GetProperty("journal_entry_id").ValueKind);
        Assert.Equal(HttpStatusCode.Created, settle.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reverse.StatusCode);
        (await reverse.ReadJsonAsync()).AssertErrors("run");
    }

    [Fact]
    public async Task Run_FollowsTheFrequency_RefusesCustomerAgreementsAndInvalidPeriods()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbRunRules");
        var supplier = await factory.AddContactAsync(world.Tenant, "Rules Supplier");
        var customer = await factory.AddContactAsync(world.Tenant, "Rules Customer");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quarterly = await client.CreateActiveAgreementAsync("RUL-1", supplier, "purchase", Start, End, new Dictionary<string, object?>(StringComparer.Ordinal) { ["accrual_frequency"] = "quarterly" });
        var custom = await client.CreateActiveAgreementAsync("RUL-2", supplier, "purchase", Start, End, new Dictionary<string, object?>(StringComparer.Ordinal) { ["accrual_frequency"] = "custom" });
        var sales = await client.CreateActiveAgreementAsync("RUL-3", customer, "sales", Start, End);
        using var draft = await client.PostAsJsonAsync(RebatesTestSupport.Agreements, new { code = "RUL-4", name = "Draft", direction = "purchase", contact_id = supplier, starts_on = Start.Day(), ends_on = End.Day(), tiers = new[] { new { threshold_amount = 0, rate_percent = 1 } } });
        var draftId = (await draft.ReportDataAsync()).GetProperty("id").GetString();

        using var quarter = await client.PostAsJsonAsync($"{Root}/agreements/{quarterly}/accrual-runs", new { period_end = "2026-05-17" });
        using var window = await client.PostAsJsonAsync($"{Root}/agreements/{custom}/accrual-runs", new { period_start = "2026-02-10", period_end = "2026-05-17" });
        using var customRun = await client.PostAsJsonAsync($"{Root}/agreements/{custom}/accrual-runs", new { period_end = "2026-04-30" });
        using var customer422 = await client.PostAsJsonAsync($"{Root}/agreements/{sales}/accrual-runs", new { });
        using var inactive = await client.PostAsJsonAsync($"{Root}/agreements/{draftId}/accrual-runs", new { period_end = "2026-03-31" });
        using var backwards = await client.PostAsJsonAsync($"{Root}/agreements/{quarterly}/accrual-runs", new { period_start = "2026-06-01", period_end = "2026-05-01" });
        using var typed = await client.PostAsJsonAsync($"{Root}/agreements/{quarterly}/accrual-runs", new { period_end = "later" });
        using var unknown = await client.PostAsJsonAsync($"{Root}/agreements/{Guid.NewGuid()}/accrual-runs", new { });
        using var unknownList = await client.GetAtAsync($"{Root}/agreements/{Guid.NewGuid()}/accrual-runs");
        using var outside = await client.PostAsJsonAsync($"{Root}/agreements/{quarterly}/accrual-runs", new { period_end = "2028-01-31" });

        Assert.Equal("2026-04-01", (await quarter.ReportDataAsync()).GetProperty("period_start").GetString());
        Assert.Equal("2026-02-10", (await window.ReportDataAsync()).GetProperty("period_start").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, customRun.StatusCode);
        (await customRun.ReadJsonAsync()).AssertErrors("period_end");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, customer422.StatusCode);
        (await customer422.ReadJsonAsync()).AssertErrors("agreement");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inactive.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        (await backwards.ReadJsonAsync()).AssertErrors("period_start");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownList.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outside.StatusCode);
        (await outside.ReadJsonAsync()).AssertErrors("as_of");
    }

    [Fact]
    public async Task Runs_AreReadableByMembers_ButWritingNeedsAccess_AndCompaniesAreIsolated()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbRunAccess");
        var other = await factory.SeedInvoicingWorldAsync("RbRunOther");
        var supplier = await factory.AddContactAsync(world.Tenant, "Access Supplier");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "RbRunDenied", TenantRoles.Member, "deny:rebates");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var agreement = await client.CreateActiveAgreementAsync("RAC-1", supplier, "purchase", Start, End);
        using var run = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { period_end = "2026-03-31" });
        var runId = (await run.ReportDataAsync()).GetProperty("id").GetString();

        using var readerList = await reader.GetAtAsync($"{Root}/agreements/{agreement}/accrual-runs");
        using var readerRun = await reader.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { });
        using var readerReverse = await reader.PostAsJsonAsync($"{Root}/accrual-runs/{runId}/reverse", new { reason = "No" });
        using var deniedList = await denied.GetAtAsync($"{Root}/agreements/{agreement}/accrual-runs");
        using var anonymousList = await anonymous.GetAtAsync($"{Root}/agreements/{agreement}/accrual-runs");
        using var foreignList = await foreign.GetAtAsync($"{Root}/agreements/{agreement}/accrual-runs");
        using var foreignRun = await foreign.PostAsJsonAsync($"{Root}/agreements/{agreement}/accrual-runs", new { });
        using var foreignReverse = await foreign.PostAsJsonAsync($"{Root}/accrual-runs/{runId}/reverse", new { reason = "No" });

        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRun.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerReverse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignRun.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignReverse.StatusCode);
    }

    private static Task<Guid> RunAgreementAsync(HttpClient client, string code, Guid supplier, IReadOnlyDictionary<string, Guid> accounts) =>
        client.CreateActiveAgreementAsync(
            code,
            supplier,
            "purchase",
            Start,
            End,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["tiers"] = new object[] { new { threshold_amount = 0, rate_percent = 5 } },
                ["accrual_account_id"] = accounts[PostingAccountRoles.Receivables],
                ["income_account_id"] = accounts[PostingAccountRoles.SalesRevenue],
            });
}
