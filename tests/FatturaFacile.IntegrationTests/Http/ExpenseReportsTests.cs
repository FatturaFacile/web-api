// <copyright file="ExpenseReportsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The expense reports of expense management over HTTP: reports, workflow, payouts and receipts.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ExpenseReportsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = ExpenseTestSupport.Root;
    private const string ReceiptText = "Trattoria da Mario\nP.IVA 01234567890\nVia Roma 1\n12/03/2028\nCoperto 2.00\nIVA 10% 4,55\nTOTALE EUR 50,00\n";

    /// <summary>A report is opened as a numbered draft: members open their own, managers open one for an employee.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_OpensNumberedDrafts()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReportStore");
        await factory.SetCountryAsync(world.Tenant, "IT", "EUR");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var costCenter = Guid.NewGuid();
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await member.PostAsJsonAsync(Root + "/reports", new { title = "  Fair  ", period_start = "2028-03-01", period_end = "2028-03-10", cost_center_id = costCenter, employee_id = world.Owner });
        using var second = await member.PostAsJsonAsync(Root + "/reports", new { period_start = "2028-03-11", period_end = "2028-03-11", currency = "chf" });
        using var behalf = await owner.PostAsJsonAsync(Root + "/reports", new { period_start = "2028-04-01", period_end = "2028-04-30", employee_id = memberId });
        var one = (await first.ReadJsonAsync()).GetProperty("data");
        var two = (await second.ReadJsonAsync()).GetProperty("data");
        var three = (await behalf.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("ER-2028-0001", one.GetProperty("report_number").GetString());
        Assert.Equal("Fair", one.GetProperty("title").GetString());
        Assert.Equal("draft", one.GetProperty("status").GetString());
        Assert.Equal("EUR", one.GetProperty("currency").GetString());
        Assert.Equal("IT", one.GetProperty("jurisdiction").GetString());
        Assert.Equal(memberId.ToString(), one.GetProperty("user_id").GetString());
        Assert.Equal(JsonValueKind.Null, one.GetProperty("employee_id").ValueKind);
        Assert.Equal(costCenter.ToString(), one.GetProperty("cost_center_id").GetString());
        Assert.Equal(memberId.ToString(), one.GetProperty("employee").GetProperty("id").GetString());
        Assert.Equal("2028-03-01", one.GetProperty("period_start").GetString());
        Assert.True(one.GetProperty("abilities").GetProperty("update").GetBoolean());
        Assert.False(one.GetProperty("abilities").GetProperty("approve").GetBoolean());
        Assert.Equal(0, one.GetProperty("lines").GetArrayLength());
        Assert.Equal("created", Assert.Single(one.GetProperty("audit").EnumerateArray()).GetProperty("action").GetString());
        Assert.Equal("ER-2028-0002", two.GetProperty("report_number").GetString());
        Assert.Equal("CHF", two.GetProperty("currency").GetString());
        Assert.Equal(memberId.ToString(), three.GetProperty("user_id").GetString());
        Assert.Equal(memberId.ToString(), three.GetProperty("employee_id").GetString());
        Assert.Equal("ER-2028-0003", three.GetProperty("report_number").GetString());
    }

    /// <summary>A report needs its period; the other fields are limited, the employee must belong to the company and writers only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_RejectsInvalidRequests()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReportStoreInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var empty = await owner.PostAsJsonAsync(Root + "/reports", new { });
        using var reversed = await owner.PostAsJsonAsync(Root + "/reports", new { period_start = "2028-03-10", period_end = "2028-03-01" });
        using var limits = await owner.PostAsJsonAsync(Root + "/reports", new { title = new string('t', 201), period_start = "2028-03-01", period_end = "2028-03-02", currency = "EU", employee_id = Guid.Empty, cost_center_id = Guid.Empty });
        using var types = await owner.PostAsJsonAsync(Root + "/reports", new { period_start = "soon", period_end = 5, employee_id = "x" });
        using var stranger = await owner.PostAsJsonAsync(Root + "/reports", new { period_start = "2028-03-01", period_end = "2028-03-02", employee_id = Guid.NewGuid() });
        using var denied = await reader.PostAsJsonAsync(Root + "/reports", new { period_start = "2028-03-01", period_end = "2028-03-02" });
        using var unauthorized = await anonymous.PostAsJsonAsync(Root + "/reports", new { period_start = "2028-03-01", period_end = "2028-03-02" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("period_start"));
        Assert.True(emptyBody.HasError("period_end"));
        Assert.True((await reversed.ReadJsonAsync()).HasError("period_end"));
        var limitBody = await limits.ReadJsonAsync();
        foreach (var key in new[] { "title", "currency", "employee_id", "cost_center_id" })
        {
            Assert.True(limitBody.HasError(key), key);
        }

        var typeBody = await types.ReadJsonAsync();
        Assert.True(typeBody.HasError("period_start"));
        Assert.True(typeBody.HasError("period_end"));
        Assert.True(typeBody.HasError("employee_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.True((await stranger.ReadJsonAsync()).HasError("employee_id"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>Members list their own reports, managers every report; the list is filtered, paged and checked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Index_ListsByViewer_AndFilters()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReportIndex");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var older = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0001", periodStart: new DateOnly(2028, 1, 1));
        var newer = await factory.SeedReportAsync(world.Tenant, memberId, "submitted", number: "ER-2028-0002", periodStart: new DateOnly(2028, 5, 1));
        var foreign = await factory.SeedReportAsync(world.Tenant, world.Owner, "approved", number: "ER-2028-0003", periodStart: new DateOnly(2028, 3, 1));
        _ = await factory.SeedLineAsync(world.Tenant, newer, violationsJson: /*lang=json,strict*/ """[{"code":"receipt_required","severity":"blocking","params":{}},{"code":"x","severity":"warning","params":{}}]""");
        _ = await factory.SeedLineAsync(world.Tenant, newer, merchant: "Bar");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var own = await RowsAsync(member, Root + "/reports");
        var all = await RowsAsync(owner, Root + "/reports");
        var byStatus = await RowsAsync(owner, Root + "/reports?status=approved");
        var byEmployee = await RowsAsync(owner, Root + $"/reports?employee_id={memberId}");
        var byText = await RowsAsync(owner, Root + "/reports?q=0002");
        var byPeriod = await RowsAsync(owner, Root + "/reports?period_from=2028-02-01&period_to=2028-04-01");
        var paged = await (await owner.GetAsync(Root + "/reports?per_page=1&page=2")).ReadJsonAsync();

        Assert.Equal([newer.ToString(), older.ToString()], own.Select(x => x.GetProperty("id").GetString()));
        Assert.Equal([newer.ToString(), foreign.ToString(), older.ToString()], all.Select(x => x.GetProperty("id").GetString()));
        Assert.Equal(foreign.ToString(), Assert.Single(byStatus).GetProperty("id").GetString());
        Assert.Equal(2, byEmployee.Length);
        Assert.Equal(newer.ToString(), Assert.Single(byText).GetProperty("id").GetString());
        Assert.Equal(foreign.ToString(), Assert.Single(byPeriod).GetProperty("id").GetString());
        var summary = all[0];
        Assert.Equal(1, summary.GetProperty("violations_count").GetInt32());
        Assert.Equal(1, summary.GetProperty("blocking_violations_count").GetInt32());
        Assert.Equal(JsonValueKind.Null, summary.GetProperty("lines").ValueKind);
        Assert.True(summary.GetProperty("employee").GetProperty("name").GetString()!.Length > 0);
        Assert.Equal(2, paged.GetProperty("meta").GetProperty("current_page").GetInt32());
        Assert.Equal(1, paged.GetProperty("data").GetArrayLength());

        using var badStatus = await owner.GetAsync(Root + "/reports?status=bogus");
        using var badEmployee = await owner.GetAsync(Root + "/reports?employee_id=nope");
        using var badDate = await owner.GetAsync(Root + "/reports?period_from=soon");
        using var longText = await owner.GetAsync(Root + "/reports?q=" + new string('q', 101));
        using var values = await owner.GetAsync(Root + "/reports?values=status");
        Assert.True((await badStatus.ReadJsonAsync()).HasError("status"));
        Assert.True((await badEmployee.ReadJsonAsync()).HasError("employee_id"));
        Assert.True((await badDate.ReadJsonAsync()).HasError("period_from"));
        Assert.True((await longText.ReadJsonAsync()).HasError("q"));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    /// <summary>A report is shown whole to its owner and to the managers; other members and other companies do not see it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Show_ReturnsTheWholeReport()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReportShow");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var report = await factory.SeedReportAsync(world.Tenant, memberId, "submitted", number: "ER-2028-0001", total: 100m);
        var other = await factory.SeedReportAsync(world.Tenant, world.Owner, number: "ER-2028-0002");
        var line = await factory.SeedLineAsync(world.Tenant, report, 100m, violationsJson: /*lang=json,strict*/ """[{"code":"receipt_required","severity":"blocking","params":{"limit":"25.00"}}]""");
        await factory.SeedPerDiemAsync(world.Tenant, report, 10m);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var accountant = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);

        using var response = await member.GetAsync($"{Root}/reports/{report}");
        using var asOwner = await owner.GetAsync($"{Root}/reports/{report}");
        using var asAccountant = await accountant.GetAsync($"{Root}/reports/{report}");
        using var foreign = await member.GetAsync($"{Root}/reports/{other}");
        using var missing = await member.GetAsync($"{Root}/reports/{Guid.NewGuid()}");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var ownerAbilities = (await asOwner.ReadJsonAsync()).GetProperty("data").GetProperty("abilities");
        var accountantAbilities = (await asAccountant.ReadJsonAsync()).GetProperty("data").GetProperty("abilities");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("submitted", data.GetProperty("status").GetString());
        Assert.Equal(100m, data.GetProperty("total_amount").AsDecimal());
        var row = Assert.Single(data.GetProperty("lines").EnumerateArray());
        Assert.Equal(line.ToString(), row.GetProperty("id").GetString());
        Assert.Equal("meals", row.GetProperty("category").GetProperty("code").GetString());
        Assert.Equal("expenseManagement.category.meals", row.GetProperty("category").GetProperty("name_key").GetString());
        Assert.False(row.GetProperty("has_receipt").GetBoolean());
        Assert.Equal("receipt_required", Assert.Single(row.GetProperty("policy_violations").EnumerateArray()).GetProperty("code").GetString());
        Assert.Equal("IT", Assert.Single(data.GetProperty("per_diems").EnumerateArray()).GetProperty("country_code").GetString());
        Assert.Equal(0, data.GetProperty("audit").GetArrayLength());
        Assert.Equal(0, data.GetProperty("payouts").GetArrayLength());
        Assert.Equal(1, data.GetProperty("blocking_violations_count").GetInt32());
        Assert.False(data.GetProperty("abilities").GetProperty("update").GetBoolean());
        Assert.True(ownerAbilities.GetProperty("approve").GetBoolean());
        Assert.False(ownerAbilities.GetProperty("settle").GetBoolean());
        Assert.True(accountantAbilities.GetProperty("approve").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, asOwner.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>A draft or rejected report is edited; a field that is not sent keeps its value; others are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Update_EditsDraftsOnly()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReportUpdate");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var draft = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0001");
        var rejected = await factory.SeedReportAsync(world.Tenant, memberId, "rejected", number: "ER-2028-0002");
        var sent = await factory.SeedReportAsync(world.Tenant, memberId, "submitted", number: "ER-2028-0003");
        var foreign = await factory.SeedReportAsync(world.Tenant, world.Owner, number: "ER-2028-0004");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var edited = await member.PutAsJsonAsync($"{Root}/reports/{draft}", new { title = "New", period_end = "2028-04-01", currency = "chf", cost_center_id = Guid.NewGuid(), employee_id = world.Owner });
        using var cleared = await member.PutAsJsonAsync($"{Root}/reports/{draft}", new { title = " " });
        using var again = await member.PutAsJsonAsync($"{Root}/reports/{rejected}", new { });
        using var reassigned = await owner.PutAsJsonAsync($"{Root}/reports/{foreign}", new { employee_id = memberId });
        using var stranger = await owner.PutAsJsonAsync($"{Root}/reports/{foreign}", new { employee_id = Guid.NewGuid() });
        using var reversed = await member.PutAsJsonAsync($"{Root}/reports/{draft}", new { period_end = "2028-02-01" });
        using var invalid = await member.PutAsJsonAsync($"{Root}/reports/{draft}", new { title = new string('t', 201), currency = "EU" });
        using var locked = await member.PutAsJsonAsync($"{Root}/reports/{sent}", new { title = "x" });
        using var notMine = await member.PutAsJsonAsync($"{Root}/reports/{Guid.NewGuid()}", new { title = "x" });
        var data = (await edited.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, edited.StatusCode);
        Assert.Equal("New", data.GetProperty("title").GetString());
        Assert.Equal("2028-03-01", data.GetProperty("period_start").GetString());
        Assert.Equal("2028-04-01", data.GetProperty("period_end").GetString());
        Assert.Equal("CHF", data.GetProperty("currency").GetString());
        Assert.Equal(memberId.ToString(), data.GetProperty("user_id").GetString());
        Assert.Equal("updated", Assert.Single(data.GetProperty("audit").EnumerateArray()).GetProperty("action").GetString());
        // A blank title is not sent, as in the original: the stored one is kept
        Assert.Equal("New", (await cleared.ReadJsonAsync()).GetProperty("data").GetProperty("title").GetString());
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(memberId.ToString(), (await reassigned.ReadJsonAsync()).GetProperty("data").GetProperty("user_id").GetString());
        Assert.True((await stranger.ReadJsonAsync()).HasError("employee_id"));
        Assert.True((await reversed.ReadJsonAsync()).HasError("period_end"));
        var invalidBody = await invalid.ReadJsonAsync();
        Assert.True(invalidBody.HasError("title"));
        Assert.True(invalidBody.HasError("currency"));
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, notMine.StatusCode);

        var foreignOwned = await factory.SeedReportAsync(world.Tenant, world.Owner, number: "ER-2028-0005");
        using var forbidden = await member.PutAsJsonAsync($"{Root}/reports/{foreignOwned}", new { title = "x" });
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    /// <summary>A draft is deleted with its lines; a sent report or another member's report is not.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Destroy_DeletesDraftsOnly()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReportDestroy");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var draft = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0001");
        _ = await factory.SeedLineAsync(world.Tenant, draft);
        await factory.SeedPerDiemAsync(world.Tenant, draft, 5m);
        var sent = await factory.SeedReportAsync(world.Tenant, memberId, "submitted", number: "ER-2028-0002");
        var foreign = await factory.SeedReportAsync(world.Tenant, world.Owner, number: "ER-2028-0003");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var deleted = await member.DeleteAsync($"{Root}/reports/{draft}");
        using var gone = await member.GetAsync($"{Root}/reports/{draft}");
        using var locked = await member.DeleteAsync($"{Root}/reports/{sent}");
        using var forbidden = await member.DeleteAsync($"{Root}/reports/{foreign}");
        using var missing = await member.DeleteAsync($"{Root}/reports/{Guid.NewGuid()}");
        using var readOnly = await reader.DeleteAsync($"{Root}/reports/{sent}");

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await deleted.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(0, await factory.LiveLineCountAsync(draft));
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
    }

    /// <summary>A manager approves a submitted report: the approved amount defaults to the reimbursable amount and cannot exceed the total.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Approve_DecidesSubmittedReports()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReportApprove");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var submitted = await factory.SeedReportAsync(world.Tenant, memberId, "submitted", number: "ER-2028-0001", total: 100m, reimbursable: 80m);
        var review = await factory.SeedReportAsync(world.Tenant, memberId, "under_review", number: "ER-2028-0002", total: 100m, reimbursable: 80m);
        var draft = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0003", total: 100m);
        var pending = await factory.SeedReportAsync(world.Tenant, memberId, "submitted", number: "ER-2028-0004", total: 100m);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var plain = await owner.PostAsync($"{Root}/reports/{submitted}/approve", null);
        using var explicitAmount = await owner.PostAsJsonAsync($"{Root}/reports/{review}/approve", new { approved_amount = 90.126m, comment = " fine " });
        using var notSent = await owner.PostAsJsonAsync($"{Root}/reports/{draft}/approve", new { });
        // The state is checked first, as in the original: the amount needs a report that awaits approval
        using var tooMuch = await owner.PostAsJsonAsync($"{Root}/reports/{pending}/approve", new { approved_amount = 101 });
        using var negative = await owner.PostAsJsonAsync($"{Root}/reports/{draft}/approve", new { approved_amount = -1, comment = new string('c', 1001) });
        using var forbidden = await member.PostAsJsonAsync($"{Root}/reports/{draft}/approve", new { });
        using var readOnly = await reader.PostAsJsonAsync($"{Root}/reports/{draft}/approve", new { });
        using var missing = await owner.PostAsJsonAsync($"{Root}/reports/{Guid.NewGuid()}/approve", new { });
        var approved = (await plain.ReadJsonAsync()).GetProperty("data");
        var second = (await explicitAmount.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, plain.StatusCode);
        Assert.Equal("approved", approved.GetProperty("status").GetString());
        Assert.Equal(80m, approved.GetProperty("approved_amount").AsDecimal());
        Assert.Equal(world.Owner.ToString(), approved.GetProperty("approved_by").GetString());
        Assert.NotEqual(JsonValueKind.Null, approved.GetProperty("approved_at").ValueKind);
        Assert.Equal("approved", Assert.Single(approved.GetProperty("audit").EnumerateArray()).GetProperty("action").GetString());
        Assert.Equal(90.13m, second.GetProperty("approved_amount").AsDecimal());
        Assert.Equal("fine", second.GetProperty("audit")[0].GetProperty("payload").GetProperty("comment").GetString());
        Assert.Equal(HttpStatusCode.Conflict, notSent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.True((await tooMuch.ReadJsonAsync()).HasError("approved_amount"));
        var negativeBody = await negative.ReadJsonAsync();
        Assert.True(negativeBody.HasError("approved_amount"));
        Assert.True(negativeBody.HasError("comment"));
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(1, await factory.AuditCountAsync(submitted, "approved"));
    }

    /// <summary>A report is cancelled by its owner or a manager until it is posted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Cancel_StopsReportsThatAreNotPaid()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReportCancel");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var draft = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0001");
        var approved = await factory.SeedReportAsync(world.Tenant, memberId, "approved", number: "ER-2028-0002");
        var posted = await factory.SeedReportAsync(world.Tenant, memberId, "posted", number: "ER-2028-0003");
        var foreign = await factory.SeedReportAsync(world.Tenant, world.Owner, number: "ER-2028-0004");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var mine = await member.PostAsync($"{Root}/reports/{draft}/cancel", null);
        using var byManager = await owner.PostAsync($"{Root}/reports/{approved}/cancel", null);
        using var twice = await member.PostAsync($"{Root}/reports/{draft}/cancel", null);
        using var paid = await owner.PostAsync($"{Root}/reports/{posted}/cancel", null);
        using var forbidden = await member.PostAsync($"{Root}/reports/{foreign}/cancel", null);
        using var missing = await member.PostAsync($"{Root}/reports/{Guid.NewGuid()}/cancel", null);

        Assert.Equal("cancelled", (await mine.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("cancelled", (await byManager.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, paid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.NotNull((await factory.ReportAsync(draft)).CancelledAt);
        Assert.Equal(1, await factory.AuditCountAsync(draft, "cancelled"));
    }

    /// <summary>Finance hands an approved report over to the bank or the payroll and the report is posted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ExportPayout_PaysApprovedReports()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReportPayout");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var approved = await factory.SeedReportAsync(world.Tenant, memberId, "approved", number: "ER-2028-0001", total: 120m, approved: 100m, taxable: 130m);
        var empty = await factory.SeedReportAsync(world.Tenant, memberId, "approved", number: "ER-2028-0002");
        var draft = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0003", approved: 10m);
        var day = DateTime.UtcNow.AddDays(3).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        using var accountant = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var bank = await accountant.PostAsJsonAsync($"{Root}/reports/{approved}/export-payout", new { channel = "pain001", execution_date = day });
        using var payroll = await owner.PostAsJsonAsync($"{Root}/reports/{approved}/export-payout", new { channel = "payroll" });
        using var nothing = await accountant.PostAsJsonAsync($"{Root}/reports/{empty}/export-payout", new { channel = "payroll" });
        using var notApproved = await accountant.PostAsJsonAsync($"{Root}/reports/{draft}/export-payout", new { channel = "payroll" });
        using var invalid = await accountant.PostAsJsonAsync($"{Root}/reports/{approved}/export-payout", new { channel = "carrier-pigeon", execution_date = "2020-01-01" });
        using var missingChannel = await accountant.PostAsJsonAsync($"{Root}/reports/{approved}/export-payout", new { });
        using var forbidden = await member.PostAsJsonAsync($"{Root}/reports/{approved}/export-payout", new { channel = "payroll" });
        using var readOnly = await reader.PostAsJsonAsync($"{Root}/reports/{approved}/export-payout", new { channel = "payroll" });
        using var unknown = await accountant.PostAsJsonAsync($"{Root}/reports/{Guid.NewGuid()}/export-payout", new { channel = "payroll" });
        var bankData = (await bank.ReadJsonAsync()).GetProperty("data");
        var payrollData = (await payroll.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, bank.StatusCode);
        Assert.Equal("pain001", bankData.GetProperty("channel").GetString());
        Assert.Equal("exported", bankData.GetProperty("status").GetString());
        Assert.Equal(100m, bankData.GetProperty("total_amount").AsDecimal());
        Assert.Equal(100m, bankData.GetProperty("taxable_amount").AsDecimal());
        Assert.Equal(0m, bankData.GetProperty("exempt_amount").AsDecimal());
        Assert.StartsWith("EXP-", bankData.GetProperty("message_id").GetString(), StringComparison.Ordinal);
        Assert.Equal(day, bankData.GetProperty("execution_date").GetString());
        Assert.Equal("ER-2028-0001-pain001.json", bankData.GetProperty("file_name").GetString());
        Assert.Equal(HttpStatusCode.OK, payroll.StatusCode);
        Assert.Equal(JsonValueKind.Null, payrollData.GetProperty("message_id").ValueKind);
        var report = await factory.ReportAsync(approved);
        Assert.Equal("posted", report.Status);
        Assert.NotNull(report.PostedAt);
        Assert.Equal(2, await factory.PayoutCountAsync(approved));
        Assert.Equal(1, await factory.AuditCountAsync(approved, "posted"));
        Assert.Equal(2, await factory.AuditCountAsync(approved, "payout_exported"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, notApproved.StatusCode);
        var invalidBody = await invalid.ReadJsonAsync();
        Assert.True(invalidBody.HasError("channel"));
        Assert.True(invalidBody.HasError("execution_date"));
        Assert.True((await missingChannel.ReadJsonAsync()).HasError("channel"));
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);

        using var shown = await owner.GetAsync($"{Root}/reports/{approved}");
        Assert.Equal(2, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("payouts").GetArrayLength());
    }

    /// <summary>Finance confirms the reimbursement of an approved or posted report.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ConfirmReimbursement_ClosesPaidReports()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReportReimburse");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var approved = await factory.SeedReportAsync(world.Tenant, memberId, "approved", number: "ER-2028-0001");
        var posted = await factory.SeedReportAsync(world.Tenant, memberId, "posted", number: "ER-2028-0002");
        var submitted = await factory.SeedReportAsync(world.Tenant, memberId, "submitted", number: "ER-2028-0003");
        using var accountant = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var direct = await accountant.PostAsync($"{Root}/reports/{approved}/confirm-reimbursement", null);
        using var afterPayout = await accountant.PostAsync($"{Root}/reports/{posted}/confirm-reimbursement", null);
        using var again = await accountant.PostAsync($"{Root}/reports/{posted}/confirm-reimbursement", null);
        using var early = await accountant.PostAsync($"{Root}/reports/{submitted}/confirm-reimbursement", null);
        using var forbidden = await member.PostAsync($"{Root}/reports/{submitted}/confirm-reimbursement", null);
        using var missing = await accountant.PostAsync($"{Root}/reports/{Guid.NewGuid()}/confirm-reimbursement", null);
        var data = (await direct.ReadJsonAsync()).GetProperty("data");

        Assert.Equal("reimbursed", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("reimbursed_at").ValueKind);
        Assert.Equal(["posted", "reimbursed"], data.GetProperty("audit").EnumerateArray().Select(x => x.GetProperty("action").GetString()).Order(StringComparer.Ordinal));
        Assert.Equal("reimbursed", (await afterPayout.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("reimbursed", (await factory.ReportAsync(approved)).Status);
    }

    /// <summary>A text receipt is stored and read; the same file is recognised and the lines that use it are named.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ScanReceipt_ReadsTextReceipts_AndFindsDuplicates()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReceiptScan");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var report = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0001");
        var line = await factory.SeedLineAsync(world.Tenant, report);
        var bytes = Encoding.UTF8.GetBytes(ReceiptText);
        var sha = Convert.ToHexStringLower(SHA256.HashData(bytes));
        await factory.InGlobalScopeAsync(async db =>
        {
            var row = await db.Set<ExpenseLine>().IgnoreQueryFilters().FirstAsync(l => l.Id == line);
            row.ReceiptSha256 = sha;
            return await db.SaveChangesAsync();
        });
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var first = await ScanAsync(member, "receipt.txt", bytes, report: report.ToString());
        using var second = await ScanAsync(member, "again.txt", bytes);
        var one = (await first.ReadJsonAsync()).GetProperty("data");
        var two = (await second.ReadJsonAsync()).GetProperty("data");
        var fields = one.GetProperty("extracted");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(sha, one.GetProperty("sha256").GetString());
        Assert.Equal("text/plain", one.GetProperty("mime_type").GetString());
        Assert.Equal(bytes.Length, one.GetProperty("size_bytes").GetInt32());
        Assert.Equal("text", one.GetProperty("provider").GetString());
        Assert.Equal("Trattoria da Mario", fields.GetProperty("merchant_name").GetString());
        Assert.Equal("01234567890", fields.GetProperty("merchant_tax_id").GetString());
        Assert.Equal("2028-03-12", fields.GetProperty("expense_date").GetString());
        Assert.Equal(50m, fields.GetProperty("total_amount").AsDecimal());
        Assert.Equal("EUR", fields.GetProperty("currency").GetString());
        Assert.Equal(10m, fields.GetProperty("vat_rate").AsDecimal());
        Assert.Equal(4.55m, fields.GetProperty("vat_amount").AsDecimal());
        Assert.Equal(1m, one.GetProperty("confidence").AsDecimal());
        Assert.Equal(line.ToString(), Assert.Single(one.GetProperty("duplicate_line_ids").EnumerateArray()).GetString());
        Assert.True(two.GetProperty("duplicate").GetBoolean());
        Assert.False(one.GetProperty("duplicate").GetBoolean());
        Assert.Equal(one.GetProperty("receipt_id").GetString(), two.GetProperty("receipt_id").GetString());
        Assert.Equal("receipt.txt", two.GetProperty("original_name").GetString());
    }

    /// <summary>A client-side OCR text is read for a pdf; an image without text has no fields.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ScanReceipt_UsesTheOcrText()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReceiptOcr");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var pdf = Encoding.ASCII.GetBytes("%PDF-1.4 ocr");
        byte[] png = [0x89, 0x50, 0x4E, 0x47, 1, 2, 3, 4];

        using var withText = await ScanAsync(member, "hotel.pdf", pdf, "Hotel Bellevue\n2028-03-02\nSubtotal CHF 100.00\nMwSt 8.1% 8.10\nTotal CHF 1'208.10\nUID CHE-123.456.789");
        using var image = await ScanAsync(member, "photo.png", png);
        var fields = (await withText.ReadJsonAsync()).GetProperty("data");
        var picture = (await image.ReadJsonAsync()).GetProperty("data");

        Assert.Equal("client", fields.GetProperty("provider").GetString());
        Assert.Equal("application/pdf", fields.GetProperty("mime_type").GetString());
        var extracted = fields.GetProperty("extracted");
        Assert.Equal("Hotel Bellevue", extracted.GetProperty("merchant_name").GetString());
        Assert.Equal("CHE123456789", extracted.GetProperty("merchant_tax_id").GetString());
        Assert.Equal("2028-03-02", extracted.GetProperty("expense_date").GetString());
        Assert.Equal(1208.10m, extracted.GetProperty("total_amount").AsDecimal());
        Assert.Equal("CHF", extracted.GetProperty("currency").GetString());
        Assert.Equal(8.1m, extracted.GetProperty("vat_rate").AsDecimal());
        Assert.Equal(8.10m, extracted.GetProperty("vat_amount").AsDecimal());
        Assert.Equal(JsonValueKind.Null, picture.GetProperty("provider").ValueKind);
        Assert.Equal(0m, picture.GetProperty("confidence").AsDecimal());
        Assert.Equal("image/png", picture.GetProperty("mime_type").GetString());
        Assert.Equal(JsonValueKind.Null, picture.GetProperty("extracted").GetProperty("merchant_name").ValueKind);
    }

    /// <summary>A receipt scan refuses a missing or wrong file, a long text, a wrong report and the people who cannot write.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ScanReceipt_RejectsInvalidRequests()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReceiptInvalid");
        var foreign = await factory.SeedReportAsync(world.Tenant, world.Owner, number: "ER-2028-0001");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var text = Encoding.UTF8.GetBytes("hello");

        // A multipart body without any part is malformed: the request carries a field but no file
        using var withoutFile = new MultipartFormDataContent { { new StringContent("text"), "ocr_text" } };
        using var none = await member.PostAsync(new Uri(Root + "/receipts/scan", UriKind.Relative), withoutFile);
        using var executable = await ScanAsync(member, "run.exe", text);
        using var fake = await ScanAsync(member, "fake.pdf", text);
        using var binary = await ScanAsync(member, "data.txt", [0, 1, 2]);
        using var tooLong = await ScanAsync(member, "ok.txt", text, new string('x', 20001));
        using var badReport = await ScanAsync(member, "ok.txt", text, report: "nope");
        using var emptyReport = await ScanAsync(member, "ok.txt", text, report: Guid.Empty.ToString());
        using var unknown = await ScanAsync(member, "ok.txt", text, report: Guid.NewGuid().ToString());
        using var notMine = await ScanAsync(member, "ok.txt", text, report: foreign.ToString());
        using var readOnly = await ScanAsync(reader, "ok.txt", text);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        Assert.True((await none.ReadJsonAsync()).HasError("file"));
        Assert.True((await executable.ReadJsonAsync()).HasError("file"));
        Assert.True((await fake.ReadJsonAsync()).HasError("file"));
        Assert.True((await binary.ReadJsonAsync()).HasError("file"));
        Assert.True((await tooLong.ReadJsonAsync()).HasError("ocr_text"));
        Assert.True((await badReport.ReadJsonAsync()).HasError("expense_report_id"));
        Assert.True((await emptyReport.ReadJsonAsync()).HasError("expense_report_id"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notMine.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
    }

    /// <summary>A receipt file is downloaded by who stored it, by managers and by the owner of a report that uses it, not by others.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReceiptFile_IsDownloadedByTheAllowedPeople()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReceiptFile");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var report = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0001");
        var line = await factory.SeedLineAsync(world.Tenant, report);
        var bytes = Encoding.UTF8.GetBytes(ReceiptText);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var stored = await ScanAsync(owner, "owner.txt", bytes);
        var receipt = Guid.Parse((await stored.ReadJsonAsync()).GetProperty("data").GetProperty("receipt_id").GetString()!);
        using var notLinked = await member.GetAsync($"{Root}/receipts/{receipt}/file");
        await factory.InGlobalScopeAsync(async db =>
        {
            var row = await db.Set<ExpenseLine>().IgnoreQueryFilters().FirstAsync(l => l.Id == line);
            row.ReceiptId = receipt;
            return await db.SaveChangesAsync();
        });
        using var linked = await member.GetAsync($"{Root}/receipts/{receipt}/file");
        using var own = await ScanAsync(member, "mine.pdf", Encoding.ASCII.GetBytes("%PDF-1.4 mine"));
        var ownId = (await own.ReadJsonAsync()).GetProperty("data").GetProperty("receipt_id").GetString();
        using var byUploader = await member.GetAsync($"{Root}/receipts/{ownId}/file");
        using var byManager = await owner.GetAsync($"{Root}/receipts/{ownId}/file");
        using var missing = await member.GetAsync($"{Root}/receipts/{Guid.NewGuid()}/file");
        using var unauthorized = await anonymous.GetAsync($"{Root}/receipts/{receipt}/file");

        Assert.Equal(HttpStatusCode.Forbidden, notLinked.StatusCode);
        Assert.Equal(HttpStatusCode.OK, linked.StatusCode);
        Assert.Equal(bytes, await linked.Content.ReadAsByteArrayAsync());
        Assert.Equal("text/plain", linked.Content.Headers.ContentType?.MediaType);
        Assert.Contains("owner.txt", linked.Content.Headers.ContentDisposition?.ToString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, byUploader.StatusCode);
        Assert.Equal("application/pdf", byUploader.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.OK, byManager.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    private static async Task<JsonElement[]> RowsAsync(HttpClient client, string path)
    {
        using var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray()];
    }

    private static async Task<HttpResponseMessage> ScanAsync(HttpClient client, string name, byte[] bytes, string? ocr = null, string? report = null)
    {
        using var content = new MultipartFormDataContent();
        var file = new ByteArrayContent(bytes);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        content.Add(file, "file", name);
        if (ocr is not null)
        {
            content.Add(new StringContent(ocr), "ocr_text");
        }

        if (report is not null)
        {
            content.Add(new StringContent(report), "expense_report_id");
        }

        return await client.PostAsync(new Uri(Root + "/receipts/scan", UriKind.Relative), content);
    }
}
