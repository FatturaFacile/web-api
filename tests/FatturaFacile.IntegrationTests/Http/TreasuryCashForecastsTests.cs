// <copyright file="TreasuryCashForecastsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The stored cash forecasts: the generation from the cash and the open invoices due in the horizon, the scenario created on demand, the
/// deficit against the minimum liquidity, the evaluation, and the refusals.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class TreasuryCashForecastsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Forecasts = "/api/v1/treasury/cash-forecasts";
    private const string Accounts = "/api/v1/treasury/bank-accounts";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Generate_StoresTheLinesOfTheInvoicesDueInTheHorizon_AndDetectsTheDeficit()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrCashFc");
        var customer = await factory.AddContactAsync(world.Tenant, "Cash Forecast Customer");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await OpenAccountAsync(client, "CH9300762011623852957", 1000m, active: true);
        await OpenAccountAsync(client, "DE89370400440532013000", 5000m, active: false);
        await SeedInvoicesAsync(world.Tenant, customer, world.Supplier);

        using var generated = await client.PostAsJsonAsync(Forecasts + "/generate", new { });
        var data = (await generated.ReadJsonAsync()).GetProperty("data");
        using var shown = await client.GetAtAsync($"{Forecasts}/{data.Id()}");
        using var list = await client.GetAtAsync(Forecasts);
        using var values = await client.GetAtAsync(Forecasts + "?grid_values=risk_state");
        using var evaluated = await client.GetAtAsync($"{Forecasts}/{data.Id()}/evaluate-deficits");
        using var evaluatedAgain = await client.GetAtAsync($"{Forecasts}/{data.Id()}/evaluate-deficits");
        var detail = (await shown.ReadJsonAsync()).GetProperty("data");
        var evaluation = (await evaluated.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, generated.StatusCode);
        Assert.StartsWith("FCST-" + Today.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "-", data.GetProperty("forecast_number").GetString(), StringComparison.Ordinal);
        Assert.Equal((Today.Day(), 90, 1000m, 750m, 122m, 1628m, 50_000m), (data.GetProperty("calculation_date").GetString(), data.GetProperty("horizon_days").GetInt32(), data.GetProperty("opening_cash_balance").AsDecimal(), data.GetProperty("projected_inflows").AsDecimal(), data.GetProperty("projected_outflows").AsDecimal(), data.GetProperty("closing_cash_balance").AsDecimal(), data.GetProperty("min_liquidity_threshold").AsDecimal()));
        Assert.Equal((true, Today.AddDays(10).Day()), (data.GetProperty("deficit_detected").GetBoolean(), data.GetProperty("deficit_date").GetString()));
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("created_at").ValueKind);

        var lines = detail.GetProperty("lines").EnumerateArray().ToList();
        Assert.Equal([("ar_invoices", "inflow", 500m, "AR-GEN-A"), ("ap_procurement", "outflow", 122m, "AP-GEN-P1"), ("ar_invoices", "inflow", 250m, "AR-GEN-C")], [.. lines.Select(l => (l.GetProperty("source_category").GetString()!, l.GetProperty("flow_type").GetString()!, l.GetProperty("weighted_amount").AsDecimal(), l.GetProperty("source_reference").GetString()!))]);
        Assert.Equal((1m, 500m, "EUR"), (lines[0].GetProperty("confidence_weight").AsDecimal(), lines[0].GetProperty("expected_amount").AsDecimal(), lines[0].GetProperty("currency").GetString()));
        Assert.NotEqual(JsonValueKind.Null, lines[0].GetProperty("source_entity_id").ValueKind);
        Assert.Equal([data.Id()], (await list.ReadJsonAsync()).Strings("id"));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal((data.Id(), 1000m, 750m, 122m, 1628m, true, Today.AddDays(10).Day()), (evaluation.GetProperty("forecast_id").GetString(), evaluation.GetProperty("opening_balance").AsDecimal(), evaluation.GetProperty("inflows").AsDecimal(), evaluation.GetProperty("outflows").AsDecimal(), evaluation.GetProperty("closing_balance").AsDecimal(), evaluation.GetProperty("deficit_detected").GetBoolean(), evaluation.GetProperty("deficit_date").GetString()));
        Assert.Equal(evaluation.GetRawText(), (await evaluatedAgain.ReadJsonAsync()).GetProperty("data").GetRawText());
    }

    [Fact]
    public async Task Generate_AtADateWithAHorizon_CreatesTheScenarioOnceAndKeepsTheCoveredForecastOutOfDeficit()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrCashFcCovered");
        var customer = await factory.AddContactAsync(world.Tenant, "Covered Customer");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await OpenAccountAsync(client, "CH9300762011623852957", 100_000m, active: true);
        await SeedInvoicesAsync(world.Tenant, customer, world.Supplier);

        using var first = await client.PostAsJsonAsync(Forecasts + "/generate", new { scenario_code = "OPT", horizon_days = 30, calculation_date = Today.AddDays(-5).Day() });
        using var second = await client.PostAsJsonAsync(Forecasts + "/generate", new { scenario_code = "OPT", horizon_days = 30, calculation_date = Today.AddDays(40).Day() });
        using var scenarios = await client.GetAtAsync("/api/v1/treasury/forecast-scenarios");
        using var list = await client.GetAtAsync(Forecasts);
        var one = (await first.ReadJsonAsync()).GetProperty("data");
        var two = (await second.ReadJsonAsync()).GetProperty("data");
        var stored = (await scenarios.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single();

        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created), (first.StatusCode, second.StatusCode));
        Assert.Equal((Today.AddDays(-5).Day(), 30, 1050m, 244m, 100_806m, false), (one.GetProperty("calculation_date").GetString(), one.GetProperty("horizon_days").GetInt32(), one.GetProperty("projected_inflows").AsDecimal(), one.GetProperty("projected_outflows").AsDecimal(), one.GetProperty("closing_cash_balance").AsDecimal(), one.GetProperty("deficit_detected").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, one.GetProperty("deficit_date").ValueKind);
        Assert.Equal((0m, 0m, 100_000m), (two.GetProperty("projected_inflows").AsDecimal(), two.GetProperty("projected_outflows").AsDecimal(), two.GetProperty("closing_cash_balance").AsDecimal()));
        Assert.Equal(("OPT", "Standard Baseline Liquidity Scenario", true), (stored.GetProperty("code").GetString(), stored.GetProperty("name").GetString(), stored.GetProperty("is_active").GetBoolean()));
        Assert.Equal([two.Id(), one.Id()], (await list.ReadJsonAsync()).Strings("id"));
    }

    [Fact]
    public async Task Generate_RefusesInvalidForms_AndTheForecastsAreTenantScopedAndGuarded()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrCashFcBad");
        var other = await factory.SeedItalianPurchasesWorldAsync("TrCashFcOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var made = await client.PostAsJsonAsync(Forecasts + "/generate", new { });
        var mine = (await made.ReadJsonAsync()).GetProperty("data").Id();
        var unknown = Guid.NewGuid();

        using var horizon = await client.PostAsJsonAsync(Forecasts + "/generate", new { horizon_days = 45 });
        using var longCode = await client.PostAsJsonAsync(Forecasts + "/generate", new { scenario_code = new string('S', 51) });
        using var badDate = await client.PostAsJsonAsync(Forecasts + "/generate", new { calculation_date = "yesterday" });
        using var wrongType = await client.PostAsJsonAsync(Forecasts + "/generate", new { scenario_code = 5, horizon_days = "far", calculation_date = true });
        using var nulls = await client.PostAsJsonAsync(Forecasts + "/generate", new { scenario_code = (string?)null, horizon_days = (int?)null, calculation_date = (string?)null });
        using var show = await client.GetAtAsync($"{Forecasts}/{unknown}");
        using var evaluate = await client.GetAtAsync($"{Forecasts}/{unknown}/evaluate-deficits");
        using var crossShow = await foreign.GetAtAsync($"{Forecasts}/{mine}");
        using var crossEvaluate = await foreign.GetAtAsync($"{Forecasts}/{mine}/evaluate-deficits");
        using var crossList = await foreign.GetAtAsync(Forecasts);
        using var deniedList = await denied.GetAtAsync(Forecasts);
        using var deniedGenerate = await denied.PostAsJsonAsync(Forecasts + "/generate", new { });
        using var readerGenerate = await reader.PostAsJsonAsync(Forecasts + "/generate", new { });
        using var readerShow = await reader.GetAtAsync($"{Forecasts}/{mine}");

        Assert.Equal(HttpStatusCode.Created, made.StatusCode);
        (await horizon.ReadJsonAsync()).AssertErrors("horizon_days");
        (await longCode.ReadJsonAsync()).AssertErrors("scenario_code");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.Created, nulls.StatusCode);
        Assert.Equal([HttpStatusCode.NotFound, HttpStatusCode.NotFound, HttpStatusCode.NotFound, HttpStatusCode.NotFound], [show.StatusCode, evaluate.StatusCode, crossShow.StatusCode, crossEvaluate.StatusCode]);
        Assert.Equal("treasury_cash_forecast_not_found", (await show.ReadJsonAsync()).RuleCode());
        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal([HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden], [deniedList.StatusCode, deniedGenerate.StatusCode, readerGenerate.StatusCode]);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
    }

    private static async Task OpenAccountAsync(HttpClient client, string iban, decimal opening, bool active)
    {
        using var created = await client.PostAsJsonAsync(Accounts, new { bank_name = "Bank " + iban[..4], iban, currency = "EUR", opening_balance = opening });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        if (!active)
        {
            var id = (await created.ReadJsonAsync()).GetProperty("data").Id();
            using var closed = await client.PutAsJsonAsync($"{Accounts}/{id}", new { is_active = false });
            Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        }
    }

    private async Task SeedInvoicesAsync(Guid tenant, Guid customer, Guid supplier)
    {
        var date = Today.AddDays(-30);
        _ = await factory.AddCustomerInvoiceAsync(tenant, customer, "GEN-A", date, Today.AddDays(10), 500m);
        _ = await factory.AddCustomerInvoiceAsync(tenant, customer, "GEN-B", date, Today.AddDays(-5), 300m);
        _ = await factory.AddCustomerInvoiceAsync(tenant, customer, "GEN-C", date, Today.AddDays(20), 400m, paid: 150m);
        _ = await factory.AddCustomerInvoiceAsync(tenant, customer, "GEN-FAR", date, Today.AddDays(200), 600m);
        _ = await factory.AddCustomerInvoiceAsync(tenant, customer, "GEN-DRAFT", date, Today.AddDays(4), 800m, issue: false);
        _ = await factory.AddCustomerInvoiceAsync(tenant, customer, "GEN-USD", date, Today.AddDays(4), 700m, currency: "USD");
        _ = await factory.AddOpenInvoiceAsync(tenant, supplier, "GEN-P1", date, Today.AddDays(15));
        _ = await factory.AddOpenInvoiceAsync(tenant, supplier, "GEN-P2", date, Today.AddDays(-3));
        _ = await factory.AddOpenInvoiceAsync(tenant, supplier, "GEN-PCN", date, Today.AddDays(2), documentType: "TD04");
    }
}
