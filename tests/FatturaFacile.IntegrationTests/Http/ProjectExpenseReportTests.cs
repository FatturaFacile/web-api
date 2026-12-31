// <copyright file="ProjectExpenseReportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Expense reports of employees over HTTP: lines, receipts, approval, booking, billing queue and payment.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectExpenseReportTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Projects = "/api/v1/projects";
    private const string Reports = "/api/v1/projects/expenses/reports";

    /// <summary>A report is filed, corrected, submitted, approved and booked on its project, queued for billing and paid.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Report_IsFiledApprovedBookedAndPaid()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjExpense");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await OpenJanuaryAsync(client);
        var project = await ProjectAsync(client, world, "X-1");

        using var invalid = await client.PostAsJsonAsync(Reports, new { title = "x", items = new[] { new { category_code = "YACHT" } } });
        using var noItems = await client.PostAsJsonAsync(Reports, new { title = "t", period_start = "2026-01-01", period_end = "2026-01-31", currency = "CHF" });
        using var unknownProject = await client.PostAsJsonAsync(Reports, Body(Guid.NewGuid(), Meal(Guid.NewGuid())));
        var created = await DataAsync(await client.PostAsJsonAsync(Reports, Body(project, Meal(project), Mileage(project))));
        var report = created.GetProperty("id").GetGuid();
        var meal = created.GetProperty("items").EnumerateArray().First(i => string.Equals(i.GetProperty("category_code").GetString(), "MEALS", StringComparison.Ordinal));
        var trip = created.GetProperty("items").EnumerateArray().First(i => string.Equals(i.GetProperty("category_code").GetString(), "MILEAGE", StringComparison.Ordinal));

        using var empty = await client.PostAsJsonAsync(Reports, new { title = "Empty", period_start = "2026-01-01", period_end = "2026-01-31", currency = "CHF", items = Array.Empty<object>() });
        var emptyId = (await DataAsync(empty)).GetProperty("id").GetGuid();
        using var submitEmpty = await client.PostAtAsync($"{Reports}/{emptyId}/submit");
        using var deleteEmpty = await client.DeleteAtAsync($"{Reports}/{emptyId}");
        using var gone = await client.GetAtAsync($"{Reports}/{emptyId}");

        using var listed = await client.GetAtAsync($"{Reports}?mine=true&status=Draft");
        using var shown = await client.GetAtAsync($"{Reports}/{report}");
        using var unknown = await client.GetAtAsync($"{Reports}/{Guid.NewGuid()}");
        using var trimmed = await client.PutAsJsonAsync($"{Reports}/{report}", Body(project, Meal(project, meal.GetProperty("id").GetGuid())));
        using var submitted = await client.PostAtAsync($"{Reports}/{report}/submit");
        using var changed = await client.PutAsJsonAsync($"{Reports}/{report}", Body(project, Meal(project)));
        using var deleted = await client.DeleteAtAsync($"{Reports}/{report}");
        using var inbox = await client.GetAtAsync($"{Projects}/timesheets/approvals/inbox");
        using var approved = await client.PostAtAsync($"{Reports}/{report}/approve");
        using var twice = await client.PostAtAsync($"{Reports}/{report}/approve");
        using var rejectApproved = await client.PostAtAsync($"{Reports}/{report}/reject", new { reason = "too late" });
        using var costs = await client.GetAtAsync($"{Projects}/{project}/costs?cost_category=expense");
        using var unbilled = await client.GetAtAsync($"{Projects}/timesheets/unbilled?project_id={project}");
        using var dropped = await client.DeleteAtAsync($"{Projects}/{project}");
        using var paid = await client.PostAtAsync($"{Reports}/{report}/mark-paid");
        using var paidTwice = await client.PostAtAsync($"{Reports}/{report}/mark-paid");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noItems.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownProject.StatusCode);
        Assert.Equal(190m, created.GetProperty("total_amount").GetDecimal());
        Assert.Equal(120m, created.GetProperty("billable_amount").GetDecimal());
        Assert.Equal(190m, created.GetProperty("reimbursable_amount").GetDecimal());
        Assert.Equal(8.99m, meal.GetProperty("vat_amount").GetDecimal());
        Assert.Equal(70m, trip.GetProperty("amount").GetDecimal());
        Assert.Equal("Draft", created.GetProperty("status").GetString());
        Assert.True(created.GetProperty("is_editable").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, submitEmpty.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleteEmpty.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(1, (await DataAsync(listed)).GetArrayLength());
        Assert.Equal(2, (await DataAsync(shown)).GetProperty("items").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        var kept = await DataAsync(trimmed);
        Assert.Equal(120m, kept.GetProperty("total_amount").GetDecimal());
        Assert.Equal(meal.GetProperty("id").GetGuid(), kept.GetProperty("items")[0].GetProperty("id").GetGuid());
        Assert.Equal("Submitted", (await DataAsync(submitted)).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, changed.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, deleted.StatusCode);
        var waiting = (await DataAsync(inbox)).GetProperty("line_manager").GetProperty("expense_reports");
        Assert.Equal(1, waiting.GetArrayLength());
        Assert.Equal(1, waiting[0].GetProperty("items").GetArrayLength());
        var booked = await DataAsync(approved);
        Assert.Equal("Approved", booked.GetProperty("status").GetString());
        Assert.Equal("ReadyToBill", booked.GetProperty("items")[0].GetProperty("billing_status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, rejectApproved.StatusCode);
        var entries = await DataAsync(costs);
        Assert.Equal(1, entries.GetArrayLength());
        Assert.Equal(120m, entries[0].GetProperty("total_cost").GetDecimal());
        var queue = await DataAsync(unbilled);
        Assert.Equal(120m, queue.GetProperty("totals").GetProperty("expenses").GetDecimal());
        Assert.Equal(120m, queue.GetProperty("groups")[0].GetProperty("expense_amount").GetDecimal());
        Assert.Equal("expense", queue.GetProperty("groups")[0].GetProperty("entries")[0].GetProperty("type").GetString());
        Assert.Equal(HttpStatusCode.Conflict, dropped.StatusCode);
        Assert.Equal("Paid", (await DataAsync(paid)).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, paidTwice.StatusCode);
    }

    /// <summary>A member files for themselves; others cannot read it; a rejected report can be corrected and sent again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Report_FollowsTheRightsOfEmployeeAndManager()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjExpenseRights");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        await OpenJanuaryAsync(owner);
        var project = await ProjectAsync(owner, world, "X-2");

        var mine = await DataAsync(await member.PostAsJsonAsync(Reports, Body(project, Meal(project))));
        var report = mine.GetProperty("id").GetGuid();
        var ownersReport = (await DataAsync(await owner.PostAsJsonAsync(Reports, Body(project, Meal(project))))).GetProperty("id").GetGuid();

        using var otherSees = await member.GetAtAsync($"{Reports}/{ownersReport}");
        using var otherEdits = await member.PutAsJsonAsync($"{Reports}/{ownersReport}", Body(project, Meal(project)));
        using var otherDeletes = await member.DeleteAtAsync($"{Reports}/{ownersReport}");
        using var otherSubmits = await member.PostAtAsync($"{Reports}/{ownersReport}/submit");
        using var managerSees = await owner.GetAtAsync($"{Reports}/{report}");
        using var memberList = await member.GetAtAsync(Reports);
        using var managerList = await owner.GetAtAsync(Reports);
        using var memberSubmits = await member.PostAtAsync($"{Reports}/{report}/submit");
        using var selfApproves = await member.PostAtAsync($"{Reports}/{report}/approve");
        using var selfRejects = await member.PostAtAsync($"{Reports}/{report}/reject", new { reason = "no thanks" });
        using var memberPays = await member.PostAtAsync($"{Reports}/{report}/mark-paid");
        using var noReason = await owner.PostAtAsync($"{Reports}/{report}/reject");
        using var tooShort = await owner.PostAtAsync($"{Reports}/{report}/reject", new { reason = "no" });
        using var rejected = await owner.PostAtAsync($"{Reports}/{report}/reject", new { reason = "Receipts missing" });
        using var rejectedTwice = await owner.PostAtAsync($"{Reports}/{report}/reject", new { reason = "Receipts missing" });
        using var payEarly = await owner.PostAtAsync($"{Reports}/{report}/mark-paid");
        using var corrected = await member.PutAsJsonAsync($"{Reports}/{report}", Body(project, Meal(project)));
        using var again = await member.PostAtAsync($"{Reports}/{report}/submit");
        using var approved = await owner.PostAtAsync($"{Reports}/{report}/approve");
        using var readerSees = await reader.GetAtAsync($"{Reports}/{report}");

        Assert.Equal(HttpStatusCode.Forbidden, otherSees.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, otherEdits.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, otherDeletes.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, otherSubmits.StatusCode);
        Assert.Equal(HttpStatusCode.OK, managerSees.StatusCode);
        Assert.Equal(1, (await DataAsync(memberList)).GetArrayLength());
        Assert.Equal(2, (await DataAsync(managerList)).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, memberSubmits.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, selfApproves.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, selfRejects.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberPays.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooShort.StatusCode);
        var turnedDown = await DataAsync(rejected);
        Assert.Equal("Rejected", turnedDown.GetProperty("status").GetString());
        Assert.Equal("Receipts missing", turnedDown.GetProperty("rejection_reason").GetString());
        Assert.True(turnedDown.GetProperty("is_editable").GetBoolean());
        Assert.Equal(HttpStatusCode.Conflict, rejectedTwice.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, payEarly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, corrected.StatusCode);
        var resubmitted = await DataAsync(again);
        Assert.True(!resubmitted.TryGetProperty("rejection_reason", out var reason) || reason.ValueKind == JsonValueKind.Null);
        Assert.Equal("Approved", (await DataAsync(approved)).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, readerSees.StatusCode);
    }

    /// <summary>A receipt is attached, replaced, downloaded and refused when it is not an image or a PDF.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Receipt_IsStoredReplacedAndDownloaded()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjExpenseReceipt");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var project = await ProjectAsync(client, world, "X-3");
        var created = await DataAsync(await client.PostAsJsonAsync(Reports, Body(project, Meal(project))));
        var report = created.GetProperty("id").GetGuid();
        var item = created.GetProperty("items")[0].GetProperty("id").GetGuid();
        var path = $"{Reports}/{report}/items/{item}/receipt";

        using var before = await client.GetAtAsync(path);
        using var missing = await client.PostAsync(path, new MultipartFormDataContent());
        using var wrong = await client.PostAsync(path, Upload("receipt.pdf", "not a pdf"u8.ToArray()));
        using var stored = await client.PostAsync(path, Upload("receipt.pdf", "%PDF-1.4 first"u8.ToArray()));
        using var replaced = await client.PostAsync(path, Upload("receipt.png", [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A]));
        using var downloaded = await client.GetAtAsync(path);
        using var foreignItem = await client.PostAsync($"{Reports}/{report}/items/{Guid.NewGuid()}/receipt", Upload("receipt.pdf", "%PDF"u8.ToArray()));
        using var foreignReader = await member.GetAtAsync(path);
        using var foreignWriter = await member.PostAsync(path, Upload("receipt.pdf", "%PDF"u8.ToArray()));
        using var submitted = await client.PostAtAsync($"{Reports}/{report}/submit");
        using var locked = await client.PostAsync(path, Upload("receipt.pdf", "%PDF"u8.ToArray()));
        using var listed = await client.GetAtAsync($"{Reports}/{report}");

        Assert.Equal(HttpStatusCode.NotFound, before.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.Equal("receipt.pdf", (await DataAsync(stored)).GetProperty("receipt_name").GetString());
        var second = await DataAsync(replaced);
        Assert.Equal("receipt.png", second.GetProperty("receipt_name").GetString());
        Assert.EndsWith($"/items/{item}/receipt", second.GetProperty("receipt_url").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, downloaded.StatusCode);
        Assert.Equal("image/png", downloaded.Content.Headers.ContentType?.MediaType);
        byte[] expected = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A];
        Assert.Equal(expected, await downloaded.Content.ReadAsByteArrayAsync());
        Assert.Equal(HttpStatusCode.NotFound, foreignItem.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, foreignReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, foreignWriter.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal("receipt.png", (await DataAsync(listed)).GetProperty("items")[0].GetProperty("receipt_name").GetString());
    }

    /// <summary>A report in another currency needs an exchange rate to the currency of the company to be approved.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Approval_ConvertsToTheCurrencyOfTheCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjExpenseFx");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await OpenJanuaryAsync(client);
        var project = await ProjectAsync(client, world, "X-4");
        var body = new
        {
            title = "Berlin",
            period_start = "2026-01-01",
            period_end = "2026-01-31",
            currency = "EUR",
            items = new object[]
            {
                new { expense_date = "2026-01-10", project_id = project, category_code = "TRAVEL", description = "Train", amount = 100, is_billable = true },
                new { expense_date = "2026-01-11", project_id = project, category_code = "MEALS", description = "Dinner", amount = 50, currency = "CHF", exchange_rate = 1.05, is_reimbursable = false },
            },
        };
        var report = (await DataAsync(await client.PostAsJsonAsync(Reports, body))).GetProperty("id").GetGuid();
        using var noRate = await client.PostAsJsonAsync(Reports, new { title = "x", period_start = "2026-01-01", period_end = "2026-01-31", currency = "EUR", items = new[] { new { expense_date = "2026-01-10", project_id = project, category_code = "MEALS", description = "x", amount = 5, currency = "CHF" } } });
        using var submitted = await client.PostAtAsync($"{Reports}/{report}/submit");

        // The world comes with parity rates for the ledger: without them the company has no rate yet
        await factory.ClearExchangeRatesAsync(world.Tenant);
        using var refused = await client.PostAtAsync($"{Reports}/{report}/approve");
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "CHF", new DateOnly(2026, 1, 1), 0.95m);
        using var approved = await client.PostAtAsync($"{Reports}/{report}/approve");
        using var costs = await client.GetAtAsync($"{Projects}/{project}/costs?cost_category=expense");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noRate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        var done = await DataAsync(approved);
        Assert.Equal("Approved", done.GetProperty("status").GetString());
        Assert.Equal(152.5m, done.GetProperty("total_amount").GetDecimal());
        var totals = (await DataAsync(costs)).EnumerateArray().Select(c => c.GetProperty("total_cost").GetDecimal()).Order().ToArray();
        Assert.Equal([49.88m, 95m], totals);
    }

    private static MultipartFormDataContent Upload(string name, byte[] content)
    {
        var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(content);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        form.Add(file, "receipt", name);
        return form;
    }

    private static object Meal(Guid project, Guid? id = null) => new
    {
        id,
        expense_date = "2026-01-10",
        project_id = project,
        category_code = "MEALS",
        description = "Lunch with the customer",
        amount = 120,
        vat_rate = 8.1,
        is_billable = true,
    };

    private static object Mileage(Guid project) => new
    {
        expense_date = "2026-01-12",
        project_id = project,
        category_code = "MILEAGE",
        description = "Customer site",
        mileage_km = 100,
    };

    private static object Body(Guid project, params object[] items) => new
    {
        title = "January trips for " + project.ToString("N")[..6],
        period_start = "2026-01-01",
        period_end = "2026-01-31",
        currency = "CHF",
        items,
    };

    private static async Task OpenJanuaryAsync(HttpClient client)
    {
        var year = await client.EnsureFiscalYearAsync(2026);
        _ = await client.EnsureFiscalPeriodAsync(year.Id(), 2026, 1);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        Assert.True(response.IsSuccessStatusCode, response.StatusCode.ToString());
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<Guid> ProjectAsync(HttpClient client, PurchasesWorld world, string number) => Guid.Parse((await client.CreateAsync(Projects, new
    {
        contact_id = world.Supplier,
        project_number = number,
        name = "Project " + number,
        project_type = "consulting",
        billing_method = "time_and_materials",
        contract_value = 1000,
        planned_start_date = "2026-01-01",
        planned_end_date = "2026-12-31",
        project_manager_user_id = world.Owner,
    })).Id());
}
