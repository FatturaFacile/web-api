// <copyright file="LedgerFinancialStatementsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerFinancialStatementsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task TrialBalance_SumsThePostedJournalsOfThePeriod()
    {
        var (http, seed) = await SetUpAsync("FsTrial");
        using var client = http;

        var report = await client.ReadDataAsync($"{FinancialStatementsRoot}/trial-balance?fiscal_period_id={seed.January}");
        var rows = report.GetProperty("rows");

        Assert.Equal(["1100", "3000", "4000", "6000"], rows.EnumerateArray().Select(r => r.GetProperty("account_code").GetString()));
        Assert.Equal(("1300.0000", "100.0000", "1200.0000", "0.0000"), (rows[0].GetProperty("debit").GetString(), rows[0].GetProperty("credit").GetString(), rows[0].GetProperty("balance_debit").GetString(), rows[0].GetProperty("balance_credit").GetString()));
        Assert.True(report.GetProperty("is_balanced").GetBoolean());
        Assert.Equal(("2026-01-01", "2026-01-31"), (report.GetProperty("from").GetString(), report.GetProperty("to").GetString()));
    }

    [Fact]
    public async Task IncomeStatement_ReadsTheRevenueAndTheExpensesOfThePeriod()
    {
        var (http, seed) = await SetUpAsync("FsIncome");
        using var client = http;

        var report = await client.ReadDataAsync($"{FinancialStatementsRoot}/income-statement?fiscal_period_id={seed.January}&presentation_currency=EUR");

        Assert.Equal(("300.0000", "100.0000", "200.0000"), (report.GetProperty("revenue").GetProperty("total").GetString(), report.GetProperty("expenses").GetProperty("total").GetString(), report.GetProperty("net_income").GetString()));
        Assert.Equal("EUR", report.GetProperty("presentation_currency").GetString());
        Assert.Equal(JsonValueKind.Null, report.GetProperty("compare_from").ValueKind);
    }

    [Fact]
    public async Task BalanceSheet_ReadsTheBalancesAtTheEndOfThePeriod()
    {
        var (http, seed) = await SetUpAsync("FsBalance");
        using var client = http;

        var report = await client.ReadDataAsync($"{FinancialStatementsRoot}/balance-sheet?fiscal_period_id={seed.January}");

        Assert.Equal("2026-01-31", report.GetProperty("as_of").GetString());
        Assert.Equal(("1200.0000", "1200.0000", "200.0000", true), (report.GetProperty("total_assets").GetString(), report.GetProperty("total_liabilities_and_equity").GetString(), report.GetProperty("current_result").GetString(), report.GetProperty("is_balanced").GetBoolean()));
    }

    [Fact]
    public async Task CashFlow_PreparesThePeriodByTheIndirectMethod()
    {
        var (http, seed) = await SetUpAsync("FsCash");
        using var client = http;

        var report = await client.ReadDataAsync($"{FinancialStatementsRoot}/cash-flow?fiscal_period_id={seed.January}");

        AssertJanuaryCashFlow(report);
        Assert.Equal(seed.January, report.GetProperty("fiscal_period_id").GetString());
        Assert.Equal(JsonValueKind.Null, report.GetProperty("fiscal_year_id").ValueKind);
        Assert.Equal("net_income", report.GetProperty("operating").GetProperty("lines")[0].GetProperty("category").GetString());
        Assert.Equal("equity", report.GetProperty("financing").GetProperty("lines")[0].GetProperty("category").GetString());
    }

    [Fact]
    public async Task CashFlowStatement_CoversTheWholeFiscalYear()
    {
        var (http, seed) = await SetUpAsync("FsCashYear");
        using var client = http;

        var report = await client.ReadDataAsync($"{FinancialStatementsRoot}/cash-flow-statement?fiscal_year_id={seed.Year}");

        AssertJanuaryCashFlow(report);
        Assert.Equal(seed.Year, report.GetProperty("fiscal_year_id").GetString());
        Assert.Equal(("2026-01-01", "2026-12-31"), (report.GetProperty("from").GetString(), report.GetProperty("to").GetString()));
    }

    [Fact]
    public async Task Comparative_PutsTheYearNextToTheYearBefore()
    {
        var (http, seed) = await SetUpAsync("FsComparative");
        using var client = http;
        var previous = await client.CreateFiscalYearAsync(2025);
        _ = await client.CreateFiscalPeriodAsync(previous.Id(), 2025, 12);
        await LedgerActivity.PostAsync(client, "2025-12-10", [new { account_id = seed.Cash, debit_amount = 50 }, new { account_id = seed.Revenue, credit_amount = 50 }]);

        var report = await client.ReadDataAsync($"{FinancialStatementsRoot}/comparative?fiscal_year_id={seed.Year}");
        var income = report.GetProperty("income_statement");
        var balance = report.GetProperty("balance_sheet");

        Assert.Equal((seed.Year, "FY2026", previous.Id(), "FY2025"), (report.GetProperty("fiscal_year_id").GetString(), report.GetProperty("year_code").GetString(), report.GetProperty("previous_fiscal_year_id").GetString(), report.GetProperty("previous_year_code").GetString()));
        Assert.Equal(("300.0000", "50.0000"), (income.GetProperty("revenue").GetProperty("total").GetString(), income.GetProperty("revenue").GetProperty("compare_total").GetString()));
        Assert.Equal(("1250.0000", "50.0000"), (balance.GetProperty("total_assets").GetString(), balance.GetProperty("compare_total_assets").GetString()));
    }

    [Fact]
    public async Task Comparative_WithoutAPreviousYearHasNoComparison()
    {
        var (http, seed) = await SetUpAsync("FsComparativeNone");
        using var client = http;

        var report = await client.ReadDataAsync($"{FinancialStatementsRoot}/comparative?fiscal_year_id={seed.Year}");

        Assert.Equal(JsonValueKind.Null, report.GetProperty("previous_fiscal_year_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, report.GetProperty("income_statement").GetProperty("revenue").GetProperty("compare_total").ValueKind);
    }

    [Fact]
    public async Task Ratios_ComputeTheLiquidityProfitabilityLeverageAndEfficiencyOfTheYear()
    {
        var (http, seed) = await SetUpAsync("FsRatios");
        using var client = http;

        var report = await client.ReadDataAsync($"{FinancialStatementsRoot}/ratios?fiscal_year_id={seed.Year}");
        var amounts = report.GetProperty("amounts");

        Assert.Equal(seed.Year, report.GetProperty("fiscal_year_id").GetString());
        Assert.Equal(("300.0000", "200.0000", "1200.0000", "1200.0000"), (amounts.GetProperty("revenue").GetString(), amounts.GetProperty("net_income").GetString(), amounts.GetProperty("current_assets").GetString(), amounts.GetProperty("equity").GetString()));
        Assert.Equal(JsonValueKind.Null, report.GetProperty("liquidity").GetProperty("current_ratio").ValueKind);
        Assert.Equal(("1.0000", "0.6667", "0.1667"), (report.GetProperty("profitability").GetProperty("gross_margin").GetString(), report.GetProperty("profitability").GetProperty("net_margin").GetString(), report.GetProperty("profitability").GetProperty("return_on_equity").GetString()));
        Assert.Equal(("0.0000", "1.0000"), (report.GetProperty("leverage").GetProperty("debt_to_equity").GetString(), report.GetProperty("leverage").GetProperty("equity_ratio").GetString()));
        Assert.Equal(("0.2500", JsonValueKind.Null), (report.GetProperty("efficiency").GetProperty("asset_turnover").GetString(), report.GetProperty("efficiency").GetProperty("inventory_days").ValueKind));
    }

    [Fact]
    public async Task Reclassified_LaysTheYearOutByTheStatementScheme()
    {
        var (http, seed) = await SetUpAsync("FsReclassified");
        using var client = http;
        using var created = await client.PostAsJsonAsync(
            StatementSchemesRoot,
            new
            {
                name = "Management P&L",
                statement_type = "income_statement",
                rows = new object[]
                {
                    new { code = "H", label = "Operating", row_type = "heading" },
                    new { code = "REV", label = "Revenue", row_type = "accounts", account_prefixes = new[] { "4" } },
                    new { code = "EXP", label = "Expenses", row_type = "accounts", account_prefixes = new[] { "6" } },
                    new { code = "NET", label = "Net", row_type = "subtotal", formula = new object[] { new { row = "REV", sign = 1 }, new { row = "EXP" } } },
                },
            });
        var scheme = (await created.ReadJsonAsync()).GetProperty("data").Id();

        var report = await client.ReadDataAsync($"{FinancialStatementsRoot}/reclassified?scheme_id={scheme}&fiscal_year_id={seed.Year}");
        var rows = report.GetProperty("rows");

        Assert.Equal(("Management P&L", "income_statement", "EUR"), (report.GetProperty("scheme_name").GetString(), report.GetProperty("statement_type").GetString(), report.GetProperty("currency").GetString()));
        Assert.Equal(["H", "REV", "EXP", "NET"], rows.EnumerateArray().Select(r => r.GetProperty("code").GetString()));
        Assert.Equal(JsonValueKind.Null, rows[0].GetProperty("amount").ValueKind);
        Assert.Equal(["300.0000", "-100.0000", "200.0000"], rows.EnumerateArray().Skip(1).Select(r => r.GetProperty("amount").GetString()));
    }

    [Fact]
    public async Task Reclassified_ALaidOutBalanceSheetStartsFromTheBeginning()
    {
        var (http, seed) = await SetUpAsync("FsReclassifiedBalance");
        using var client = http;
        using var created = await client.PostAsJsonAsync(
            StatementSchemesRoot,
            new { name = "Assets", statement_type = "balance_sheet", rows = new object[] { new { code = "CASH", label = "Cash", row_type = "accounts", account_prefixes = new[] { "11" } } } });
        var scheme = (await created.ReadJsonAsync()).GetProperty("data").Id();

        var report = await client.ReadDataAsync($"{FinancialStatementsRoot}/reclassified?scheme_id={scheme}&fiscal_year_id={seed.Year}");

        Assert.Equal(JsonValueKind.Null, report.GetProperty("from").ValueKind);
        Assert.Equal("1200.0000", report.GetProperty("rows")[0].GetProperty("amount").GetString());
    }

    [Fact]
    public async Task Statements_RejectMissingOrMalformedParametersWith422()
    {
        var (http, seed) = await SetUpAsync("FsInvalid");
        using var client = http;

        foreach (var report in new[] { "trial-balance", "income-statement", "balance-sheet", "cash-flow" })
        {
            Assert.Equal(["fiscal_period_id"], await ErrorKeysAsync(client, $"{FinancialStatementsRoot}/{report}"));
            Assert.Equal(["fiscal_period_id"], await ErrorKeysAsync(client, $"{FinancialStatementsRoot}/{report}?fiscal_period_id=nope"));
            Assert.Equal(["presentation_currency"], await ErrorKeysAsync(client, $"{FinancialStatementsRoot}/{report}?fiscal_period_id={seed.January}&presentation_currency=EURO"));
        }

        foreach (var report in new[] { "cash-flow-statement", "comparative", "ratios" })
        {
            Assert.Equal(["fiscal_year_id"], await ErrorKeysAsync(client, $"{FinancialStatementsRoot}/{report}"));
            Assert.Equal(["fiscal_year_id"], await ErrorKeysAsync(client, $"{FinancialStatementsRoot}/{report}?fiscal_year_id=nope"));
        }

        Assert.Equal(["fiscal_year_id", "scheme_id"], await ErrorKeysAsync(client, $"{FinancialStatementsRoot}/reclassified"));
        Assert.Equal(["fiscal_year_id", "scheme_id"], await ErrorKeysAsync(client, $"{FinancialStatementsRoot}/reclassified?scheme_id=a&fiscal_year_id=b"));
    }

    [Fact]
    public async Task Statements_AnswerAnUnknownPeriodYearOrSchemeWith404()
    {
        var (http, seed) = await SetUpAsync("FsMissing");
        using var client = http;
        var unknown = Guid.NewGuid();

        foreach (var report in new[] { "trial-balance", "income-statement", "balance-sheet", "cash-flow" })
        {
            using var response = await client.GetAtAsync($"{FinancialStatementsRoot}/{report}?fiscal_period_id={unknown}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        foreach (var report in new[] { "cash-flow-statement", "comparative", "ratios" })
        {
            using var response = await client.GetAtAsync($"{FinancialStatementsRoot}/{report}?fiscal_year_id={unknown}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        using var noScheme = await client.GetAtAsync($"{FinancialStatementsRoot}/reclassified?scheme_id={unknown}&fiscal_year_id={seed.Year}");
        Assert.Equal(HttpStatusCode.NotFound, noScheme.StatusCode);
    }

    [Fact]
    public async Task Statements_DoNotShowThePeriodsYearsAndSchemesOfAnotherTenant()
    {
        var (http, seed) = await SetUpAsync("FsIsolation");
        using var client = http;
        var other = await factory.SeedLedgerWorldAsync("FsIsolationOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var scheme = await client.PostAsJsonAsync(StatementSchemesRoot, new { name = "Mine", statement_type = "balance_sheet", rows = new object[] { new { code = "H", label = "Assets", row_type = "heading" } } });
        var schemeId = (await scheme.ReadJsonAsync()).GetProperty("data").Id();

        using var period = await otherHttp.GetAtAsync($"{FinancialStatementsRoot}/trial-balance?fiscal_period_id={seed.January}");
        using var year = await otherHttp.GetAtAsync($"{FinancialStatementsRoot}/ratios?fiscal_year_id={seed.Year}");
        using var foreignScheme = await otherHttp.GetAtAsync($"{FinancialStatementsRoot}/reclassified?scheme_id={schemeId}&fiscal_year_id={seed.Year}");

        Assert.Equal(HttpStatusCode.NotFound, period.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, year.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignScheme.StatusCode);
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("FsAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seed = await StatementsSeed.SeedAsync(owner);
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var paths = new[]
        {
            $"{FinancialStatementsRoot}/trial-balance?fiscal_period_id={seed.January}",
            $"{FinancialStatementsRoot}/income-statement?fiscal_period_id={seed.January}",
            $"{FinancialStatementsRoot}/balance-sheet?fiscal_period_id={seed.January}",
            $"{FinancialStatementsRoot}/cash-flow?fiscal_period_id={seed.January}",
            $"{FinancialStatementsRoot}/cash-flow-statement?fiscal_year_id={seed.Year}",
            $"{FinancialStatementsRoot}/comparative?fiscal_year_id={seed.Year}",
            $"{FinancialStatementsRoot}/ratios?fiscal_year_id={seed.Year}",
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

        using var anonymousScheme = await anonymous.GetAtAsync($"{FinancialStatementsRoot}/reclassified");
        using var deniedScheme = await denied.GetAtAsync($"{FinancialStatementsRoot}/reclassified");
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousScheme.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedScheme.StatusCode);
    }

    private static void AssertJanuaryCashFlow(JsonElement report)
    {
        Assert.Equal("200.0000", report.GetProperty("net_income").GetString());
        Assert.Equal(("200.0000", "0.0000", "1000.0000"), (report.GetProperty("operating").GetProperty("total").GetString(), report.GetProperty("investing").GetProperty("total").GetString(), report.GetProperty("financing").GetProperty("total").GetString()));
        Assert.Equal(("1200.0000", "0.0000", "1200.0000", "1200.0000", "0.0000"), (report.GetProperty("net_cash_change").GetString(), report.GetProperty("opening_cash").GetString(), report.GetProperty("closing_cash").GetString(), report.GetProperty("cash_movement").GetString(), report.GetProperty("unclassified").GetString()));
        Assert.True(report.GetProperty("is_reconciled").GetBoolean());
    }

    private static async Task<string[]> ErrorKeysAsync(HttpClient client, string path)
    {
        using var response = await client.GetAtAsync(path);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];
    }

    private async Task<(HttpClient Client, StatementsSeed Seed)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        // The scenarios below read the books in euro
        await factory.UseEuroBooksAsync(world.Tenant);
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        return (http, await StatementsSeed.SeedAsync(http));
    }
}
