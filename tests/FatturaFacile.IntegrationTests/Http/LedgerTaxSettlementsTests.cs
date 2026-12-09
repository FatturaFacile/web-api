// <copyright file="LedgerTaxSettlementsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;
using static FatturaFacile.IntegrationTests.Support.VatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerTaxSettlementsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Calculate_SettlesTheMonthFromTheLedger()
    {
        using var world = await SeedAsync("TsCalc");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);
        _ = await factory.PostPurchaseAsync(world, "2026-03-12", 500m);

        using var response = await world.Client.PostAsJsonAsync(TaxSettlementsRoot + "/calculate", new { year = 2026, period = 3 });
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("VAT settlement calculated successfully", json.GetProperty("message").GetString());
        Assert.Equal(("2026-03", "monthly", "calculated", "2026-03-01", "2026-03-31", "effective"), (data.GetProperty("settlement_period").GetString(), data.GetProperty("period_type").GetString(), data.GetProperty("status").GetString(), data.GetProperty("period_from").GetString(), data.GetProperty("period_to").GetString(), data.GetProperty("regime").GetString()));
        Assert.Equal((220d, 110d, 110d, 0d), (data.GetProperty("output_vat_amount").GetDouble(), data.GetProperty("input_vat_amount").GetDouble(), data.GetProperty("net_vat_payable").GetDouble(), data.GetProperty("net_vat_credit").GetDouble()));
        Assert.Equal(("1000.00", "1220.00", "500.00", "110.00", "0.00"), (data.GetProperty("taxable_turnover").GetString(), data.GetProperty("gross_turnover").GetString(), data.GetProperty("passive_operations").GetString(), data.GetProperty("payable_amount").GetString(), data.GetProperty("previous_credit").GetString()));
        Assert.Equal(JsonValueKind.Array, data.GetProperty("rate_breakdown").ValueKind);
        Assert.Equal("22.00", data.GetProperty("rate_breakdown")[0].GetProperty("rate").GetString());
    }

    [Fact]
    public async Task Calculate_FromAFiscalPeriodTakesItsDates()
    {
        using var world = await SeedAsync("TsPeriod");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);

        using var response = await world.Client.PostAsJsonAsync(TaxSettlementsRoot + "/calculate", new { fiscal_period_id = world.March });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal((world.March, "2026-03", 220d), (data.GetProperty("fiscal_period_id").GetString(), data.GetProperty("settlement_period").GetString(), data.GetProperty("output_vat_amount").GetDouble()));
    }

    [Fact]
    public async Task Calculate_QuarterlyChargesTheInterestOfAnItalianCompany()
    {
        using var world = await SeedAsync("TsQuarter");
        await factory.SetTenantAsync(world.World.Tenant, "IT", fiscalCode: null, vatNumber: null);
        _ = await factory.PostSaleAsync(world, "2026-03-10", 10000m);
        _ = await factory.PostPurchaseAsync(world, "2026-03-12", 5000m);

        using var response = await world.Client.PostAsJsonAsync(TaxSettlementsRoot + "/calculate", new { year = 2026, period = 1, period_type = "quarterly" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(("2026-Q1", "11.00", "1111.00"), (data.GetProperty("settlement_period").GetString(), data.GetProperty("interest_amount").GetString(), data.GetProperty("payable_amount").GetString()));
    }

    [Fact]
    public async Task Calculate_AgainUpdatesTheSettlementAndAPostedOneIsRefused()
    {
        using var world = await SeedAsync("TsAgain");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);
        var first = await world.Client.CalculateMonthAsync(3);
        _ = await factory.PostSaleAsync(world, "2026-03-11", 1000m);

        var second = await world.Client.CalculateMonthAsync(3);
        using var post = await world.Client.PostAsJsonAsync($"{TaxSettlementsRoot}/{second.Id()}/post", new { });
        using var third = await world.Client.PostAsJsonAsync(TaxSettlementsRoot + "/calculate", new { year = 2026, period = 3 });

        Assert.Equal((first.Id(), 440d), (second.Id(), second.GetProperty("output_vat_amount").GetDouble()));
        Assert.Equal(HttpStatusCode.OK, post.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, third.StatusCode);
        Assert.Contains("period", await ErrorKeysAsync(third));
    }

    [Fact]
    public async Task Calculate_RejectsInvalidBodiesWith422()
    {
        using var world = await SeedAsync("TsInvalid");
        const string path = TaxSettlementsRoot + "/calculate";

        using var empty = await world.Client.PostAsJsonAsync(path, new { });
        using var ranges = await world.Client.PostAsJsonAsync(path, new { year = 1999, period = 13, period_type = "weekly" });
        using var quarter = await world.Client.PostAsJsonAsync(path, new { year = 2026, period = 5, period_type = "quarterly" });
        using var types = await world.Client.PostAsJsonAsync(path, new { year = "x", period = "y", fiscal_period_id = "no", period_type = 1 });

        Assert.All(new[] { empty, ranges, quarter, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["fiscal_period_id", "period", "year"], await ErrorKeysAsync(empty));
        Assert.Equal(["period", "period_type", "year"], await ErrorKeysAsync(ranges));
        Assert.Equal(["period"], await ErrorKeysAsync(quarter));
        Assert.Contains("year", await ErrorKeysAsync(types));
        Assert.Contains("fiscal_period_id", await ErrorKeysAsync(types));
    }

    [Fact]
    public async Task Calculate_AnUnknownFiscalPeriodIsNotFound()
    {
        using var world = await SeedAsync("TsNoPeriod");

        using var response = await world.Client.PostAsJsonAsync(TaxSettlementsRoot + "/calculate", new { fiscal_period_id = Guid.NewGuid() });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Index_ListsFiltersAndPagesTheSettlements()
    {
        using var world = await SeedAsync("TsIndex");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);
        var march = await world.Client.CalculateMonthAsync(3);
        _ = await world.Client.CalculateMonthAsync(4);
        _ = await world.Client.PostAsJsonAsync($"{TaxSettlementsRoot}/{march.Id()}/post", new { });

        var all = await world.Client.ReadDataAsync(TaxSettlementsRoot);
        var posted = await world.Client.ReadDataAsync(TaxSettlementsRoot + "?status=posted");
        var byYear = await world.Client.ReadDataAsync(TaxSettlementsRoot + "?year=2025");
        var page = await world.Client.ReadDataAsync(TaxSettlementsRoot + "?per_page=1&page=2");
        using var values = await world.Client.GetAtAsync(TaxSettlementsRoot + "?grid_values=status");
        using var raw = await world.Client.GetAtAsync(TaxSettlementsRoot);
        var json = await raw.ReadJsonAsync();

        Assert.Equal(["2026-04", "2026-03"], all.EnumerateArray().Select(r => r.GetProperty("settlement_period").GetString()));
        Assert.Equal(march.Id(), Assert.Single(posted.EnumerateArray()).Id());
        Assert.Equal(0, byYear.GetArrayLength());
        Assert.Equal("2026-03", Assert.Single(page.EnumerateArray()).GetProperty("settlement_period").GetString());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal("VAT settlements retrieved successfully", json.GetProperty("message").GetString());
        Assert.Equal(50, json.GetProperty("meta").GetProperty("per_page").GetInt32());
    }

    [Fact]
    public async Task Index_RejectsAYearThatIsNotANumber()
    {
        using var world = await SeedAsync("TsIndexYear");

        using var response = await world.Client.GetAtAsync(TaxSettlementsRoot + "?year=abc");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["year"], await ErrorKeysAsync(response));
    }

    [Fact]
    public async Task Show_ReturnsASettlementAndAMissingOneIsNotFound()
    {
        using var world = await SeedAsync("TsShow");
        var settlement = await world.Client.CalculateMonthAsync(3);

        using var show = await world.Client.GetAtAsync($"{TaxSettlementsRoot}/{settlement.Id()}");
        using var missing = await world.Client.GetAtAsync($"{TaxSettlementsRoot}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(settlement.Id(), (await show.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Post_BooksTheSettlementEntryAndRepeatingItIsAConflict()
    {
        using var world = await SeedAsync("TsPost");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);
        _ = await factory.PostPurchaseAsync(world, "2026-03-12", 500m);
        var settlement = await world.Client.CalculateMonthAsync(3);

        using var post = await world.Client.PostAsJsonAsync($"{TaxSettlementsRoot}/{settlement.Id()}/post", new { });
        using var again = await world.Client.PostAsJsonAsync($"{TaxSettlementsRoot}/{settlement.Id()}/post", new { });
        var journal = (await post.ReadJsonAsync()).GetProperty("data");
        using var show = await world.Client.GetAtAsync($"{TaxSettlementsRoot}/{settlement.Id()}");
        var shown = (await show.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, post.StatusCode);
        Assert.Equal(("posted", "vat_settlement", "2026-03-31", 3), (journal.GetProperty("status").GetString(), journal.GetProperty("source_document_type").GetString(), journal.GetProperty("posting_date").GetString(), journal.GetProperty("lines").GetArrayLength()));
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(("posted", journal.Id()), (shown.GetProperty("status").GetString(), shown.GetProperty("settlement_journal_id").GetString()));
        Assert.NotEqual(JsonValueKind.Null, shown.GetProperty("posted_at").ValueKind);
    }

    [Fact]
    public async Task Post_WithoutASettlementAccountUsesTheStandardOne()
    {
        using var world = await SeedAsync("TsPostNoAccount");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);
        var settlement = await world.Client.CalculateMonthAsync(3);
        using var clear = await world.Client.PutAsJsonAsync(TaxSettingsRoot, new { settlement_account_id = (string?)null });

        using var post = await world.Client.PostAsJsonAsync($"{TaxSettlementsRoot}/{settlement.Id()}/post", new { });

        Assert.Equal(HttpStatusCode.OK, clear.StatusCode);
        Assert.Equal(HttpStatusCode.OK, post.StatusCode);
        Assert.Equal("VAT-2026-03", (await post.ReadJsonAsync()).GetProperty("data").GetProperty("entry_number").GetString());
    }

    [Fact]
    public async Task Pay_PostsThePaymentEntryWhenABankAccountIsGiven()
    {
        using var world = await SeedAsync("TsPay");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);
        var settlement = await world.Client.CalculateMonthAsync(3);
        _ = await world.Client.PostAsJsonAsync($"{TaxSettlementsRoot}/{settlement.Id()}/post", new { });

        using var pay = await world.Client.PostAsJsonAsync($"{TaxSettlementsRoot}/{settlement.Id()}/pay", new { payment_date = "2026-04-16", bank_account_id = world.Bank });
        var json = await pay.ReadJsonAsync();
        var data = json.GetProperty("data");
        var journal = await world.Client.ReadDataAsync(JournalsRoot + "/" + data.GetProperty("payment_journal_id").GetString());

        Assert.Equal(HttpStatusCode.OK, pay.StatusCode);
        Assert.Equal("VAT settlement marked as paid", json.GetProperty("message").GetString());
        Assert.Equal(("paid", "2026-04-16"), (data.GetProperty("status").GetString(), data.GetProperty("payment_date").GetString()));
        Assert.Equal(("vat_settlement_payment", 2), (journal.GetProperty("source_document_type").GetString(), journal.GetProperty("lines").GetArrayLength()));
    }

    [Fact]
    public async Task Pay_WithoutABankAccountOnlyMarksTheSettlementPaid()
    {
        using var world = await SeedAsync("TsPayNoBank");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);
        var settlement = await world.Client.CalculateMonthAsync(3);
        _ = await world.Client.PostAsJsonAsync($"{TaxSettlementsRoot}/{settlement.Id()}/post", new { });

        using var pay = await world.Client.PostAsJsonAsync($"{TaxSettlementsRoot}/{settlement.Id()}/pay", new { payment_date = "2026-04-16" });
        var data = (await pay.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, pay.StatusCode);
        Assert.Equal(("paid", JsonValueKind.Null), (data.GetProperty("status").GetString(), data.GetProperty("payment_journal_id").ValueKind));
    }

    [Fact]
    public async Task Pay_RefusesWhatCannotBePaid()
    {
        using var world = await SeedAsync("TsPayRefused");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);
        var settlement = await world.Client.CalculateMonthAsync(3);
        var path = $"{TaxSettlementsRoot}/{settlement.Id()}/pay";

        using var notPosted = await world.Client.PostAsJsonAsync(path, new { payment_date = "2026-04-16" });
        _ = await world.Client.PostAsJsonAsync($"{TaxSettlementsRoot}/{settlement.Id()}/post", new { });
        using var missingDate = await world.Client.PostAsJsonAsync(path, new { });
        using var badDate = await world.Client.PostAsJsonAsync(path, new { payment_date = "16/04/2026", bank_account_id = "no" });
        using var badBank = await world.Client.PostAsJsonAsync(path, new { payment_date = "2026-04-16", bank_account_id = Guid.NewGuid() });
        using var unknown = await world.Client.PostAsJsonAsync($"{TaxSettlementsRoot}/{Guid.NewGuid()}/pay", new { payment_date = "2026-04-16" });

        Assert.Equal(HttpStatusCode.Conflict, notPosted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingDate.StatusCode);
        Assert.Equal(["payment_date"], await ErrorKeysAsync(missingDate));
        Assert.Equal(["bank_account_id", "payment_date"], await ErrorKeysAsync(badDate));
        Assert.Equal(["bank_account_id"], await ErrorKeysAsync(badBank));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    private static async Task<List<string>> ErrorKeysAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];

    private Task<VatWorld> SeedAsync(string label) => factory.SeedVatWorldAsync(label);
}
