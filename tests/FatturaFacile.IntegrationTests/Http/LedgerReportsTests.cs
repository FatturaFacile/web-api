// <copyright file="LedgerReportsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerReportsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string March = "from=2026-03-01&to=2026-03-31";

    [Fact]
    public async Task TrialBalance_SumsThePostedJournals()
    {
        var (http, _) = await SetUpAsync("RpTrial");
        using var client = http;

        var report = await client.ReadDataAsync($"{ReportsRoot}/trial-balance?{March}");
        var rows = report.GetProperty("rows");

        Assert.Equal(4, report.GetProperty("columns").GetInt32());
        Assert.Equal(["1100", "4000", "6000"], rows.EnumerateArray().Select(r => r.GetProperty("account_code").GetString()));
        Assert.Equal(("150.0000", "40.0000", "110.0000", "0.0000"), TrialRow(rows[0]));
        Assert.Equal(("0.0000", "150.0000", "0.0000", "150.0000"), TrialRow(rows[1]));
        Assert.Equal(("40.0000", "0.0000", "40.0000", "0.0000"), TrialRow(rows[2]));
        Assert.Equal(("190.0000", "190.0000", "150.0000", "150.0000"), TrialRow(report.GetProperty("totals")));
        Assert.True(report.GetProperty("is_balanced").GetBoolean());
        Assert.Equal("statutory", report.GetProperty("ledger").GetString());
        Assert.Equal(JsonValueKind.Null, report.GetProperty("comparison").ValueKind);
        Assert.Equal(report.GetProperty("currency").GetString(), report.GetProperty("presentation_currency").GetString());
        Assert.Equal(JsonValueKind.Null, report.GetProperty("presentation_rate").ValueKind);
    }

    [Fact]
    public async Task TrialBalance_SupportsTwoColumnsComparisonLedgerAndCurrency()
    {
        var (http, _) = await SetUpAsync("RpTrialOptions");
        using var client = http;

        var two = await client.ReadDataAsync($"{ReportsRoot}/trial-balance?{March}&columns=2");
        var compared = await client.ReadDataAsync($"{ReportsRoot}/trial-balance?{March}&compare_from=2026-04-01&compare_to=2026-04-30");
        var tax = await client.ReadDataAsync($"{ReportsRoot}/trial-balance?{March}&ledger=tax");
        var currency = await client.ReadDataAsync($"{ReportsRoot}/trial-balance?{March}&presentation_currency=EUR");
        var comparison = compared.GetProperty("comparison");

        Assert.Equal(2, two.GetProperty("columns").GetInt32());
        Assert.Equal(JsonValueKind.Null, two.GetProperty("rows")[0].GetProperty("debit").ValueKind);
        Assert.Equal("110.0000", two.GetProperty("rows")[0].GetProperty("balance_debit").GetString());
        Assert.Equal(JsonValueKind.Null, two.GetProperty("totals").GetProperty("credit").ValueKind);
        Assert.Equal(3, comparison.GetProperty("rows").GetArrayLength());
        Assert.Equal("0.0000", comparison.GetProperty("totals").GetProperty("debit").GetString());
        Assert.Equal("150.0000", comparison.GetProperty("totals").GetProperty("balance_debit").GetString());
        Assert.Equal(0, tax.GetProperty("rows").GetArrayLength());
        Assert.Equal("tax", tax.GetProperty("ledger").GetString());
        Assert.Equal("EUR", currency.GetProperty("presentation_currency").GetString());
    }

    [Fact]
    public async Task TrialBalance_ShowsTheOpeningBalanceOfEarlierPostings()
    {
        var (http, _) = await SetUpAsync("RpTrialOpening");
        using var client = http;

        var april = await client.ReadDataAsync($"{ReportsRoot}/trial-balance?from=2026-04-01&to=2026-04-30");
        var filtered = await client.ReadDataAsync($"{ReportsRoot}/trial-balance?{March}&cost_center_id={await CostCenterAsync(client)}");

        Assert.Equal("110.0000", april.GetProperty("rows")[0].GetProperty("balance_debit").GetString());
        Assert.Equal("0.0000", april.GetProperty("rows")[0].GetProperty("debit").GetString());
        Assert.Equal(["4000", "6000"], filtered.GetProperty("rows").EnumerateArray().Select(r => r.GetProperty("account_code").GetString()));
    }

    [Fact]
    public async Task IncomeStatement_ListsRevenueAndExpenses()
    {
        var (http, activity) = await SetUpAsync("RpIncome");
        using var client = http;

        var report = await client.ReadDataAsync($"{ReportsRoot}/income-statement?{March}");
        var byCenter = await client.ReadDataAsync($"{ReportsRoot}/income-statement?{March}&cost_center_id={activity.CostCenter}");
        var compared = await client.ReadDataAsync($"{ReportsRoot}/income-statement?{March}&compare_from=2026-04-01&compare_to=2026-04-30");

        Assert.Equal(("150.0000", "0.0000", "40.0000"), (report.GetProperty("revenue").GetProperty("total").GetString(), report.GetProperty("cost_of_goods_sold").GetProperty("total").GetString(), report.GetProperty("expenses").GetProperty("total").GetString()));
        Assert.Equal(("150.0000", "110.0000"), (report.GetProperty("gross_profit").GetString(), report.GetProperty("net_income").GetString()));
        Assert.Equal("4000", report.GetProperty("revenue").GetProperty("lines")[0].GetProperty("account_code").GetString());
        Assert.Equal(JsonValueKind.Null, report.GetProperty("compare_net_income").ValueKind);
        Assert.Equal(("100.0000", "40.0000", "60.0000"), (byCenter.GetProperty("revenue").GetProperty("total").GetString(), byCenter.GetProperty("expenses").GetProperty("total").GetString(), byCenter.GetProperty("net_income").GetString()));
        Assert.Equal(("0.0000", "0.0000", "2026-04-01"), (compared.GetProperty("compare_gross_profit").GetString(), compared.GetProperty("compare_net_income").GetString(), compared.GetProperty("compare_from").GetString()));
        Assert.Equal("0.0000", compared.GetProperty("revenue").GetProperty("compare_total").GetString());
        Assert.Equal("0.0000", compared.GetProperty("revenue").GetProperty("lines")[0].GetProperty("compare_amount").GetString());
    }

    [Fact]
    public async Task BalanceSheet_BalancesAssetsAgainstTheResultOfTheYear()
    {
        var (http, _) = await SetUpAsync("RpBalance");
        using var client = http;

        var report = await client.ReadDataAsync($"{ReportsRoot}/balance-sheet?as_of=2026-03-31");
        var compared = await client.ReadDataAsync($"{ReportsRoot}/balance-sheet?as_of=2026-03-31&compare_as_of=2026-02-28&presentation_currency=EUR");

        Assert.Equal("1100", Assert.Single(report.GetProperty("assets").GetProperty("lines").EnumerateArray()).GetProperty("account_code").GetString());
        Assert.Equal(("110.0000", "110.0000", "110.0000", "110.0000"), (report.GetProperty("assets").GetProperty("total").GetString(), report.GetProperty("current_result").GetString(), report.GetProperty("total_assets").GetString(), report.GetProperty("total_liabilities_and_equity").GetString()));
        Assert.Equal("0.0000", report.GetProperty("liabilities").GetProperty("total").GetString());
        Assert.True(report.GetProperty("is_balanced").GetBoolean());
        Assert.Equal(JsonValueKind.Null, report.GetProperty("compare_total_assets").ValueKind);
        Assert.Equal(("0.0000", "0.0000", "0.0000", "2026-02-28"), (compared.GetProperty("compare_total_assets").GetString(), compared.GetProperty("compare_total_liabilities_and_equity").GetString(), compared.GetProperty("compare_current_result").GetString(), compared.GetProperty("compare_as_of").GetString()));
    }

    [Fact]
    public async Task Dimensions_GroupTheResultByCostCenter()
    {
        var (http, activity) = await SetUpAsync("RpDimensions");
        using var client = http;

        var costCenters = await client.ReadDataAsync($"{ReportsRoot}/dimensions?dimension=cost_center&{March}");
        var profitCenters = await client.ReadDataAsync($"{ReportsRoot}/dimensions?dimension=profit_center&{March}");
        var projects = await client.ReadDataAsync($"{ReportsRoot}/dimensions?dimension=project&{March}");
        var row = Assert.Single(costCenters.GetProperty("rows").EnumerateArray());

        Assert.Equal((activity.CostCenter, activity.CostCenterCode), (row.GetProperty("dimension_id").GetString(), row.GetProperty("code").GetString()));
        Assert.Equal(("100.0000", "40.0000", "60.0000"), (row.GetProperty("revenue").GetString(), row.GetProperty("expenses").GetString(), row.GetProperty("net_result").GetString()));
        Assert.Equal(("100.0000", "40.0000", "60.0000"), (costCenters.GetProperty("totals").GetProperty("revenue").GetString(), costCenters.GetProperty("totals").GetProperty("expenses").GetString(), costCenters.GetProperty("totals").GetProperty("net_result").GetString()));
        Assert.Equal(0, profitCenters.GetProperty("rows").GetArrayLength());
        Assert.Equal(0, projects.GetProperty("rows").GetArrayLength());
        Assert.Equal("project", projects.GetProperty("dimension").GetString());
    }

    [Fact]
    public async Task AccountLedger_ListsTheLinesWithARunningBalance()
    {
        var (http, activity) = await SetUpAsync("RpCard");
        using var client = http;
        var path = $"{ReportsRoot}/account-ledger?account_id={activity.Accounts.Debit}";

        var card = await client.ReadDataAsync($"{path}&{March}");
        var second = await client.ReadDataAsync($"{path}&{March}&per_page=2&page=2");
        var april = await client.ReadDataAsync($"{path}&from=2026-04-01&to=2026-04-30");
        var tax = await client.ReadDataAsync($"{path}&{March}&ledger=tax");
        var center = await client.ReadDataAsync($"{path}&{March}&cost_center_id={activity.CostCenter}");
        var lines = card.GetProperty("lines");

        Assert.Equal(("1100", "0.0000", "150.0000", "40.0000", "110.0000", 3), (card.GetProperty("account_code").GetString(), card.GetProperty("opening_balance").GetString(), card.GetProperty("total_debit").GetString(), card.GetProperty("total_credit").GetString(), card.GetProperty("closing_balance").GetString(), card.GetProperty("total").GetInt32()));
        Assert.Equal(["100.0000", "60.0000", "110.0000"], lines.EnumerateArray().Select(l => l.GetProperty("balance").GetString()));
        Assert.Equal(("0.0000", "40.0000"), (lines[1].GetProperty("debit").GetString(), lines[1].GetProperty("credit").GetString()));
        Assert.Equal((2, 2, 3), (second.GetProperty("page").GetInt32(), second.GetProperty("per_page").GetInt32(), second.GetProperty("total").GetInt32()));
        Assert.Equal("110.0000", Assert.Single(second.GetProperty("lines").EnumerateArray()).GetProperty("balance").GetString());
        Assert.Equal(("110.0000", 0), (april.GetProperty("opening_balance").GetString(), april.GetProperty("lines").GetArrayLength()));
        Assert.Equal(("tax", 0), (tax.GetProperty("ledger").GetString(), tax.GetProperty("lines").GetArrayLength()));
        Assert.Equal(0, center.GetProperty("lines").GetArrayLength());
    }

    [Fact]
    public async Task AccountLedger_AnUnknownAccountIsNotFound()
    {
        var (http, _) = await SetUpAsync("RpCardMissing");
        using var client = http;

        using var response = await client.GetAtAsync($"{ReportsRoot}/account-ledger?account_id={Guid.NewGuid()}&{March}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Reports_RejectInvalidQueriesWith422()
    {
        var (http, activity) = await SetUpAsync("RpInvalid");
        using var client = http;
        var account = activity.Accounts.Debit;

        Assert.Equal(["from", "to"], await ErrorKeysAsync(client, $"{ReportsRoot}/trial-balance"));
        Assert.Equal(["to"], await ErrorKeysAsync(client, $"{ReportsRoot}/trial-balance?from=2026-03-31&to=2026-03-01"));
        Assert.Equal(["from", "to"], await ErrorKeysAsync(client, $"{ReportsRoot}/trial-balance?from=nope&to=2026-13-45"));
        Assert.Equal(["compare_to"], await ErrorKeysAsync(client, $"{ReportsRoot}/trial-balance?{March}&compare_from=2026-04-01"));
        Assert.Equal(["compare_from"], await ErrorKeysAsync(client, $"{ReportsRoot}/trial-balance?{March}&compare_to=2026-04-01"));
        Assert.Equal(["compare_to"], await ErrorKeysAsync(client, $"{ReportsRoot}/trial-balance?{March}&compare_from=2026-04-30&compare_to=2026-04-01"));
        Assert.Equal(["cost_center_id"], await ErrorKeysAsync(client, $"{ReportsRoot}/trial-balance?{March}&cost_center_id={Guid.NewGuid()}"));
        Assert.Equal(["profit_center_id"], await ErrorKeysAsync(client, $"{ReportsRoot}/income-statement?{March}&profit_center_id={Guid.NewGuid()}"));
        Assert.Equal(["project_id"], await ErrorKeysAsync(client, $"{ReportsRoot}/income-statement?{March}&project_id=nope"));
        Assert.Equal(["ledger"], await ErrorKeysAsync(client, $"{ReportsRoot}/trial-balance?{March}&ledger=other"));
        Assert.Equal(["columns"], await ErrorKeysAsync(client, $"{ReportsRoot}/trial-balance?{March}&columns=3"));
        Assert.Equal(["columns"], await ErrorKeysAsync(client, $"{ReportsRoot}/trial-balance?{March}&columns=x"));
        Assert.Equal(["presentation_currency"], await ErrorKeysAsync(client, $"{ReportsRoot}/income-statement?{March}&presentation_currency=EU"));
        Assert.Equal(["from", "to"], await ErrorKeysAsync(client, $"{ReportsRoot}/income-statement"));
        Assert.Equal(["as_of"], await ErrorKeysAsync(client, $"{ReportsRoot}/balance-sheet"));
        Assert.Equal(["as_of"], await ErrorKeysAsync(client, $"{ReportsRoot}/balance-sheet?as_of=soon"));
        Assert.Equal(["presentation_currency"], await ErrorKeysAsync(client, $"{ReportsRoot}/balance-sheet?as_of=2026-03-31&presentation_currency=EURO"));
        Assert.Equal(["dimension", "from", "to"], await ErrorKeysAsync(client, $"{ReportsRoot}/dimensions"));
        Assert.Equal(["dimension"], await ErrorKeysAsync(client, $"{ReportsRoot}/dimensions?dimension=other&{March}"));
        Assert.Equal(["to"], await ErrorKeysAsync(client, $"{ReportsRoot}/dimensions?dimension=project&from=2026-03-31&to=2026-03-01"));
        Assert.Equal(["account_id", "from", "to"], await ErrorKeysAsync(client, $"{ReportsRoot}/account-ledger"));
        Assert.Equal(["account_id"], await ErrorKeysAsync(client, $"{ReportsRoot}/account-ledger?account_id=nope&{March}"));
        Assert.Equal(["page", "per_page"], await ErrorKeysAsync(client, $"{ReportsRoot}/account-ledger?account_id={account}&{March}&page=0&per_page=501"));
        Assert.Equal(["per_page"], await ErrorKeysAsync(client, $"{ReportsRoot}/account-ledger?account_id={account}&{March}&per_page=0"));
        Assert.Equal(["cost_center_id", "ledger", "profit_center_id", "to"], await ErrorKeysAsync(client, $"{ReportsRoot}/account-ledger?account_id={account}&from=2026-03-31&to=2026-03-01&cost_center_id={Guid.NewGuid()}&profit_center_id={Guid.NewGuid()}&ledger=zzz"));
    }

    [Fact]
    public async Task Reports_AreIsolatedBetweenTenants()
    {
        var (http, activity) = await SetUpAsync("RpIsolation");
        using var client = http;
        var (otherHttp, otherActivity) = await SetUpAsync("RpIsolationOther");
        using var other = otherHttp;
        await LedgerActivity.PostAsync(
            other,
            "2026-03-15",
            [
                new { account_id = otherActivity.Accounts.Debit, debit_amount = 1000 },
                new { account_id = otherActivity.Accounts.Credit, credit_amount = 1000 },
            ]);

        var mine = await client.ReadDataAsync($"{ReportsRoot}/trial-balance?{March}");
        var theirs = await other.ReadDataAsync($"{ReportsRoot}/trial-balance?{March}");
        var income = await client.ReadDataAsync($"{ReportsRoot}/income-statement?{March}");
        using var card = await client.GetAtAsync($"{ReportsRoot}/account-ledger?account_id={otherActivity.Accounts.Debit}&{March}");
        using var center = await client.GetAtAsync($"{ReportsRoot}/trial-balance?{March}&cost_center_id={otherActivity.CostCenter}");

        Assert.Equal("150.0000", mine.GetProperty("totals").GetProperty("balance_debit").GetString());
        Assert.Equal("1150.0000", theirs.GetProperty("totals").GetProperty("balance_debit").GetString());
        Assert.Equal("150.0000", income.GetProperty("revenue").GetProperty("total").GetString());
        Assert.Equal(HttpStatusCode.NotFound, card.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, center.StatusCode);
        Assert.NotEqual(activity.CostCenter, otherActivity.CostCenter);
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("RpAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var activity = await LedgerActivity.SeedAsync(owner);
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var paths = new[]
        {
            $"{ReportsRoot}/trial-balance?{March}",
            $"{ReportsRoot}/income-statement?{March}",
            $"{ReportsRoot}/balance-sheet?as_of=2026-03-31",
            $"{ReportsRoot}/dimensions?dimension=cost_center&{March}",
            $"{ReportsRoot}/account-ledger?account_id={activity.Accounts.Debit}&{March}",
        };

        foreach (var path in paths)
        {
            using var anonymousRead = await anonymous.GetAtAsync(path);
            using var deniedRead = await denied.GetAtAsync(path);
            using var readerRead = await reader.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
            Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        }
    }

    private static (string Debit, string Credit, string BalanceDebit, string BalanceCredit) TrialRow(JsonElement row) =>
        (row.GetProperty("debit").GetString()!, row.GetProperty("credit").GetString()!, row.GetProperty("balance_debit").GetString()!, row.GetProperty("balance_credit").GetString()!);

    private static async Task<string> CostCenterAsync(HttpClient client)
    {
        var centers = await client.ReadDataAsync(CostCentersRoot);
        return centers[0].Id();
    }

    private static async Task<string[]> ErrorKeysAsync(HttpClient client, string path)
    {
        using var response = await client.GetAtAsync(path);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];
    }

    private async Task<(HttpClient Client, LedgerActivity Activity)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        // The scenarios below read the books in euro
        await factory.UseEuroBooksAsync(world.Tenant);
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        return (http, await LedgerActivity.SeedAsync(http));
    }
}
