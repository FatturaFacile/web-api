// <copyright file="ContractRegisterContractsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The contracts of the contract register: the list, the creation, one contract, the terms, the renewal, the notice, the lifecycle
/// with its history, the validation, the access and the isolation between companies.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ContractRegisterContractsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Register = "/api/v1/contract-register";

    [Fact]
    public async Task Create_StoresASupplierContractWithItsTerms_AndTheNoticeDeadlineFollows()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcCreate");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "RcCreate-SUP");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(
            Register,
            new { kind = "supplier", counterparty_id = supplier, contract_number = "RC-1", title = "Cleaning", start_date = Day(-10), end_date = Day(100), contract_value = 1200.5m, currency = "CHF", auto_renew = true, notice_period_days = 30, renewal_term_months = 12, alert_days_before = 45 });
        using var plain = await client.PostAsJsonAsync(Register, new { kind = "supplier", counterparty_id = supplier, contract_number = "RC-2", title = "Plain", start_date = Day(0), end_date = Day(10), status = "draft" });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var contract = await created.ReportDataAsync();
        Assert.Equal(("supplier", "RC-1", "Cleaning", supplier.ToString(), "active", "active", true, 30, 12, 45), (contract.GetProperty("kind").GetString(), contract.GetProperty("contract_number").GetString(), contract.GetProperty("title").GetString(), contract.GetProperty("counterparty_id").GetString(), contract.GetProperty("status").GetString(), contract.GetProperty("lifecycle_status").GetString(), contract.GetProperty("auto_renew").GetBoolean(), contract.GetProperty("notice_period_days").GetInt32(), contract.GetProperty("renewal_term_months").GetInt32(), contract.GetProperty("alert_days_before").GetInt32()));
        Assert.Equal(1200.5m, contract.GetProperty("contract_value").GetDecimal());
        Assert.Equal(JsonValueKind.Null, contract.GetProperty("currency").ValueKind);
        Assert.Equal(Day(70), contract.GetProperty("notice_deadline").GetString());
        Assert.Equal(70, contract.GetProperty("days_to_notice_deadline").GetInt32());
        Assert.False(contract.GetProperty("notice_given_late").GetBoolean());
        Assert.Equal(["renewal", "expired", "terminated"], [.. contract.GetProperty("allowed_transitions").EnumerateArray().Select(t => t.GetString()!)]);
        var second = await plain.ReportDataAsync();
        Assert.Equal(("draft", false, 30, 0m), (second.GetProperty("status").GetString(), second.GetProperty("auto_renew").GetBoolean(), second.GetProperty("alert_days_before").GetInt32(), second.GetProperty("contract_value").GetDecimal()));
        Assert.Equal(JsonValueKind.Null, second.GetProperty("notice_deadline").ValueKind);
        Assert.Equal(JsonValueKind.Null, second.GetProperty("days_to_notice_deadline").ValueKind);
        Assert.Equal(["review", "active"], [.. second.GetProperty("allowed_transitions").EnumerateArray().Select(t => t.GetString()!)]);
    }

    [Fact]
    public async Task Create_ValidatesTheForm()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcValidate");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "RcValidate-SUP");
        _ = await factory.AddContractAsync(world.Tenant, supplier, "TAKEN");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var good = new { kind = "supplier", counterparty_id = supplier, contract_number = "OK", title = "t", start_date = Day(0), end_date = Day(5) };

        using var empty = await client.PostAsJsonAsync(Register, new { });
        using var badKind = await client.PostAsJsonAsync(Register, new { kind = "prospect", counterparty_id = supplier, contract_number = "x", title = "t", start_date = Day(0), end_date = Day(5) });
        using var noEnd = await client.PostAsJsonAsync(Register, new { kind = "supplier", counterparty_id = supplier, contract_number = "x", title = "t", start_date = Day(0) });
        using var endBefore = await client.PostAsJsonAsync(Register, new { kind = "supplier", counterparty_id = supplier, contract_number = "x", title = "t", start_date = Day(5), end_date = Day(0) });
        using var taken = await client.PostAsJsonAsync(Register, new { kind = "supplier", counterparty_id = supplier, contract_number = "TAKEN", title = "t", start_date = Day(0), end_date = Day(5) });
        using var stranger = await client.PostAsJsonAsync(Register, new { kind = "supplier", counterparty_id = Guid.NewGuid(), contract_number = "x", title = "t", start_date = Day(0), end_date = Day(5) });
        using var longText = await client.PostAsJsonAsync(Register, new { kind = "supplier", counterparty_id = supplier, contract_number = new string('n', 61), title = new string('t', 181), start_date = Day(0), end_date = Day(5) });
        using var badValue = await client.PostAsJsonAsync(Register, new { kind = "supplier", counterparty_id = supplier, contract_number = "x", title = "t", start_date = Day(0), end_date = Day(5), contract_value = -1, currency = "EU", status = "closed" });
        using var decimals = await client.PostAsJsonAsync(Register, new { kind = "supplier", counterparty_id = supplier, contract_number = "x", title = "t", start_date = Day(0), end_date = Day(5), contract_value = 1.234m });
        using var badTerms = await client.PostAsJsonAsync(Register, new { kind = "supplier", counterparty_id = supplier, contract_number = "x", title = "t", start_date = Day(0), end_date = Day(5), notice_period_days = 3651, renewal_term_months = 0, alert_days_before = -1 });
        using var tooLong = await client.PostAsJsonAsync(Register, new { kind = "supplier", counterparty_id = supplier, contract_number = "x", title = "t", start_date = Day(0), end_date = Day(5), renewal_term_months = 601 });
        using var wrongTypes = await client.PostAsJsonAsync(Register, new { kind = "supplier", counterparty_id = "nope", contract_number = 5, title = "t", start_date = "soon", end_date = Day(5), auto_renew = "maybe", notice_period_days = "x" });
        using var accepted = await client.PostAsJsonAsync(Register, good);

        (await empty.ReadJsonAsync()).AssertErrors("kind", "counterparty_id", "contract_number", "title", "start_date");
        (await badKind.ReadJsonAsync()).AssertErrors("kind");
        (await noEnd.ReadJsonAsync()).AssertErrors("end_date");
        (await endBefore.ReadJsonAsync()).AssertErrors("end_date");
        (await taken.ReadJsonAsync()).AssertErrors("contract_number");
        (await stranger.ReadJsonAsync()).AssertErrors("counterparty_id");
        (await longText.ReadJsonAsync()).AssertErrors("contract_number", "title");
        (await badValue.ReadJsonAsync()).AssertErrors("contract_value", "currency", "status");
        (await decimals.ReadJsonAsync()).AssertErrors("contract_value");
        (await badTerms.ReadJsonAsync()).AssertErrors("notice_period_days", "renewal_term_months", "alert_days_before");
        (await tooLong.ReadJsonAsync()).AssertErrors("renewal_term_months");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("counterparty_id", "contract_number", "start_date", "auto_renew", "notice_period_days");
        Assert.Equal(HttpStatusCode.Created, accepted.StatusCode);
    }

    [Fact]
    public async Task Create_ForACustomerContract_Answers404()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcCustomer");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var customer = await client.PostAsJsonAsync(Register, new { kind = "customer", counterparty_id = Guid.NewGuid(), contract_number = "C-1", title = "t", start_date = Day(0) });

        Assert.Equal(HttpStatusCode.NotFound, customer.StatusCode);
        Assert.Equal("contract_register_customer_pending", (await customer.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Index_ListsTheContractsSoonestEndFirst_WithTheLegacyFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcIndex");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "RcIndex-SUP");
        _ = await factory.AddContractAsync(world.Tenant, supplier, "IDX-LATE", endOffset: 200);
        _ = await factory.AddContractAsync(world.Tenant, supplier, "IDX-SOON", endOffset: 20, configure: c => c.ChangeStatus("active"));
        _ = await factory.AddContractAsync(world.Tenant, supplier, "IDX-MID", endOffset: 90);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var all = await NumbersAsync(client, string.Empty);
        var supplierOnly = await NumbersAsync(client, "?kind=supplier");
        var customerOnly = await NumbersAsync(client, "?kind=customer");
        var active = await NumbersAsync(client, "?status=active");
        var found = await NumbersAsync(client, "?search=idx-mi");
        var byTitle = await NumbersAsync(client, "?search=master");
        var expiring = await NumbersAsync(client, "?expiring_within_days=30");
        var everything = await NumbersAsync(client, "?expiring_within_days=0");
        var notANumber = await NumbersAsync(client, "?expiring_within_days=soon");
        using var paged = await client.GetAtAsync(Register + "?per_page=2&page=2");

        Assert.Equal(["IDX-SOON", "IDX-MID", "IDX-LATE"], all);
        Assert.Equal(all, supplierOnly);
        Assert.Empty(customerOnly);
        Assert.Equal(["IDX-SOON"], active);
        Assert.Equal(["IDX-MID"], found);
        Assert.Equal(all, byTitle);
        Assert.Equal(["IDX-SOON"], expiring);
        Assert.Equal(all, everything);
        Assert.Equal(all, notANumber);
        var page = await paged.ReadJsonAsync();
        Assert.Equal(1, page.GetProperty("data").GetArrayLength());
        Assert.Equal(3, page.GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Show_ReturnsAContract_AndRefusesUnknownAndCustomerContracts()
    {
        var (world, _, contract) = await SeedAsync("RcShow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var shown = await client.GetAtAsync($"{Register}/supplier/{contract}");
        using var unknown = await client.GetAtAsync($"{Register}/supplier/{Guid.NewGuid()}");
        using var customer = await client.GetAtAsync($"{Register}/customer/{contract}");
        using var badKind = await client.GetAtAsync($"{Register}/prospect/{contract}");

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(contract.ToString(), (await shown.ReportDataAsync()).Id());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, customer.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, badKind.StatusCode);
    }

    [Fact]
    public async Task Show_FlagsALateNotice_AndAStatusOutsideTheLifecycle()
    {
        var (world, _, contract) = await SeedAsync("RcShowLate", c =>
        {
            c.ChangeStatus("active");
            c.SetRenewalTerms(autoRenew: true, noticePeriodDays: 400, renewalTermMonths: null, alertDaysBefore: 30);
            c.RecordNotice(DateTime.UtcNow);
        });
        var (_, _, closed) = await SeedAsync("RcShowClosed", c => c.ChangeStatus("closed"), world);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var late = await client.GetAtAsync($"{Register}/supplier/{contract}");
        using var outside = await client.GetAtAsync($"{Register}/supplier/{closed}");

        var lateData = await late.ReportDataAsync();
        Assert.True(lateData.GetProperty("notice_given_late").GetBoolean());
        Assert.True(lateData.GetProperty("days_to_notice_deadline").GetInt32() < 0);
        var outsideData = await outside.ReportDataAsync();
        Assert.Equal(JsonValueKind.Null, outsideData.GetProperty("lifecycle_status").ValueKind);
        Assert.Equal(0, outsideData.GetProperty("allowed_transitions").GetArrayLength());
    }

    [Fact]
    public async Task Terms_ChangesWhatIsSent_AndMovesTheNoticeDeadline()
    {
        var (world, _, contract) = await SeedAsync("RcTerms", c => c.SetRenewalTerms(autoRenew: true, noticePeriodDays: 30, renewalTermMonths: 6, alertDaysBefore: 20));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var partial = await client.PutAsJsonAsync($"{Register}/supplier/{contract}/terms", new { notice_period_days = 60 });
        using var cleared = await client.PutAsJsonAsync($"{Register}/supplier/{contract}/terms", new { auto_renew = false, notice_period_days = (int?)null, renewal_term_months = (int?)null, alert_days_before = 5 });
        using var empty = await client.PutAsJsonAsync($"{Register}/supplier/{contract}/terms", new { });

        var first = await partial.ReportDataAsync();
        Assert.Equal((true, 60, 6, 20, Day(240)), (first.GetProperty("auto_renew").GetBoolean(), first.GetProperty("notice_period_days").GetInt32(), first.GetProperty("renewal_term_months").GetInt32(), first.GetProperty("alert_days_before").GetInt32(), first.GetProperty("notice_deadline").GetString()));
        var second = await cleared.ReportDataAsync();
        Assert.Equal((false, 5), (second.GetProperty("auto_renew").GetBoolean(), second.GetProperty("alert_days_before").GetInt32()));
        Assert.Equal(JsonValueKind.Null, second.GetProperty("notice_period_days").ValueKind);
        Assert.Equal(JsonValueKind.Null, second.GetProperty("notice_deadline").ValueKind);
        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
    }

    [Fact]
    public async Task Terms_ValidateTheForm_AndRefuseUnknownContracts()
    {
        var (world, _, contract) = await SeedAsync("RcTermsGuard");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var range = await client.PutAsJsonAsync($"{Register}/supplier/{contract}/terms", new { notice_period_days = -1, renewal_term_months = 0, alert_days_before = 4000 });
        using var nulls = await client.PutAsJsonAsync($"{Register}/supplier/{contract}/terms", new { auto_renew = (bool?)null, alert_days_before = (int?)null });
        using var types = await client.PutAsJsonAsync($"{Register}/supplier/{contract}/terms", new { auto_renew = "yes", notice_period_days = "x" });
        using var unknown = await client.PutAsJsonAsync($"{Register}/supplier/{Guid.NewGuid()}/terms", new { auto_renew = true });
        using var customer = await client.PutAsJsonAsync($"{Register}/customer/{contract}/terms", new { auto_renew = true });

        (await range.ReadJsonAsync()).AssertErrors("notice_period_days", "renewal_term_months", "alert_days_before");
        (await nulls.ReadJsonAsync()).AssertErrors("auto_renew", "alert_days_before");
        (await types.ReadJsonAsync()).AssertErrors("auto_renew", "notice_period_days");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, customer.StatusCode);
    }

    [Fact]
    public async Task Renew_ExtendsByTheTermOrToADate_RecordsIt_AndClearsTheNotice()
    {
        var (world, _, contract) = await SeedAsync("RcRenew", c =>
        {
            c.ChangeStatus("active");
            c.SetRenewalTerms(autoRenew: false, noticePeriodDays: 10, renewalTermMonths: 3, alertDaysBefore: 30);
            c.RecordNotice(DateTime.UtcNow);
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var end = await EndOfAsync(contract);

        using var byTerm = await client.PostAsJsonAsync($"{Register}/supplier/{contract}/renew", new { });
        using var noBody = await client.PostAsync(new Uri($"{Register}/supplier/{contract}/renew", UriKind.Relative), content: null);
        using var toDate = await client.PostAsJsonAsync($"{Register}/supplier/{contract}/renew", new { new_end_date = end.AddYears(2).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });

        var first = await byTerm.ReportDataAsync();
        Assert.Equal(end.AddMonths(3).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), first.GetProperty("end_date").GetString());
        Assert.Equal(JsonValueKind.Null, first.GetProperty("notice_given_at").ValueKind);
        Assert.Equal(HttpStatusCode.OK, noBody.StatusCode);
        Assert.Equal(end.AddYears(2).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), (await toDate.ReportDataAsync()).GetProperty("end_date").GetString());
        var renewals = await factory.InGlobalScopeAsync(async ctx => await ctx.Set<ContractRenewal>().IgnoreQueryFilters().AsNoTracking().Where(r => r.ContractId == contract).OrderBy(r => r.NewEndDate).ToListAsync());
        Assert.Equal(3, renewals.Count);
        Assert.All(renewals, r => Assert.Equal(("supplier", ContractRenewal.ManualMode), (r.ContractKind, r.Mode)));
        Assert.Equal(end, renewals[0].PreviousEndDate);
    }

    [Fact]
    public async Task Renew_PutsARenewalOrExpiredContractBackInForce_AndKeepsTheHistory()
    {
        var (world, _, renewal) = await SeedAsync("RcRenewBack", c => c.ChangeStatus("renewal"));
        var (_, _, expired) = await SeedAsync("RcRenewExpired", ExpiredWithTerm, world);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<SupplierContract>().IgnoreQueryFilters().SingleAsync(c => c.Id == renewal);
            row.SetRenewalTerms(autoRenew: false, noticePeriodDays: null, renewalTermMonths: 6, alertDaysBefore: 30);
            return await ctx.SaveChangesAsync();
        });

        using var first = await client.PostAsJsonAsync($"{Register}/supplier/{renewal}/renew", new { });
        using var second = await client.PostAsJsonAsync($"{Register}/supplier/{expired}/renew", new { });
        using var history = await client.GetAtAsync($"{Register}/supplier/{renewal}/history");

        Assert.Equal("active", (await first.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal("active", (await second.ReportDataAsync()).GetProperty("status").GetString());
        var entries = (await history.ReportDataAsync()).EnumerateArray().ToArray();
        Assert.Single(entries);
        Assert.Equal(("renewal", "active"), (entries[0].GetProperty("from_status").GetString(), entries[0].GetProperty("to_status").GetString()));
        Assert.StartsWith("Renewed until ", entries[0].GetProperty("reason").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Renew_RefusesWhatCannotBeRenewed()
    {
        var (world, _, draft) = await SeedAsync("RcRenewGuard");
        var (_, _, terminated) = await SeedAsync("RcRenewTerminated", c => c.ChangeStatus("terminated"), world);
        var (_, _, noTerm) = await SeedAsync("RcRenewNoTerm", c => c.ChangeStatus("active"), world);
        var (_, _, earlier) = await SeedAsync("RcRenewEarlier", c => c.ChangeStatus("active"), world);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var draftResponse = await client.PostAsJsonAsync($"{Register}/supplier/{draft}/renew", new { new_end_date = Day(400) });
        using var terminatedResponse = await client.PostAsJsonAsync($"{Register}/supplier/{terminated}/renew", new { new_end_date = Day(400) });
        using var noTermResponse = await client.PostAsJsonAsync($"{Register}/supplier/{noTerm}/renew", new { });
        using var earlierResponse = await client.PostAsJsonAsync($"{Register}/supplier/{earlier}/renew", new { new_end_date = Day(10) });
        using var badDate = await client.PostAsJsonAsync($"{Register}/supplier/{earlier}/renew", new { new_end_date = "later" });
        using var unknown = await client.PostAsJsonAsync($"{Register}/supplier/{Guid.NewGuid()}/renew", new { });

        Assert.Equal("contract_register_renew_status", (await draftResponse.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("contract_register_renew_status", (await terminatedResponse.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("contract_register_renew_no_term", (await noTermResponse.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("contract_register_renew_end_after", (await earlierResponse.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Conflict, draftResponse.StatusCode);
        (await badDate.ReadJsonAsync()).AssertErrors("new_end_date");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Notice_RecordsTheDay_DefaultsToNow_AndRefusesTheFuture()
    {
        var (world, _, contract) = await SeedAsync("RcNotice", c =>
        {
            c.ChangeStatus("active");

            // The contract ends in 300 days, so the last day to give notice was yesterday
            c.SetRenewalTerms(autoRenew: true, noticePeriodDays: 301, renewalTermMonths: null, alertDaysBefore: 30);
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var onTime = await client.PostAsJsonAsync($"{Register}/supplier/{contract}/notice", new { notice_given_at = Day(-1) });
        using var late = await client.PostAsJsonAsync($"{Register}/supplier/{contract}/notice", new { });
        using var noBody = await client.PostAsync(new Uri($"{Register}/supplier/{contract}/notice", UriKind.Relative), content: null);
        using var future = await client.PostAsJsonAsync($"{Register}/supplier/{contract}/notice", new { notice_given_at = Day(5) });
        using var invalid = await client.PostAsJsonAsync($"{Register}/supplier/{contract}/notice", new { notice_given_at = "yesterday" });
        using var unknown = await client.PostAsJsonAsync($"{Register}/supplier/{Guid.NewGuid()}/notice", new { });

        Assert.False((await onTime.ReportDataAsync()).GetProperty("notice_given_late").GetBoolean());
        Assert.True((await late.ReportDataAsync()).GetProperty("notice_given_late").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, noBody.StatusCode);
        (await future.ReadJsonAsync()).AssertErrors("notice_given_at");
        (await invalid.ReadJsonAsync()).AssertErrors("notice_given_at");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Transition_MovesAlongTheLifecycle_AndKeepsTheHistoryNewestFirst()
    {
        var (world, _, contract) = await SeedAsync("RcTransition");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var review = await client.PostAsJsonAsync($"{Register}/supplier/{contract}/transition", new { status = "review", reason = "Legal check" });
        using var active = await client.PostAsJsonAsync($"{Register}/supplier/{contract}/transition", new { status = "active" });
        using var renewal = await client.PostAsJsonAsync($"{Register}/supplier/{contract}/transition", new { status = "renewal" });
        using var history = await client.GetAtAsync($"{Register}/supplier/{contract}/history");

        Assert.Equal("review", (await review.ReportDataAsync()).GetProperty("lifecycle_status").GetString());
        Assert.Equal("active", (await active.ReportDataAsync()).GetProperty("status").GetString());
        var current = await renewal.ReportDataAsync();
        Assert.Equal("renewal", current.GetProperty("status").GetString());
        Assert.Equal(["active", "expired", "terminated"], [.. current.GetProperty("allowed_transitions").EnumerateArray().Select(t => t.GetString()!)]);
        var entries = (await history.ReportDataAsync()).EnumerateArray().Select(e => (e.GetProperty("from_status").GetString(), e.GetProperty("to_status").GetString())).ToArray();
        Assert.Equal([("active", "renewal"), ("review", "active"), ("draft", "review")], entries);
        var firstReason = (await (await client.GetAtAsync($"{Register}/supplier/{contract}/history")).ReportDataAsync()).EnumerateArray().Last();
        Assert.Equal("Legal check", firstReason.GetProperty("reason").GetString());
        Assert.NotEqual(JsonValueKind.Null, firstReason.GetProperty("changed_by").ValueKind);
    }

    [Fact]
    public async Task Transition_RefusesWhatTheLifecycleDoesNotAllow()
    {
        var (world, _, draft) = await SeedAsync("RcTransitionGuard");
        var (_, _, locked) = await SeedAsync("RcTransitionLocked", c => c.SetLocked(true), world);
        var (_, _, closed) = await SeedAsync("RcTransitionClosed", c => c.ChangeStatus("closed"), world);
        var (_, _, ended) = await SeedAsync("RcTransitionEnded", c => c.SetPeriod(DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-60)), DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-5))), world);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await client.PostAsJsonAsync($"{Register}/supplier/{draft}/transition", new { status = "renewal" });
        using var lockedResponse = await client.PostAsJsonAsync($"{Register}/supplier/{locked}/transition", new { status = "active" });
        using var outside = await client.PostAsJsonAsync($"{Register}/supplier/{closed}/transition", new { status = "active" });
        using var passed = await client.PostAsJsonAsync($"{Register}/supplier/{ended}/transition", new { status = "active" });
        using var toReview = await client.PostAsJsonAsync($"{Register}/supplier/{ended}/transition", new { status = "review" });
        using var empty = await client.PostAsJsonAsync($"{Register}/supplier/{draft}/transition", new { });
        using var unknownStatus = await client.PostAsJsonAsync($"{Register}/supplier/{draft}/transition", new { status = "frozen", reason = new string('r', 1001) });
        using var noReason = await client.PostAsJsonAsync($"{Register}/supplier/{draft}/transition", new { status = "terminated" });
        using var unknown = await client.PostAsJsonAsync($"{Register}/supplier/{Guid.NewGuid()}/transition", new { status = "active" });

        Assert.Equal("contract_register_transition_invalid", (await invalid.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("contract_register_locked_by_workflow", (await lockedResponse.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("contract_register_status_outside", (await outside.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("contract_register_end_date_passed", (await passed.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, toReview.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("status");
        (await unknownStatus.ReadJsonAsync()).AssertErrors("status", "reason");
        (await noReason.ReadJsonAsync()).AssertErrors("reason");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Transition_ToTerminated_IsReservedToTheRolesThatMayTerminate()
    {
        var (world, _, contract) = await SeedAsync("RcTerminate", c => c.ChangeStatus("active"));
        var (_, _, other) = await SeedAsync("RcTerminateOther", c => c.ChangeStatus("active"), world);
        var (_, _, third) = await SeedAsync("RcTerminateThird", c => c.ChangeStatus("active"), world);
        var (_, salesEmail) = await factory.AddMemberAsync(world.Tenant, "RcSales", "sales_manager");
        var (_, buyerEmail) = await factory.AddMemberAsync(world.Tenant, "RcBuyer", "procurement_manager");
        using var sales = await factory.CreateBearerClientAsync(salesEmail);
        using var buyer = await factory.CreateBearerClientAsync(buyerEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { status = "terminated", reason = "Breach of contract" };

        using var refused = await sales.PostAsJsonAsync($"{Register}/supplier/{contract}/transition", body);
        using var byBuyer = await buyer.PostAsJsonAsync($"{Register}/supplier/{other}/transition", body);
        using var byOwner = await owner.PostAsJsonAsync($"{Register}/supplier/{third}/transition", body);
        using var final = await owner.PostAsJsonAsync($"{Register}/supplier/{third}/transition", new { status = "active" });

        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        Assert.Equal(HttpStatusCode.OK, byBuyer.StatusCode);
        Assert.Equal(HttpStatusCode.OK, byOwner.StatusCode);
        Assert.Equal("terminated", (await byOwner.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, final.StatusCode);
    }

    [Fact]
    public async Task History_IsEmptyForANewContract_AndRefusesUnknownContracts()
    {
        var (world, _, contract) = await SeedAsync("RcHistory");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var none = await client.GetAtAsync($"{Register}/supplier/{contract}/history");
        using var unknown = await client.GetAtAsync($"{Register}/supplier/{Guid.NewGuid()}/history");
        using var customer = await client.GetAtAsync($"{Register}/customer/{contract}/history");

        Assert.Equal(0, (await none.ReportDataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, customer.StatusCode);
    }

    [Fact]
    public async Task Contracts_AreIsolatedBetweenCompanies()
    {
        var (world, _, contract) = await SeedAsync("RcIsolation");
        var (other, _, foreign) = await SeedAsync("RcIsolationOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var show = await client.GetAtAsync($"{Register}/supplier/{foreign}");
        using var terms = await client.PutAsJsonAsync($"{Register}/supplier/{foreign}/terms", new { auto_renew = true });
        using var transition = await client.PostAsJsonAsync($"{Register}/supplier/{foreign}/transition", new { status = "active" });
        var numbers = await NumbersAsync(client, string.Empty);

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, terms.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, transition.StatusCode);
        Assert.Equal(["RcIsolation-1"], numbers);
        Assert.NotEqual(world.Tenant, other.Tenant);
        Assert.NotEqual(contract, foreign);
    }

    [Fact]
    public async Task Contracts_NeedAccessToTheContractsModule()
    {
        var (world, supplier, contract) = await SeedAsync("RcAccess");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "RcMember", TenantRoles.Member);
        using var member = await factory.CreateBearerClientAsync(memberEmail);

        // Only the contract managers see the register: the grant opens it for reading without opening any write
        var (_, readerEmail) = await factory.AddMemberAsync(world.Tenant, "RcReader", TenantRoles.Member, "contracts.read");
        using var reader = await factory.CreateBearerClientAsync(readerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var form = new { kind = "supplier", counterparty_id = supplier, contract_number = "RcAccess-X", title = "t", start_date = Day(0), end_date = Day(5) };

        using var memberList = await member.GetAtAsync(Register);
        using var memberShow = await member.GetAtAsync($"{Register}/supplier/{contract}");
        using var readerList = await reader.GetAtAsync(Register);
        using var readerShow = await reader.GetAtAsync($"{Register}/supplier/{contract}");
        using var readerHistory = await reader.GetAtAsync($"{Register}/supplier/{contract}/history");
        using var readerCreate = await reader.PostAsJsonAsync(Register, form);
        using var readerTerms = await reader.PutAsJsonAsync($"{Register}/supplier/{contract}/terms", new { auto_renew = true });
        using var readerRenew = await reader.PostAsJsonAsync($"{Register}/supplier/{contract}/renew", new { });
        using var readerNotice = await reader.PostAsJsonAsync($"{Register}/supplier/{contract}/notice", new { });
        using var readerTransition = await reader.PostAsJsonAsync($"{Register}/supplier/{contract}/transition", new { status = "active" });
        using var anonymousList = await anonymous.GetAtAsync(Register);

        Assert.Equal(HttpStatusCode.Forbidden, memberList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberShow.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerHistory.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerTerms.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRenew.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerNotice.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerTransition.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_StoresTheContractOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("RcIdempotent");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "RcIdempotent-SUP");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "rc-" + Guid.NewGuid().ToString("N");
        var body = new { kind = "supplier", counterparty_id = supplier, contract_number = "ONCE", title = "t", start_date = Day(0), end_date = Day(5) };

        using var first = await client.PostIdempotentAsync(Register, body, key);
        using var replay = await client.PostIdempotentAsync(Register, body, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal(["ONCE"], await NumbersAsync(client, string.Empty));
    }

    private static void ExpiredWithTerm(SupplierContract contract)
    {
        contract.ChangeStatus("expired");
        contract.SetRenewalTerms(autoRenew: false, noticePeriodDays: null, renewalTermMonths: 1, alertDaysBefore: 30);
    }

    private static string Day(int offset) => DateOnly.FromDateTime(DateTime.UtcNow.AddDays(offset)).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static async Task<string[]> NumbersAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Register + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(row => row.GetProperty("contract_number").GetString()!)];
    }

    private async Task<DateOnly> EndOfAsync(Guid contract) =>
        await factory.InGlobalScopeAsync(async ctx => (await ctx.Set<SupplierContract>().IgnoreQueryFilters().AsNoTracking().SingleAsync(c => c.Id == contract)).EndsAt);

    private async Task<(CatalogWorld World, Guid Supplier, Guid Contract)> SeedAsync(string name, Action<SupplierContract>? configure = null, CatalogWorld? world = null)
    {
        var seeded = world ?? await factory.SeedInvoicingWorldAsync(name);
        var supplier = await factory.AddSupplierAsync(seeded.Tenant, name + "-SUP");
        var contract = await factory.AddContractAsync(seeded.Tenant, supplier, name + "-1", configure: configure);
        return (seeded, supplier, contract);
    }
}
