// <copyright file="ExpenseReportEntriesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300, S107

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The lines, mileage claims, allowances, review workflow and payout files of an expense report over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ExpenseReportEntriesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = ExpenseTestSupport.Root;

    /// <summary>A line is converted to the currency of the report, its VAT is derived and the totals of the report follow.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task StoreLine_ConvertsAndTotals()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseLineStore");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var report = await factory.SeedReportAsync(world.Tenant, memberId);
        var meals = await factory.CategoryIdAsync("meals");
        var receipt = await factory.SeedReceiptAsync(world.Tenant, "feedbeef");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var plain = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(meals, merchant: "  Trattoria  ", vatRate: 10m, receipt: receipt));
        using var missingRate = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(meals, currency: "usd"));
        using var foreign = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(meals, amount: 100m, currency: "usd", exchangeRate: 0.9m, vatAmount: 10m));
        using var byManager = await owner.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(meals, amount: 20m, traceable: false));
        var data = (await plain.ReadJsonAsync()).GetProperty("data");
        var converted = (await foreign.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, plain.StatusCode);
        Assert.Equal("Trattoria", data.GetProperty("merchant_name").GetString());
        Assert.Equal(50m, data.GetProperty("amount_in_base_currency").AsDecimal());
        Assert.Equal(4.55m, data.GetProperty("vat_amount").AsDecimal());
        Assert.Equal("employee_out_of_pocket", data.GetProperty("payment_method").GetString());
        Assert.True(data.GetProperty("is_reimbursable").GetBoolean());
        Assert.True(data.GetProperty("has_receipt").GetBoolean());
        Assert.Equal("feedbeef", data.GetProperty("receipt_sha256").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("mileage").ValueKind);
        Assert.Equal("meals", data.GetProperty("category").GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingRate.StatusCode);
        Assert.True((await missingRate.ReadJsonAsync()).HasError("exchange_rate"));
        Assert.Equal(HttpStatusCode.Created, foreign.StatusCode);
        Assert.Equal("USD", converted.GetProperty("original_currency").GetString());
        Assert.Equal(90m, converted.GetProperty("amount_in_base_currency").AsDecimal());
        Assert.Equal(9m, converted.GetProperty("vat_amount").AsDecimal());
        Assert.Equal(HttpStatusCode.Created, byManager.StatusCode);

        var stored = await factory.ReportAsync(report);
        Assert.Equal(160m, stored.TotalAmount);
        Assert.Equal(160m, stored.ReimbursableAmount);
        Assert.Equal(3, await factory.AuditCountAsync(report, "line_added"));
        Assert.Equal(3, await factory.LiveLineCountAsync(report));
    }

    /// <summary>A line needs its fields, the category and the receipt must exist, a report that is not editable refuses it and strangers cannot touch it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task StoreLine_RejectsInvalidRequests()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseLineInvalid");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var report = await factory.SeedReportAsync(world.Tenant, memberId);
        var submitted = await factory.SeedReportAsync(world.Tenant, memberId, "submitted", number: "ER-2028-0002");
        var foreign = await factory.SeedReportAsync(world.Tenant, world.Owner, number: "ER-2028-0003");
        var meals = await factory.CategoryIdAsync("meals");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var empty = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", new { });
        using var limits = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", new
        {
            expense_date = "2028-03-10",
            category_id = Guid.Empty,
            merchant_name = new string('m', 201),
            merchant_tax_id = new string('t', 41),
            description = new string('d', 501),
            original_amount = 0,
            original_currency = "EU",
            exchange_rate = 0,
            vat_rate = 101,
            vat_amount = -1,
            payment_method = "cash",
            corporate_card_transaction_id = Guid.Empty,
            project_id = Guid.Empty,
            receipt_id = Guid.Empty,
        });
        using var huge = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(meals, amount: 10_000_000_000m));
        using var types = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", new { expense_date = "soon", category_id = "x", original_amount = "much", is_traceable_payment = "maybe" });
        using var category = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(Guid.NewGuid()));
        using var receipt = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(meals, receipt: Guid.NewGuid()));
        using var transaction = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(meals, transaction: Guid.NewGuid()));
        using var locked = await member.PostAsJsonAsync($"{Root}/reports/{submitted}/lines", Line(meals));
        using var stranger = await member.PostAsJsonAsync($"{Root}/reports/{foreign}/lines", Line(meals));
        using var missing = await member.PostAsJsonAsync($"{Root}/reports/{Guid.NewGuid()}/lines", Line(meals));
        using var denied = await reader.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(meals));
        using var unauthorized = await anonymous.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(meals));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var emptyBody = await empty.ReadJsonAsync();
        foreach (var key in new[] { "expense_date", "category_id", "merchant_name", "original_amount", "original_currency", "payment_method" })
        {
            Assert.True(emptyBody.HasError(key), key);
        }

        var limitBody = await limits.ReadJsonAsync();
        foreach (var key in new[] { "category_id", "merchant_name", "merchant_tax_id", "description", "original_amount", "original_currency", "exchange_rate", "vat_rate", "vat_amount", "payment_method", "corporate_card_transaction_id", "project_id", "receipt_id" })
        {
            Assert.True(limitBody.HasError(key), key);
        }

        Assert.True((await huge.ReadJsonAsync()).HasError("original_amount"));
        var typeBody = await types.ReadJsonAsync();
        foreach (var key in new[] { "expense_date", "category_id", "original_amount", "is_traceable_payment" })
        {
            Assert.True(typeBody.HasError(key), key);
        }

        Assert.True((await category.ReadJsonAsync()).HasError("category_id"));
        Assert.True((await receipt.ReadJsonAsync()).HasError("receipt_id"));
        Assert.True((await transaction.ReadJsonAsync()).HasError("corporate_card_transaction_id"));
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(0, await factory.LiveLineCountAsync(report));
    }

    /// <summary>A line is replaced, a line of another report or a mileage line is refused and the totals follow.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task UpdateLine_ReplacesTheLine()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseLineUpdate");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var report = await factory.SeedReportAsync(world.Tenant, memberId);
        var other = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0002");
        var submitted = await factory.SeedReportAsync(world.Tenant, memberId, "submitted", number: "ER-2028-0003");
        var line = await factory.SeedLineAsync(world.Tenant, report, amount: 50m);
        var elsewhere = await factory.SeedLineAsync(world.Tenant, other, amount: 10m);
        var frozen = await factory.SeedLineAsync(world.Tenant, submitted, amount: 10m);
        var meals = await factory.CategoryIdAsync("meals");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var mileage = await member.PostAsJsonAsync($"{Root}/reports/{report}/mileage-claims", Journey());
        var mileageLine = (await mileage.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();

        using var changed = await member.PutAsJsonAsync($"{Root}/reports/{report}/lines/{line}", Line(meals, amount: 70m, merchant: "Bar Roma"));
        using var wrongReport = await member.PutAsJsonAsync($"{Root}/reports/{report}/lines/{elsewhere}", Line(meals));
        using var mileageEdit = await member.PutAsJsonAsync($"{Root}/reports/{report}/lines/{mileageLine}", Line(meals));
        using var locked = await member.PutAsJsonAsync($"{Root}/reports/{submitted}/lines/{frozen}", Line(meals));
        using var missing = await member.PutAsJsonAsync($"{Root}/reports/{report}/lines/{Guid.NewGuid()}", Line(meals));
        using var invalid = await member.PutAsJsonAsync($"{Root}/reports/{report}/lines/{line}", new { });
        using var denied = await reader.PutAsJsonAsync($"{Root}/reports/{report}/lines/{line}", Line(meals));
        var data = (await changed.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(line.ToString(), data.GetProperty("id").GetString());
        Assert.Equal("Bar Roma", data.GetProperty("merchant_name").GetString());
        Assert.Equal(70m, (await factory.LineAsync(line)).AmountInBaseCurrency);
        Assert.Equal(HttpStatusCode.NotFound, wrongReport.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, mileageEdit.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(1, await factory.AuditCountAsync(report, "line_updated"));
        Assert.Equal(132.10m, (await factory.ReportAsync(report)).TotalAmount);
    }

    /// <summary>A line is removed with its mileage claim and the new totals of the report are answered.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DestroyLine_RemovesTheLine()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseLineDestroy");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var report = await factory.SeedReportAsync(world.Tenant, memberId);
        var other = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0002");
        var submitted = await factory.SeedReportAsync(world.Tenant, memberId, "submitted", number: "ER-2028-0003");
        var meals = await factory.CategoryIdAsync("meals");
        var elsewhere = await factory.SeedLineAsync(world.Tenant, other);
        var frozen = await factory.SeedLineAsync(world.Tenant, submitted);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var first = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(meals, amount: 30m));
        using var second = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(meals, amount: 20m, merchant: "Bar"));
        using var mileage = await member.PostAsJsonAsync($"{Root}/reports/{report}/mileage-claims", Journey());
        var firstId = (await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        var mileageLine = (await mileage.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();

        using var removed = await member.DeleteAsync($"{Root}/reports/{report}/lines/{firstId}");
        using var removedMileage = await member.DeleteAsync($"{Root}/reports/{report}/lines/{mileageLine}");
        using var again = await member.DeleteAsync($"{Root}/reports/{report}/lines/{firstId}");
        using var wrongReport = await member.DeleteAsync($"{Root}/reports/{report}/lines/{elsewhere}");
        using var locked = await member.DeleteAsync($"{Root}/reports/{submitted}/lines/{frozen}");
        using var denied = await reader.DeleteAsync($"{Root}/reports/{report}/lines/{firstId}");
        var body = await removed.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("data").ValueKind);
        Assert.Equal(82.10m, body.GetProperty("meta").GetProperty("report_totals").GetProperty("total_amount").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, removedMileage.StatusCode);
        Assert.Equal(0, await factory.MileageCountAsync(report));
        Assert.Equal(1, await factory.LiveLineCountAsync(report));
        Assert.Equal(20m, (await factory.ReportAsync(report)).TotalAmount);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, wrongReport.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(2, await factory.AuditCountAsync(report, "line_removed"));
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
    }

    /// <summary>A line paid with the card is linked to its statement line, which is matched when it is covered and freed when the line goes away.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lines_LinkAndFreeTheCardStatementLine()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseLineCard");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var report = await factory.SeedReportAsync(world.Tenant, memberId);
        var card = await factory.SeedCardAsync(world.Tenant);
        var statement = await factory.SeedTransactionAsync(world.Tenant, card, amount: 50m);
        var ignored = await factory.SeedTransactionAsync(world.Tenant, card, amount: 50m, status: "ignored");
        var dollars = await factory.SeedTransactionAsync(world.Tenant, card, amount: 50m, currency: "USD");
        var meals = await factory.CategoryIdAsync("meals");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var linked = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(meals, amount: 50m, transaction: statement));
        using var tooMuch = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(meals, amount: 1m, merchant: "Bar", transaction: statement));
        using var ignoredLine = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(meals, transaction: ignored));
        using var otherCurrency = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(meals, transaction: dollars));
        var data = (await linked.ReadJsonAsync()).GetProperty("data");
        var lineId = Guid.Parse(data.GetProperty("id").GetString()!);

        Assert.Equal(HttpStatusCode.Created, linked.StatusCode);
        Assert.Equal("corporate_card", data.GetProperty("payment_method").GetString());
        Assert.False(data.GetProperty("is_reimbursable").GetBoolean());
        Assert.True(data.GetProperty("is_traceable_payment").GetBoolean());
        Assert.Equal(statement.ToString(), data.GetProperty("corporate_card_transaction_id").GetString());
        var matched = await factory.TransactionAsync(statement);
        Assert.Equal("matched", matched.Status);
        Assert.Equal(50m, matched.MatchedAmount);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.True((await tooMuch.ReadJsonAsync()).HasError("corporate_card_transaction_id"));
        Assert.True((await ignoredLine.ReadJsonAsync()).HasError("corporate_card_transaction_id"));
        Assert.True((await otherCurrency.ReadJsonAsync()).HasError("corporate_card_transaction_id"));
        Assert.Equal(0m, (await factory.ReportAsync(report)).ReimbursableAmount);

        using var detached = await member.PutAsJsonAsync($"{Root}/reports/{report}/lines/{lineId}", Line(meals, amount: 50m));
        var freed = await factory.TransactionAsync(statement);
        Assert.Equal(HttpStatusCode.OK, detached.StatusCode);
        Assert.Equal("unmatched", freed.Status);
        Assert.Equal(0m, freed.MatchedAmount);

        using var relinked = await member.PutAsJsonAsync($"{Root}/reports/{report}/lines/{lineId}", Line(meals, amount: 50m, transaction: statement));
        var covered = await factory.TransactionAsync(statement);
        using var removed = await member.DeleteAsync($"{Root}/reports/{report}/lines/{lineId}");
        Assert.Equal(HttpStatusCode.OK, relinked.StatusCode);
        Assert.Equal("matched", covered.Status);
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal("unmatched", (await factory.TransactionAsync(statement)).Status);
    }

    /// <summary>Cancelling or deleting a report gives its card statement lines back.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CancelAndDelete_ReleaseTheCardStatementLines()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseCardRelease");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var toCancel = await factory.SeedReportAsync(world.Tenant, memberId);
        var toDelete = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0002");
        var card = await factory.SeedCardAsync(world.Tenant);
        var first = await factory.SeedTransactionAsync(world.Tenant, card, amount: 40m);
        var second = await factory.SeedTransactionAsync(world.Tenant, card, amount: 25m, day: "2028-03-11");
        var meals = await factory.CategoryIdAsync("meals");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var one = await member.PostAsJsonAsync($"{Root}/reports/{toCancel}/lines", Line(meals, amount: 40m, transaction: first));
        using var two = await member.PostAsJsonAsync($"{Root}/reports/{toDelete}/lines", Line(meals, amount: 25m, transaction: second));
        var lineId = Guid.Parse((await one.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!);
        Assert.Equal("matched", (await factory.TransactionAsync(first)).Status);
        Assert.Equal("matched", (await factory.TransactionAsync(second)).Status);

        using var cancelled = await member.PostAsync($"{Root}/reports/{toCancel}/cancel", null);
        using var deleted = await member.DeleteAsync($"{Root}/reports/{toDelete}");

        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        var released = await factory.TransactionAsync(first);
        Assert.Equal("unmatched", released.Status);
        Assert.Equal(0m, released.MatchedAmount);
        Assert.Null((await factory.LineAsync(lineId)).CorporateCardTransactionId);
        Assert.Equal(1, await factory.AuditCountAsync(toCancel, "card_released"));
        Assert.Equal("unmatched", (await factory.TransactionAsync(second)).Status);
    }

    /// <summary>A journey is priced with the rate of the day, becomes a mileage line shown with its details and is removed with its claim.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MileageClaims_AddAndRemoveTheJourney()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseMileage");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var report = await factory.SeedReportAsync(world.Tenant, memberId);
        var other = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0002");
        var submitted = await factory.SeedReportAsync(world.Tenant, memberId, "submitted", number: "ER-2028-0003");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var created = await member.PostAsJsonAsync($"{Root}/reports/{report}/mileage-claims", new
        {
            expense_date = "2028-03-10",
            origin_address = "Via Roma 1, Milan",
            destination_address = "Via Torino 2, Turin",
            waypoint_addresses = new[] { "Novara" },
            distance_km = 100,
            is_round_trip = true,
            vehicle_class_code = "FIAT-PANDA-HYBRID",
            vehicle_make_model = "Fiat Panda",
            annual_km_bracket = 30000,
            description = "Client visit",
            billable_to_customer = true,
        });
        var line = (await created.ReadJsonAsync()).GetProperty("data");
        var mileage = line.GetProperty("mileage");
        var claimId = mileage.GetProperty("id").GetString();
        using var shown = await member.GetAsync($"{Root}/reports/{report}");
        var shownLine = (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("lines")[0];

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("mileage", line.GetProperty("category").GetProperty("code").GetString());
        Assert.Equal(62.10m, line.GetProperty("amount_in_base_currency").AsDecimal());
        Assert.Equal("Via Roma 1, Milan - Via Torino 2, Turin", line.GetProperty("merchant_name").GetString());
        Assert.True(line.GetProperty("billable_to_customer").GetBoolean());
        Assert.Equal(200m, mileage.GetProperty("distance_km").AsDecimal());
        Assert.True(mileage.GetProperty("is_round_trip").GetBoolean());
        Assert.Equal(0.3105m, mileage.GetProperty("rate_per_km").AsDecimal());
        Assert.Equal(62.10m, mileage.GetProperty("calculated_amount").AsDecimal());
        Assert.Equal("IT_ACI_TABLE", mileage.GetProperty("calculation_source").GetString());
        Assert.Equal("Novara", Assert.Single(mileage.GetProperty("waypoint_addresses").EnumerateArray()).GetString());
        Assert.Equal("FIAT-PANDA-HYBRID", mileage.GetProperty("vehicle_class_code").GetString());
        Assert.Equal(claimId, shownLine.GetProperty("mileage").GetProperty("id").GetString());
        Assert.Equal(62.10m, (await factory.ReportAsync(report)).TotalAmount);
        Assert.Equal(1, await factory.AuditCountAsync(report, "mileage_added"));

        using var wrongReport = await member.DeleteAsync($"{Root}/reports/{other}/mileage-claims/{claimId}");
        using var locked = await member.DeleteAsync($"{Root}/reports/{submitted}/mileage-claims/{claimId}");
        using var denied = await reader.DeleteAsync($"{Root}/reports/{report}/mileage-claims/{claimId}");
        using var removed = await member.DeleteAsync($"{Root}/reports/{report}/mileage-claims/{claimId}");
        using var again = await member.DeleteAsync($"{Root}/reports/{report}/mileage-claims/{claimId}");
        Assert.Equal(HttpStatusCode.NotFound, wrongReport.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, await factory.LiveLineCountAsync(report));
        Assert.Equal(0m, (await factory.ReportAsync(report)).TotalAmount);
        Assert.Equal(1, await factory.AuditCountAsync(report, "mileage_removed"));
    }

    /// <summary>A journey needs its date, its two ends, a distance and a vehicle with a known rate.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MileageClaims_RejectInvalidRequests()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseMileageInvalid");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var report = await factory.SeedReportAsync(world.Tenant, memberId);
        var submitted = await factory.SeedReportAsync(world.Tenant, memberId, "submitted", number: "ER-2028-0002");
        var foreign = await factory.SeedReportAsync(world.Tenant, world.Owner, number: "ER-2028-0003");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var empty = await member.PostAsJsonAsync($"{Root}/reports/{report}/mileage-claims", new { });
        using var limits = await member.PostAsJsonAsync($"{Root}/reports/{report}/mileage-claims", new
        {
            expense_date = "2028-03-10",
            origin_address = "a",
            destination_address = "b",
            distance_km = 0,
            vehicle_class_code = "FIAT-PANDA-HYBRID",
            vehicle_id = Guid.Empty,
            project_id = Guid.Empty,
        });
        using var unknown = await member.PostAsJsonAsync($"{Root}/reports/{report}/mileage-claims", Journey(vehicle: "NOPE"));
        using var locked = await member.PostAsJsonAsync($"{Root}/reports/{submitted}/mileage-claims", Journey());
        using var stranger = await member.PostAsJsonAsync($"{Root}/reports/{foreign}/mileage-claims", Journey());
        using var missing = await member.PostAsJsonAsync($"{Root}/reports/{Guid.NewGuid()}/mileage-claims", Journey());
        using var denied = await reader.PostAsJsonAsync($"{Root}/reports/{report}/mileage-claims", Journey());
        using var unauthorized = await anonymous.PostAsJsonAsync($"{Root}/reports/{report}/mileage-claims", Journey());

        var emptyBody = await empty.ReadJsonAsync();
        foreach (var key in new[] { "expense_date", "origin_address", "destination_address", "distance_km", "vehicle_class_code" })
        {
            Assert.True(emptyBody.HasError(key), key);
        }

        var limitBody = await limits.ReadJsonAsync();
        foreach (var key in new[] { "distance_km", "vehicle_id", "project_id" })
        {
            Assert.True(limitBody.HasError(key), key);
        }

        Assert.True((await unknown.ReadJsonAsync()).HasError("vehicle_class_code"));
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(0, await factory.MileageCountAsync(report));
    }

    /// <summary>A per-diem allowance is calculated on the trip, listed with the report and removed again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PerDiems_AddAndRemoveTheAllowance()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpensePerDiem");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var report = await factory.SeedReportAsync(world.Tenant, memberId);
        var other = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0002");
        var submitted = await factory.SeedReportAsync(world.Tenant, memberId, "submitted", number: "ER-2028-0003");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var created = await member.PostAsJsonAsync($"{Root}/reports/{report}/per-diems", Trip(rate: 60m));
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var allowanceId = data.GetProperty("id").GetString();
        using var shown = await member.GetAsync($"{Root}/reports/{report}");
        var shownData = (await shown.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("IT", data.GetProperty("country_code").GetString());
        Assert.Equal(2m, data.GetProperty("days_count").AsDecimal());
        Assert.Equal(60m, data.GetProperty("allowance_rate_per_day").AsDecimal());
        Assert.Equal(120m, data.GetProperty("gross_allowance_amount").AsDecimal());
        Assert.Equal(1, shownData.GetProperty("per_diems").GetArrayLength());
        Assert.Equal(120m, shownData.GetProperty("total_amount").AsDecimal());
        Assert.Equal(120m, (await factory.ReportAsync(report)).TotalAmount);
        Assert.Equal(1, await factory.AuditCountAsync(report, "per_diem_added"));

        using var wrongReport = await member.DeleteAsync($"{Root}/reports/{other}/per-diems/{allowanceId}");
        using var locked = await member.DeleteAsync($"{Root}/reports/{submitted}/per-diems/{allowanceId}");
        using var denied = await reader.DeleteAsync($"{Root}/reports/{report}/per-diems/{allowanceId}");
        using var removed = await member.DeleteAsync($"{Root}/reports/{report}/per-diems/{allowanceId}");
        using var again = await member.DeleteAsync($"{Root}/reports/{report}/per-diems/{allowanceId}");
        Assert.Equal(HttpStatusCode.NotFound, wrongReport.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, await factory.PerDiemCountAsync(report));
        Assert.Equal(0m, (await factory.ReportAsync(report)).TotalAmount);
        Assert.Equal(1, await factory.AuditCountAsync(report, "per_diem_removed"));
    }

    /// <summary>An allowance needs its country, kind, method and a trip that ends after it starts.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PerDiems_RejectInvalidRequests()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpensePerDiemInvalid");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var report = await factory.SeedReportAsync(world.Tenant, memberId);
        var submitted = await factory.SeedReportAsync(world.Tenant, memberId, "submitted", number: "ER-2028-0002");
        var foreign = await factory.SeedReportAsync(world.Tenant, world.Owner, number: "ER-2028-0003");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var empty = await member.PostAsJsonAsync($"{Root}/reports/{report}/per-diems", new { });
        using var reversed = await member.PostAsJsonAsync($"{Root}/reports/{report}/per-diems", new { country_code = "IT", destination_type = "moon", allowance_method = "magic", trip_start_at = "2028-03-02T08:00:00Z", trip_end_at = "2028-03-01T08:00:00Z", allowance_rate_per_day = -1 });
        using var locked = await member.PostAsJsonAsync($"{Root}/reports/{submitted}/per-diems", Trip());
        using var stranger = await member.PostAsJsonAsync($"{Root}/reports/{foreign}/per-diems", Trip());
        using var missing = await member.PostAsJsonAsync($"{Root}/reports/{Guid.NewGuid()}/per-diems", Trip());
        using var denied = await reader.PostAsJsonAsync($"{Root}/reports/{report}/per-diems", Trip());
        using var unauthorized = await anonymous.PostAsJsonAsync($"{Root}/reports/{report}/per-diems", Trip());

        var emptyBody = await empty.ReadJsonAsync();
        foreach (var key in new[] { "country_code", "destination_type", "allowance_method", "trip_start_at", "trip_end_at" })
        {
            Assert.True(emptyBody.HasError(key), key);
        }

        var reversedBody = await reversed.ReadJsonAsync();
        foreach (var key in new[] { "destination_type", "allowance_method", "trip_end_at", "allowance_rate_per_day" })
        {
            Assert.True(reversedBody.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(0, await factory.PerDiemCountAsync(report));
    }

    /// <summary>A report is submitted, reviewed and rejected, then edited and submitted again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Workflow_SubmitReviewRejectAndResubmit()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseWorkflow");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var report = await factory.SeedReportAsync(world.Tenant, memberId);
        _ = await factory.SeedLineAsync(world.Tenant, report, amount: 50m);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var early = await owner.PostAsync($"{Root}/reports/{report}/start-review", null);
        using var submitted = await member.PostAsync($"{Root}/reports/{report}/submit", null);
        using var twice = await member.PostAsync($"{Root}/reports/{report}/submit", null);
        using var memberReview = await member.PostAsync($"{Root}/reports/{report}/start-review", null);
        using var review = await owner.PostAsync($"{Root}/reports/{report}/start-review", null);
        using var memberReject = await member.PostAsJsonAsync($"{Root}/reports/{report}/reject", new { reason = "No" });
        using var noReason = await owner.PostAsJsonAsync($"{Root}/reports/{report}/reject", new { comment = "x" });
        using var noBody = await owner.PostAsync($"{Root}/reports/{report}/reject", null);
        using var limits = await owner.PostAsJsonAsync($"{Root}/reports/{report}/reject", new { reason = new string('r', 1001), comment = new string('c', 1001) });
        using var rejected = await owner.PostAsJsonAsync($"{Root}/reports/{report}/reject", new { reason = "  Receipts are missing  ", comment = "see mail" });
        using var rejectedTwice = await owner.PostAsJsonAsync($"{Root}/reports/{report}/reject", new { reason = "again" });

        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        var data = (await submitted.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("submitted", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("submitted_at").ValueKind);
        Assert.Equal(50m, data.GetProperty("total_amount").AsDecimal());
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberReview.StatusCode);
        Assert.Equal("under_review", (await review.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, memberReject.StatusCode);
        Assert.True((await noReason.ReadJsonAsync()).HasError("reason"));
        Assert.True((await noBody.ReadJsonAsync()).HasError("reason"));
        var limitBody = await limits.ReadJsonAsync();
        Assert.True(limitBody.HasError("reason"));
        Assert.True(limitBody.HasError("comment"));
        var rejectedData = (await rejected.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("rejected", rejectedData.GetProperty("status").GetString());
        Assert.Equal("Receipts are missing", rejectedData.GetProperty("rejection_reason").GetString());
        Assert.Equal(HttpStatusCode.Conflict, rejectedTwice.StatusCode);
        Assert.Equal(1, await factory.AuditCountAsync(report, "review_started"));
        Assert.Equal(1, await factory.AuditCountAsync(report, "rejected"));

        var meals = await factory.CategoryIdAsync("meals");
        var receipt = await factory.SeedReceiptAsync(world.Tenant, "workflow");
        // A date to come blocks the submission: the added line is in the past, which only warns about the period
        using var edited = await member.PostAsJsonAsync($"{Root}/reports/{report}/lines", Line(meals, amount: 15m, merchant: "Bar", receipt: receipt, date: "2026-03-10"));
        using var resubmitted = await member.PostAsync($"{Root}/reports/{report}/submit", null);
        var again = (await resubmitted.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, edited.StatusCode);
        Assert.Equal("submitted", again.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, again.GetProperty("rejection_reason").ValueKind);
        Assert.Equal(65m, again.GetProperty("total_amount").AsDecimal());
        Assert.Equal(2, await factory.AuditCountAsync(report, "submitted"));
    }

    /// <summary>A report that is empty, has a blocking violation, is foreign or is read-only cannot be submitted, and unknown reports are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Submit_RefusesIncompleteReports()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseSubmitRefused");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var empty = await factory.SeedReportAsync(world.Tenant, memberId);
        var blocked = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0002");
        _ = await factory.SeedLineAsync(world.Tenant, blocked, violationsJson: /*lang=json,strict*/ """[{"code":"receipt_required","severity":"blocking","params":{}}]""");
        var allowanceOnly = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0003");
        await factory.SeedPerDiemAsync(world.Tenant, allowanceOnly, taxable: 0m);
        var foreign = await factory.SeedReportAsync(world.Tenant, world.Owner, number: "ER-2028-0004");
        var approved = await factory.SeedReportAsync(world.Tenant, memberId, "approved", number: "ER-2028-0005");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var noLines = await member.PostAsync($"{Root}/reports/{empty}/submit", null);
        using var violation = await member.PostAsync($"{Root}/reports/{blocked}/submit", null);
        using var allowance = await member.PostAsync($"{Root}/reports/{allowanceOnly}/submit", null);
        using var stranger = await member.PostAsync($"{Root}/reports/{foreign}/submit", null);
        using var paid = await member.PostAsync($"{Root}/reports/{approved}/submit", null);
        using var missing = await member.PostAsync($"{Root}/reports/{Guid.NewGuid()}/submit", null);
        using var denied = await reader.PostAsync($"{Root}/reports/{empty}/submit", null);
        using var unauthorized = await anonymous.PostAsync($"{Root}/reports/{empty}/submit", null);
        using var reviewMissing = await member.PostAsync($"{Root}/reports/{Guid.NewGuid()}/start-review", null);
        using var rejectMissing = await member.PostAsJsonAsync($"{Root}/reports/{Guid.NewGuid()}/reject", new { reason = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noLines.StatusCode);
        Assert.True((await noLines.ReadJsonAsync()).HasError("lines"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, violation.StatusCode);
        Assert.True((await violation.ReadJsonAsync()).HasError("lines"));
        Assert.Equal(HttpStatusCode.OK, allowance.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, paid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, reviewMissing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, rejectMissing.StatusCode);
        Assert.Equal("draft", (await factory.ReportAsync(empty)).Status);
    }

    /// <summary>Finance downloads the file written when a payout is exported; a missing file, a foreign payout and other roles are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PayoutFile_IsDownloadedByFinance()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpensePayoutFile");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var approved = await factory.SeedReportAsync(world.Tenant, memberId, "approved", number: "ER-2028-0001", total: 120m, approved: 100m);
        var other = await factory.SeedReportAsync(world.Tenant, memberId, "approved", number: "ER-2028-0002", total: 10m, approved: 10m);
        var noFile = await factory.SeedPayoutWithoutFileAsync(world.Tenant, approved);
        using var accountant = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var export = await accountant.PostAsJsonAsync($"{Root}/reports/{approved}/export-payout", new { channel = "pain001" });
        var payoutId = (await export.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();

        using var file = await accountant.GetAsync($"{Root}/reports/{approved}/payouts/{payoutId}/file");
        using var wrongReport = await accountant.GetAsync($"{Root}/reports/{other}/payouts/{payoutId}/file");
        using var withoutFile = await accountant.GetAsync($"{Root}/reports/{approved}/payouts/{noFile}/file");
        using var unknown = await accountant.GetAsync($"{Root}/reports/{approved}/payouts/{Guid.NewGuid()}/file");
        using var unknownReport = await accountant.GetAsync($"{Root}/reports/{Guid.NewGuid()}/payouts/{payoutId}/file");
        using var forbidden = await member.GetAsync($"{Root}/reports/{approved}/payouts/{payoutId}/file");
        using var unauthorized = await anonymous.GetAsync($"{Root}/reports/{approved}/payouts/{payoutId}/file");
        var text = await file.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, file.StatusCode);
        Assert.Equal("application/json", file.Content.Headers.ContentType?.MediaType);
        Assert.Contains("ER-2028-0001", text, StringComparison.Ordinal);
        Assert.Contains("100.00", text, StringComparison.Ordinal);
        Assert.Equal("ER-2028-0001-pain001.json", file.Content.Headers.ContentDisposition?.FileName?.Trim('"'));
        Assert.Equal(HttpStatusCode.NotFound, wrongReport.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, withoutFile.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownReport.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    private static object Line(
        Guid category,
        decimal amount = 50m,
        string merchant = "Trattoria da Mario",
        string currency = "EUR",
        decimal? exchangeRate = null,
        decimal? vatRate = null,
        decimal? vatAmount = null,
        bool? traceable = null,
        Guid? receipt = null,
        Guid? transaction = null,
        string date = "2028-03-10") => new
        {
            expense_date = date,
            category_id = category,
            merchant_name = merchant,
            original_amount = amount,
            original_currency = currency,
            exchange_rate = exchangeRate,
            vat_rate = vatRate,
            vat_amount = vatAmount,
            payment_method = "employee_out_of_pocket",
            is_traceable_payment = traceable,
            receipt_id = receipt,
            corporate_card_transaction_id = transaction,
        };

    private static object Journey(string vehicle = "FIAT-PANDA-HYBRID") => new
    {
        expense_date = "2028-03-10",
        origin_address = "Milan",
        destination_address = "Turin",
        distance_km = 100,
        is_round_trip = true,
        vehicle_class_code = vehicle,
        annual_km_bracket = 30000,
    };

    private static object Trip(decimal? rate = null) => new
    {
        country_code = "IT",
        destination_type = "domestic",
        allowance_method = "flat_rate",
        trip_start_at = "2028-03-01T08:00:00Z",
        trip_end_at = "2028-03-02T09:00:00Z",
        allowance_rate_per_day = rate,
    };
}
