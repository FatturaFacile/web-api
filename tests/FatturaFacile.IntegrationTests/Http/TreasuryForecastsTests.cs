// <copyright file="TreasuryForecastsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The liquidity forecast, its scenarios and recurring items, and the treasury KPIs: the cash of the accounts and registers, the open
/// invoices of both sides, the recurring flows, the scenario assumptions, and the refusals.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class TreasuryForecastsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/treasury";
    private const string Scenarios = Root + "/forecast-scenarios";
    private const string Recurring = Root + "/recurring-items";
    private const string Forecast = Root + "/liquidity/forecast";
    private const string Kpis = Root + "/kpis";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Scenarios_AreCreatedActive_ListedByCode_AndRefuseInvalidForms()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrScenarios");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Scenarios, new { code = "STRESS_1", name = "Stress", description = "Late customers", collection_delay_days = 15, disbursement_acceleration_days = -3, sales_growth_factor = 0.8m });
        using var minimal = await client.PostAsJsonAsync(Scenarios, new { code = "A_MIN", name = "Minimal" });
        using var list = await client.GetAtAsync(Scenarios);
        using var values = await client.GetAtAsync(Scenarios + "?grid_values=code");
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var defaults = (await minimal.ReadJsonAsync()).GetProperty("data");

        using var empty = await client.PostAsJsonAsync(Scenarios, new { });
        using var duplicate = await client.PostAsJsonAsync(Scenarios, new { code = "STRESS_1", name = "Again" });
        using var lowercase = await client.PostAsJsonAsync(Scenarios, new { code = "stress", name = "Lower" });
        using var tooLong = await client.PostAsJsonAsync(Scenarios, new { code = new string('A', 51), name = new string('n', 151), description = new string('d', 2001) });
        using var ranges = await client.PostAsJsonAsync(Scenarios, new { code = "R1", name = "Range", collection_delay_days = 366, disbursement_acceleration_days = -366, sales_growth_factor = 5.5m });
        using var decimals = await client.PostAsJsonAsync(Scenarios, new { code = "R2", name = "Decimals", sales_growth_factor = 1.23456m });
        using var negative = await client.PostAsJsonAsync(Scenarios, new { code = "R3", name = "Negative", sales_growth_factor = -0.1m });
        using var nulls = await client.PostAsJsonAsync(Scenarios, new { code = "R4", name = "Nulls", collection_delay_days = (int?)null });
        using var wrongType = await client.PostAsJsonAsync(Scenarios, new { code = 5, name = true, collection_delay_days = "soon", sales_growth_factor = "big" });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("STRESS_1", "Stress", "Late customers", 15, -3, 0.8m, true), (data.GetProperty("code").GetString(), data.GetProperty("name").GetString(), data.GetProperty("description").GetString(), data.GetProperty("collection_delay_days").GetInt32(), data.GetProperty("disbursement_acceleration_days").GetInt32(), data.GetProperty("sales_growth_factor").AsDecimal(), data.GetProperty("is_active").GetBoolean()));
        Assert.Equal((0, 0, 1m), (defaults.GetProperty("collection_delay_days").GetInt32(), defaults.GetProperty("disbursement_acceleration_days").GetInt32(), defaults.GetProperty("sales_growth_factor").AsDecimal()));
        Assert.Equal(["A_MIN", "STRESS_1"], (await list.ReadJsonAsync()).Strings("code"));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("code", "name");
        (await duplicate.ReadJsonAsync()).AssertErrors("code");
        (await lowercase.ReadJsonAsync()).AssertErrors("code");
        (await tooLong.ReadJsonAsync()).AssertErrors("code", "name", "description");
        (await ranges.ReadJsonAsync()).AssertErrors("collection_delay_days", "disbursement_acceleration_days", "sales_growth_factor");
        (await decimals.ReadJsonAsync()).AssertErrors("sales_growth_factor");
        (await negative.ReadJsonAsync()).AssertErrors("sales_growth_factor");
        (await nulls.ReadJsonAsync()).AssertErrors("collection_delay_days");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
    }

    [Fact]
    public async Task RecurringItems_AreCreated_ListedByNextDate_Deleted_AndRefuseInvalidForms()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrRecurring");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var rent = await CreateItemAsync(client, "Rent", "outflow", 1200m, Today.AddDays(10), "monthly");
        var licence = await CreateItemAsync(client, "Licence", "inflow", 90.5m, Today.AddDays(2), "yearly");
        using var list = await client.GetAtAsync(Recurring);
        using var values = await client.GetAtAsync(Recurring + "?grid_values=direction");
        using var deleted = await client.DeleteAtAsync($"{Recurring}/{rent}");
        using var deletedAgain = await client.DeleteAtAsync($"{Recurring}/{rent}");
        using var after = await client.GetAtAsync(Recurring);

        using var empty = await client.PostAsJsonAsync(Recurring, new { });
        using var invalid = await client.PostAsJsonAsync(Recurring, Item("X", "sideways", 0m, "EU", "daily", Today, Today.AddDays(-1), category: new string('c', 51)));
        using var longName = await client.PostAsJsonAsync(Recurring, Item(new string('n', 151), "inflow", 1m, "EUR", "weekly", Today, null));
        using var cents = await client.PostAsJsonAsync(Recurring, Item("X", "inflow", 1.005m, "EUR", "weekly", Today, null));
        using var numbers = await client.PostAsJsonAsync(Recurring, Item("X", "inflow", 1m, "E1R", "weekly", Today, null));
        using var wrongType = await client.PostAsJsonAsync(Recurring, new { name = 5, direction = true, amount = "x", currency = 1, frequency = 2, next_date = "soon", end_date = "later", category = 4 });

        var first = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal([licence, rent], [.. first.Select(i => i.Id())]);
        Assert.Equal(("Licence", "other", "inflow", 90.5m, "EUR", "yearly", true), (first[0].GetProperty("name").GetString(), first[0].GetProperty("category").GetString(), first[0].GetProperty("direction").GetString(), first[0].GetProperty("amount").AsDecimal(), first[0].GetProperty("currency").GetString(), first[0].GetProperty("frequency").GetString(), first[0].GetProperty("is_active").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, first[0].GetProperty("end_date").ValueKind);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal("treasury_recurring_item_not_found", (await deletedAgain.ReadJsonAsync()).RuleCode());
        Assert.Equal([licence], [.. (await after.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(i => i.Id())]);
        (await empty.ReadJsonAsync()).AssertErrors("name", "direction", "amount", "currency", "frequency", "next_date");
        (await invalid.ReadJsonAsync()).AssertErrors("direction", "amount", "currency", "frequency", "end_date", "category");
        (await longName.ReadJsonAsync()).AssertErrors("name");
        (await cents.ReadJsonAsync()).AssertErrors("amount");
        (await numbers.ReadJsonAsync()).AssertErrors("currency");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
    }

    [Fact]
    public async Task Forecast_ProjectsTheCashAndTheOpenInvoicesDayByDay_AndAppliesTheScenarios()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrForecast");
        var customer = await factory.AddContactAsync(world.Tenant, "Forecast Customer");
        var cashAccount = await factory.AddLedgerAccountAsync(world.Tenant, "1301", "asset");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await SeedMoneyAsync(client, cashAccount);
        await SeedReceivablesAsync(world.Tenant, customer, "FC");
        await SeedPayablesAsync(world.Tenant, world.Supplier, "FC");
        _ = await CreateItemAsync(client, "Rent", "outflow", 100m, Today.AddDays(5), "monthly");
        using var foreign = await client.PostAsJsonAsync(Recurring, Item("Dollar rent", "outflow", 999m, "USD", "weekly", Today.AddDays(5), null));
        Assert.Equal(HttpStatusCode.Created, foreign.StatusCode);
        using var stress = await client.PostAsJsonAsync(Scenarios, new { code = "STRESS", name = "Stress", collection_delay_days = 10, disbursement_acceleration_days = 5, sales_growth_factor = 2m });
        Assert.Equal(HttpStatusCode.Created, stress.StatusCode);

        using var baseline = await client.GetAtAsync(Forecast);
        using var scenarios = await client.GetAtAsync(Forecast + "?scenarios[]=STRESS&scenarios[]=MISSING&scenarios=STRESS&horizon_days=90&currency=eur&minimum_balance=1300");
        using var short90 = await client.GetAtAsync(Forecast + "?horizon_days=12");
        using var swiss = await client.GetAtAsync(Forecast + "?currency=chf&minimum_balance=-5.5");
        var plain = (await baseline.ReadJsonAsync()).GetProperty("data");
        var compared = (await scenarios.ReadJsonAsync()).GetProperty("data");
        var near = (await short90.ReadJsonAsync()).GetProperty("data");
        var francs = (await swiss.ReadJsonAsync()).GetProperty("data");
        var main = plain.GetProperty("scenarios")[0];
        var rentDates = new List<DateOnly> { Today.AddDays(5) };
        rentDates.Add(rentDates[^1].AddMonths(1));
        rentDates.Add(rentDates[^1].AddMonths(1));
        rentDates.RemoveAll(d => d > Today.AddDays(90));

        Assert.Equal((Today.Day(), Today.AddDays(90).Day(), "EUR", 1200m), (plain.GetProperty("as_of").GetString(), plain.GetProperty("until").GetString(), plain.GetProperty("currency").GetString(), plain.GetProperty("opening_cash").AsDecimal()));
        Assert.Equal(JsonValueKind.Null, plain.GetProperty("minimum_balance").ValueKind);
        Assert.Equal(("BASELINE", "Baseline", 1050m, 244m + (100m * rentDates.Count), 1200m + 1050m - 244m - (100m * rentDates.Count)), (main.GetProperty("scenario").GetString(), main.GetProperty("name").GetString(), main.GetProperty("total_inflows").AsDecimal(), main.GetProperty("total_outflows").AsDecimal(), main.GetProperty("closing_balance").AsDecimal()));
        Assert.Equal((0, 0, 1m), (main.GetProperty("assumptions").GetProperty("collection_delay_days").GetInt32(), main.GetProperty("assumptions").GetProperty("disbursement_acceleration_days").GetInt32(), main.GetProperty("assumptions").GetProperty("sales_growth_factor").AsDecimal()));
        Assert.Equal((Today.Day(), 1200m), (main.GetProperty("lowest_balance").GetProperty("date").GetString(), main.GetProperty("lowest_balance").GetProperty("balance").AsDecimal()));
        Assert.Equal(JsonValueKind.Null, main.GetProperty("first_day_below_minimum").ValueKind);
        var net = main.GetProperty("net_by_source");
        Assert.Equal((1050m, -244m, -100m * rentDates.Count), (net.GetProperty("receivable").AsDecimal(), net.GetProperty("payable").AsDecimal(), net.GetProperty("recurring").AsDecimal()));
        var days = main.GetProperty("days").EnumerateArray().Select(d => d.GetProperty("date").GetString()!).ToList();
        Assert.Equal(days.Order(StringComparer.Ordinal), days);
        Assert.Equal(Today.Day(), days[0]);
        var first = main.GetProperty("days")[0];
        Assert.Equal((300m, 122m, 1200m + 300m - 122m), (first.GetProperty("inflows").AsDecimal(), first.GetProperty("outflows").AsDecimal(), first.GetProperty("balance").AsDecimal()));

        var projections = compared.GetProperty("scenarios").EnumerateArray().ToList();
        Assert.Equal(["STRESS", "MISSING"], [.. projections.Select(p => p.GetProperty("scenario").GetString()!)]);
        Assert.Equal(1300m, compared.GetProperty("minimum_balance").AsDecimal());
        var stressed = projections[0];
        Assert.Equal((2100m, 244m + (100m * rentDates.Count)), (stressed.GetProperty("total_inflows").AsDecimal(), stressed.GetProperty("total_outflows").AsDecimal()));
        Assert.Equal((10, 5, 2m), (stressed.GetProperty("assumptions").GetProperty("collection_delay_days").GetInt32(), stressed.GetProperty("assumptions").GetProperty("disbursement_acceleration_days").GetInt32(), stressed.GetProperty("assumptions").GetProperty("sales_growth_factor").AsDecimal()));
        Assert.Equal(Today.Day(), stressed.GetProperty("first_day_below_minimum").GetString());
        Assert.Equal(("Baseline", 1050m), (projections[1].GetProperty("name").GetString(), projections[1].GetProperty("total_inflows").AsDecimal()));

        Assert.Equal(Today.AddDays(12).Day(), near.GetProperty("until").GetString());
        Assert.Equal((800m, 222m), (near.GetProperty("scenarios")[0].GetProperty("total_inflows").AsDecimal(), near.GetProperty("scenarios")[0].GetProperty("total_outflows").AsDecimal()));
        Assert.Equal((0m, -5.5m, 0), (francs.GetProperty("opening_cash").AsDecimal(), francs.GetProperty("minimum_balance").AsDecimal(), francs.GetProperty("scenarios")[0].GetProperty("days").GetArrayLength()));
    }

    [Fact]
    public async Task Forecast_RefusesInvalidParameters_AndIsGuardedByTheModule()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrForecastBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);
        var many = string.Join('&', Enumerable.Range(0, 6).Select(i => "scenarios[]=S" + i.ToString(CultureInfo.InvariantCulture)));

        using var zero = await client.GetAtAsync(Forecast + "?horizon_days=0");
        using var big = await client.GetAtAsync(Forecast + "?horizon_days=731");
        using var text = await client.GetAtAsync(Forecast + "?horizon_days=abc");
        using var tooMany = await client.GetAtAsync(Forecast + "?" + many);
        using var longCode = await client.GetAtAsync(Forecast + "?scenarios[]=" + new string('S', 51));
        using var currency = await client.GetAtAsync(Forecast + "?currency=EURO");
        using var letters = await client.GetAtAsync(Forecast + "?currency=E1R");
        using var minimum = await client.GetAtAsync(Forecast + "?minimum_balance=1.234");
        using var minimumText = await client.GetAtAsync(Forecast + "?minimum_balance=lots");
        using var deniedForecast = await denied.GetAtAsync(Forecast);
        using var deniedScenarios = await denied.GetAtAsync(Scenarios);
        using var deniedStore = await denied.PostAsJsonAsync(Recurring, Item("X", "inflow", 1m, "EUR", "weekly", Today, null));

        (await zero.ReadJsonAsync()).AssertErrors("horizon_days");
        (await big.ReadJsonAsync()).AssertErrors("horizon_days");
        (await text.ReadJsonAsync()).AssertErrors("horizon_days");
        (await tooMany.ReadJsonAsync()).AssertErrors("scenarios");
        (await longCode.ReadJsonAsync()).AssertErrors("scenarios.0");
        (await currency.ReadJsonAsync()).AssertErrors("currency");
        (await letters.ReadJsonAsync()).AssertErrors("currency");
        (await minimum.ReadJsonAsync()).AssertErrors("minimum_balance");
        (await minimumText.ReadJsonAsync()).AssertErrors("minimum_balance");
        Assert.Equal([HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden], [deniedForecast.StatusCode, deniedScenarios.StatusCode, deniedStore.StatusCode]);
    }

    [Fact]
    public async Task Kpis_ComputeDsoDpoAndLiquidity_FromTheInvoicesAndTheCash()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrKpis");
        var customer = await factory.AddContactAsync(world.Tenant, "Kpi Customer");
        var cashAccount = await factory.AddLedgerAccountAsync(world.Tenant, "1302", "asset");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await SeedMoneyAsync(client, cashAccount);
        await SeedReceivablesAsync(world.Tenant, customer, "KP");
        await SeedPayablesAsync(world.Tenant, world.Supplier, "KP");
        var old = Today.AddDays(-400);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "KP-OLD", old, old.AddDays(30), 9999m, paid: 9999m);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "KP-USD", Today.AddDays(-30), Today.AddDays(10), 777m, currency: "USD");

        using var normal = await client.GetAtAsync(Kpis);
        using var dated = await client.GetAtAsync($"{Kpis}?as_of_date={Today.AddDays(-20).Day()}&period_days=10&currency=eur");
        using var dollars = await client.GetAtAsync(Kpis + "?currency=usd");
        var data = (await normal.ReadJsonAsync()).GetProperty("data");
        var past = (await dated.ReadJsonAsync()).GetProperty("data");
        var usd = (await dollars.ReadJsonAsync()).GetProperty("data");

        Assert.Equal((Today.Day(), Today.AddDays(-364).Day(), 365, "EUR"), (data.GetProperty("as_of").GetString(), data.GetProperty("period_from").GetString(), data.GetProperty("period_days").GetInt32(), data.GetProperty("currency").GetString()));
        Assert.Equal((1850m, 122m, 1650m, 300m, 244m, 122m, 1200m, 2606m), (data.GetProperty("sales").AsDecimal(), data.GetProperty("purchases").AsDecimal(), data.GetProperty("open_receivables").AsDecimal(), data.GetProperty("overdue_receivables").AsDecimal(), data.GetProperty("open_payables").AsDecimal(), data.GetProperty("overdue_payables").AsDecimal(), data.GetProperty("cash").AsDecimal(), data.GetProperty("net_liquidity").AsDecimal()));
        Assert.Equal((11.680m, 325.5m, 730m, -404.5m, false), (data.GetProperty("quick_ratio").AsDecimal(), data.GetProperty("dso_days").AsDecimal(), data.GetProperty("dpo_days").AsDecimal(), data.GetProperty("cash_conversion_cycle_days").AsDecimal(), data.GetProperty("includes_inventory").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("dio_days").ValueKind);
        Assert.Equal((Today.AddDays(-20).Day(), Today.AddDays(-29).Day(), 10, 0m), (past.GetProperty("as_of").GetString(), past.GetProperty("period_from").GetString(), past.GetProperty("period_days").GetInt32(), past.GetProperty("sales").AsDecimal()));
        Assert.Equal(JsonValueKind.Null, past.GetProperty("dso_days").ValueKind);
        Assert.Equal(JsonValueKind.Null, past.GetProperty("cash_conversion_cycle_days").ValueKind);
        Assert.Equal((777m, 777m, 0m), (usd.GetProperty("sales").AsDecimal(), usd.GetProperty("open_receivables").AsDecimal(), usd.GetProperty("cash").AsDecimal()));
        Assert.Equal(JsonValueKind.Null, usd.GetProperty("quick_ratio").ValueKind);
    }

    [Fact]
    public async Task Kpis_RefuseInvalidParameters_AndAreGuardedByTheModule()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrKpisBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);

        using var date = await client.GetAtAsync(Kpis + "?as_of_date=12/12/2026");
        using var short6 = await client.GetAtAsync(Kpis + "?period_days=6");
        using var long731 = await client.GetAtAsync(Kpis + "?period_days=731");
        using var text = await client.GetAtAsync(Kpis + "?period_days=many");
        using var currency = await client.GetAtAsync(Kpis + "?currency=EURO");
        using var empty = await client.GetAtAsync(Kpis);
        using var deniedKpis = await denied.GetAtAsync(Kpis);

        (await date.ReadJsonAsync()).AssertErrors("as_of_date");
        (await short6.ReadJsonAsync()).AssertErrors("period_days");
        (await long731.ReadJsonAsync()).AssertErrors("period_days");
        (await text.ReadJsonAsync()).AssertErrors("period_days");
        (await currency.ReadJsonAsync()).AssertErrors("currency");
        var data = (await empty.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((0m, 0m, 0m, JsonValueKind.Null), (data.GetProperty("sales").AsDecimal(), data.GetProperty("open_payables").AsDecimal(), data.GetProperty("net_liquidity").AsDecimal(), data.GetProperty("quick_ratio").ValueKind));
        Assert.Equal(HttpStatusCode.Forbidden, deniedKpis.StatusCode);
    }

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The fields of the recurring item form.")]
    private static Dictionary<string, object?> Item(string name, string direction, decimal amount, string currency, string frequency, DateOnly next, DateOnly? end, string? category = null)
    {
        var item = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["name"] = name,
            ["direction"] = direction,
            ["amount"] = amount,
            ["currency"] = currency,
            ["frequency"] = frequency,
            ["next_date"] = next.Day(),
            ["end_date"] = end?.Day(),
        };
        if (category is not null)
        {
            // A category is optional, yet one that is sent must be a text
            item["category"] = category;
        }

        return item;
    }

    private static async Task<string> CreateItemAsync(HttpClient client, string name, string direction, decimal amount, DateOnly next, string frequency, DateOnly? end = null)
    {
        using var response = await client.PostAsJsonAsync(Recurring, Item(name, direction, amount, "EUR", frequency, next, end));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task SeedMoneyAsync(HttpClient client, Guid cashLedger)
    {
        using var account = await client.PostAsJsonAsync(Root + "/bank-accounts", new { bank_name = "Forecast Bank", iban = "CH9300762011623852957", currency = "EUR", opening_balance = 1000m });
        using var register = await client.PostAsJsonAsync(Root + "/cash-registers", new { code = "FC-CASH", name = "Till", currency = "EUR", gl_account_id = cashLedger, opening_balance = 200m });
        using var inactive = await client.PostAsJsonAsync(Root + "/bank-accounts", new { bank_name = "Old Bank", iban = "DE89370400440532013000", currency = "EUR", opening_balance = 5000m });
        var id = (await inactive.ReadJsonAsync()).GetProperty("data").Id();
        using var closed = await client.PutAsJsonAsync($"{Root}/bank-accounts/{id}", new { is_active = false });
        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created, HttpStatusCode.OK), (account.StatusCode, register.StatusCode, closed.StatusCode));
    }

    private async Task SeedReceivablesAsync(Guid tenant, Guid customer, string prefix)
    {
        var date = Today.AddDays(-30);
        _ = await factory.AddCustomerInvoiceAsync(tenant, customer, prefix + "-A", date, Today.AddDays(10), 500m);
        _ = await factory.AddCustomerInvoiceAsync(tenant, customer, prefix + "-B", date, Today.AddDays(-5), 300m);
        _ = await factory.AddCustomerInvoiceAsync(tenant, customer, prefix + "-C", date, Today.AddDays(20), 400m, paid: 150m);
        _ = await factory.AddCustomerInvoiceAsync(tenant, customer, prefix + "-FAR", date, Today.AddDays(200), 600m);
        _ = await factory.AddCustomerInvoiceAsync(tenant, customer, prefix + "-PAID", date, Today.AddDays(3), 100m, paid: 100m);
        _ = await factory.AddCustomerInvoiceAsync(tenant, customer, prefix + "-DRAFT", date, Today.AddDays(4), 800m, issue: false);
        _ = await factory.AddCustomerInvoiceAsync(tenant, customer, prefix + "-PF", date, Today.AddDays(4), 900m, type: InvoiceTypes.Proforma, issue: false);
        _ = await factory.AddCustomerInvoiceAsync(tenant, customer, prefix + "-CN", date, Today.AddDays(4), 50m, type: InvoiceTypes.CreditNote);
    }

    private async Task SeedPayablesAsync(Guid tenant, Guid supplier, string prefix)
    {
        var date = Today.AddDays(-30);
        _ = await factory.AddOpenInvoiceAsync(tenant, supplier, prefix + "-P1", date, Today.AddDays(15));
        _ = await factory.AddOpenInvoiceAsync(tenant, supplier, prefix + "-P2", date, Today.AddDays(-3));
        _ = await factory.AddOpenInvoiceAsync(tenant, supplier, prefix + "-PCN", date, Today.AddDays(2), documentType: "TD04");
    }
}
