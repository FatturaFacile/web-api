// <copyright file="LedgerWithholdingSettlementsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.EnasarcoTestSupport;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;
using static FatturaFacile.IntegrationTests.Support.WithholdingTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerWithholdingSettlementsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly DateOnly TenthOfMarch = new(2026, 3, 10);

    [Fact]
    public async Task Calculate_SettlesTheMonthFromTheSupplierPayments()
    {
        using var world = await factory.SeedVatWorldAsync("WsCalc");
        var supplier = await factory.AddWithholdingSupplierAsync(world.World.Tenant, "Withheld supplier");
        await factory.AddWithholdingPaymentAsync(world.World.Tenant, supplier, TenthOfMarch, 1020m);

        using var response = await world.Client.PostAsJsonAsync(WithholdingSettlementsRoot + "/calculate", new { year = 2026, month = 3 });
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");
        var line = Assert.Single(data.GetProperty("lines").EnumerateArray());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Withholding settlement calculated successfully", json.GetProperty("message").GetString());
        Assert.Equal((2026, 3, "calculated", "2026-04-16", "200.00", "200.00"), (data.GetProperty("year").GetInt32(), data.GetProperty("month").GetInt32(), data.GetProperty("status").GetString(), data.GetProperty("due_date").GetString(), data.GetProperty("total_withheld").GetString(), data.GetProperty("total_f24").GetString()));
        Assert.Equal((supplier.ToString(), "FT-1", "2026-03-10", "RT01", "A", "1040"), (line.GetProperty("supplier_id").GetString(), line.GetProperty("invoice_number").GetString(), line.GetProperty("paid_at").GetString(), line.GetProperty("withholding_type").GetString(), line.GetProperty("reason").GetString(), line.GetProperty("f24_code").GetString()));
        Assert.Equal(("1220.00", "1000.00", "20.00", "200.00", false), (line.GetProperty("gross_paid").GetString(), line.GetProperty("taxable_amount").GetString(), line.GetProperty("rate_percent").GetString(), line.GetProperty("withheld_amount").GetString(), line.GetProperty("detail_assumed").GetBoolean()));
    }

    [Fact]
    public async Task Calculate_AgainReplacesTheLinesAndAPaidSettlementIsRefused()
    {
        using var world = await factory.SeedVatWorldAsync("WsAgain");
        var supplier = await factory.AddWithholdingSupplierAsync(world.World.Tenant, "Supplier again");
        await factory.AddWithholdingPaymentAsync(world.World.Tenant, supplier, TenthOfMarch, 510m);
        var first = await CalculateAsync(world.Client, 3);
        await factory.AddWithholdingPaymentAsync(world.World.Tenant, supplier, TenthOfMarch.AddDays(5), 510m, "FT-2");

        var second = await CalculateAsync(world.Client, 3);
        using var pay = await world.Client.PostAsJsonAsync($"{WithholdingSettlementsRoot}/{second.Id()}/pay", new { payment_date = "2026-04-16" });
        using var third = await world.Client.PostAsJsonAsync(WithholdingSettlementsRoot + "/calculate", new { year = 2026, month = 3 });

        Assert.Equal(1, first.GetProperty("lines").GetArrayLength());
        Assert.Equal((first.Id(), 2, "200.00"), (second.Id(), second.GetProperty("lines").GetArrayLength(), second.GetProperty("total_withheld").GetString()));
        Assert.Equal(HttpStatusCode.OK, pay.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, third.StatusCode);
        Assert.Contains("month", await ErrorKeysAsync(third));
    }

    [Fact]
    public async Task Calculate_AMonthWithoutPaymentsGivesAnEmptySettlement()
    {
        using var world = await factory.SeedVatWorldAsync("WsEmpty");

        var settlement = await CalculateAsync(world.Client, 5);

        Assert.Equal((0, "0.00", "2026-06-16"), (settlement.GetProperty("lines").GetArrayLength(), settlement.GetProperty("total_withheld").GetString(), settlement.GetProperty("due_date").GetString()));
    }

    [Fact]
    public async Task Calculate_RejectsInvalidBodiesWith422()
    {
        using var world = await factory.SeedVatWorldAsync("WsInvalid");
        const string path = WithholdingSettlementsRoot + "/calculate";

        using var empty = await world.Client.PostAsJsonAsync(path, new { });
        using var ranges = await world.Client.PostAsJsonAsync(path, new { year = 1999, month = 13 });
        using var types = await world.Client.PostAsJsonAsync(path, new { year = "x", month = "y" });

        Assert.All(new[] { empty, ranges, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["month", "year"], await ErrorKeysAsync(empty));
        Assert.Equal(["month", "year"], await ErrorKeysAsync(ranges));
        Assert.Equal(["month", "year"], await ErrorKeysAsync(types));
    }

    [Fact]
    public async Task Index_ListsFiltersAndPagesTheSettlements()
    {
        using var world = await factory.SeedVatWorldAsync("WsIndex");
        var march = await CalculateAsync(world.Client, 3);
        _ = await CalculateAsync(world.Client, 4);
        _ = await world.Client.PostAsJsonAsync($"{WithholdingSettlementsRoot}/{march.Id()}/pay", new { payment_date = "2026-04-16" });

        var all = await world.Client.ReadDataAsync(WithholdingSettlementsRoot);
        var paid = await world.Client.ReadDataAsync(WithholdingSettlementsRoot + "?status=paid");
        var byYear = await world.Client.ReadDataAsync(WithholdingSettlementsRoot + "?year=2025");
        var page = await world.Client.ReadDataAsync(WithholdingSettlementsRoot + "?per_page=1&page=2");
        using var values = await world.Client.GetAtAsync(WithholdingSettlementsRoot + "?grid_values=status");
        using var raw = await world.Client.GetAtAsync(WithholdingSettlementsRoot);
        var json = await raw.ReadJsonAsync();

        Assert.Equal([4, 3], all.EnumerateArray().Select(r => r.GetProperty("month").GetInt32()));
        Assert.False(all[0].TryGetProperty("lines", out _));
        Assert.Equal(march.Id(), Assert.Single(paid.EnumerateArray()).Id());
        Assert.Equal(0, byYear.GetArrayLength());
        Assert.Equal(3, Assert.Single(page.EnumerateArray()).GetProperty("month").GetInt32());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal("Withholding settlements retrieved successfully", json.GetProperty("message").GetString());
        Assert.Equal(50, json.GetProperty("meta").GetProperty("per_page").GetInt32());
    }

    [Fact]
    public async Task Index_RejectsAYearThatIsNotANumber()
    {
        using var world = await factory.SeedVatWorldAsync("WsIndexYear");

        using var response = await world.Client.GetAtAsync(WithholdingSettlementsRoot + "?year=abc");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["year"], await ErrorKeysAsync(response));
    }

    [Fact]
    public async Task Show_ReturnsASettlementWithItsLinesAndAMissingOneIsNotFound()
    {
        using var world = await factory.SeedVatWorldAsync("WsShow");
        var supplier = await factory.AddWithholdingSupplierAsync(world.World.Tenant, "Show supplier");
        await factory.AddWithholdingPaymentAsync(world.World.Tenant, supplier, TenthOfMarch, 1020m);
        var settlement = await CalculateAsync(world.Client, 3);

        using var show = await world.Client.GetAtAsync($"{WithholdingSettlementsRoot}/{settlement.Id()}");
        using var missing = await world.Client.GetAtAsync($"{WithholdingSettlementsRoot}/{Guid.NewGuid()}");
        var data = (await show.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal((settlement.Id(), 1), (data.Id(), data.GetProperty("lines").GetArrayLength()));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task F24_ReturnsOneRowPerTaxCode()
    {
        using var world = await factory.SeedVatWorldAsync("WsF24");
        await factory.SetCountryAsync(world.World.Tenant, "IT", "EUR");
        var supplier = await factory.AddWithholdingSupplierAsync(world.World.Tenant, "F24 supplier");
        await factory.AddWithholdingPaymentAsync(world.World.Tenant, supplier, TenthOfMarch, 1020m);
        await factory.AddWithholdingPaymentAsync(world.World.Tenant, supplier, TenthOfMarch, 1020m, "FT-3", "RT04");
        var settlement = await CalculateAsync(world.Client, 3);

        using var response = await world.Client.GetAtAsync($"{WithholdingSettlementsRoot}/{settlement.Id()}/f24");
        using var missing = await world.Client.GetAtAsync($"{WithholdingSettlementsRoot}/{Guid.NewGuid()}/f24");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var row = Assert.Single(data.GetProperty("rows").EnumerateArray());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("2026-03", "2026-04-16", "200.00", "EUR"), (data.GetProperty("reference_period").GetString(), data.GetProperty("due_date").GetString(), data.GetProperty("total_amount").GetString(), data.GetProperty("currency").GetString()));
        Assert.Equal(("1040", "2026-03", "200.00"), (row.GetProperty("tax_code").GetString(), row.GetProperty("reference_period").GetString(), row.GetProperty("amount").GetString()));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task CertificationExport_DownloadsTheWithholdingsOfTheYearAsCsv()
    {
        using var world = await factory.SeedVatWorldAsync("WsCertification");
        var supplier = await factory.AddWithholdingSupplierAsync(world.World.Tenant, "Certified supplier");
        await factory.AddWithholdingPaymentAsync(world.World.Tenant, supplier, TenthOfMarch, 1020m);
        _ = await CalculateAsync(world.Client, 3);

        using var response = await world.Client.GetAtAsync(WithholdingSettlementsRoot + "/certification-export?year=2026");
        using var empty = await world.Client.GetAtAsync(WithholdingSettlementsRoot + "/certification-export?year=2025");
        var rows = (await response.Content.ReadAsStringAsync()).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        var emptyRows = (await empty.Content.ReadAsStringAsync()).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/csv", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("withholding-certification-2026.csv", response.Content.Headers.ContentDisposition?.FileName);
        Assert.Equal($"2026,{supplier},RT01,A,1,1220.00,1000.00,200.00", rows[1]);
        Assert.Single(emptyRows);
    }

    [Fact]
    public async Task CertificationExport_RequiresAValidYear()
    {
        using var world = await factory.SeedVatWorldAsync("WsCertificationYear");

        using var missing = await world.Client.GetAtAsync(WithholdingSettlementsRoot + "/certification-export");
        using var invalid = await world.Client.GetAtAsync(WithholdingSettlementsRoot + "/certification-export?year=1999");
        using var text = await world.Client.GetAtAsync(WithholdingSettlementsRoot + "/certification-export?year=abc");

        Assert.All(new[] { missing, invalid, text }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["year"], await ErrorKeysAsync(missing));
        Assert.Equal(["year"], await ErrorKeysAsync(invalid));
        Assert.Equal(["year"], await ErrorKeysAsync(text));
    }

    [Fact]
    public async Task Pay_PostsThePaymentEntryWhenABankAccountIsGiven()
    {
        using var world = await factory.SeedVatWorldAsync("WsPay");
        await world.ConfigurePostingAccountsAsync();
        var supplier = await factory.AddWithholdingSupplierAsync(world.World.Tenant, "Pay supplier");
        await factory.AddWithholdingPaymentAsync(world.World.Tenant, supplier, TenthOfMarch, 1020m);
        var settlement = await CalculateAsync(world.Client, 3);

        using var pay = await world.Client.PostAsJsonAsync($"{WithholdingSettlementsRoot}/{settlement.Id()}/pay", new { payment_date = "2026-04-16", bank_account_id = world.Bank });
        var json = await pay.ReadJsonAsync();
        var data = json.GetProperty("data");
        var journal = await world.Client.ReadDataAsync(JournalsRoot + "/" + data.GetProperty("payment_journal_id").GetString());

        Assert.Equal(HttpStatusCode.OK, pay.StatusCode);
        Assert.Equal("Withholding settlement marked as paid", json.GetProperty("message").GetString());
        Assert.Equal(("paid", "2026-04-16", 1), (data.GetProperty("status").GetString(), data.GetProperty("payment_date").GetString(), data.GetProperty("lines").GetArrayLength()));
        Assert.Equal(("withholding_settlement_payment", 2, "2026-04-16"), (journal.GetProperty("source_document_type").GetString(), journal.GetProperty("lines").GetArrayLength(), journal.GetProperty("posting_date").GetString()));
    }

    [Fact]
    public async Task Pay_WithoutABankAccountOnlyMarksTheSettlementPaid()
    {
        using var world = await factory.SeedVatWorldAsync("WsPayNoBank");
        var settlement = await CalculateAsync(world.Client, 3);

        using var pay = await world.Client.PostAsJsonAsync($"{WithholdingSettlementsRoot}/{settlement.Id()}/pay", new { payment_date = "2026-04-16" });
        var data = (await pay.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, pay.StatusCode);
        Assert.Equal(("paid", JsonValueKind.Null), (data.GetProperty("status").GetString(), data.GetProperty("payment_journal_id").ValueKind));
    }

    [Fact]
    public async Task Pay_RefusesWhatCannotBePaid()
    {
        using var world = await factory.SeedVatWorldAsync("WsPayRefused");
        var supplier = await factory.AddWithholdingSupplierAsync(world.World.Tenant, "Refused supplier");
        await factory.AddWithholdingPaymentAsync(world.World.Tenant, supplier, TenthOfMarch, 1020m);
        var settlement = await CalculateAsync(world.Client, 3);
        var path = $"{WithholdingSettlementsRoot}/{settlement.Id()}/pay";

        using var missingDate = await world.Client.PostAsJsonAsync(path, new { });
        using var badDate = await world.Client.PostAsJsonAsync(path, new { payment_date = "16/04/2026", bank_account_id = "no" });
        using var badBank = await world.Client.PostAsJsonAsync(path, new { payment_date = "2026-04-16", bank_account_id = Guid.NewGuid() });
        using var noPeriod = await world.Client.PostAsJsonAsync(path, new { payment_date = "2026-07-16", bank_account_id = world.Bank });
        using var unknown = await world.Client.PostAsJsonAsync($"{WithholdingSettlementsRoot}/{Guid.NewGuid()}/pay", new { payment_date = "2026-04-16" });
        _ = await world.Client.PostAsJsonAsync(path, new { payment_date = "2026-04-16" });
        using var again = await world.Client.PostAsJsonAsync(path, new { payment_date = "2026-04-17" });

        Assert.Equal(["payment_date"], await ErrorKeysAsync(missingDate));
        Assert.Equal(["bank_account_id", "payment_date"], await ErrorKeysAsync(badDate));
        Assert.Equal(["bank_account_id"], await ErrorKeysAsync(badBank));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noPeriod.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    private static async Task<JsonElement> CalculateAsync(HttpClient client, int month)
    {
        using var response = await client.PostAsJsonAsync(WithholdingSettlementsRoot + "/calculate", new { year = 2026, month });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<List<string>> ErrorKeysAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];
}
