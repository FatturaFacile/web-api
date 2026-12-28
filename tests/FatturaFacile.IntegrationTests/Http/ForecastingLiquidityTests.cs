// <copyright file="ForecastingLiquidityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ForecastingTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The payment models and the liquidity projections.</summary>
/// <param name="factory">The API host.</param>
public sealed class ForecastingLiquidityTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task ACompanyWithoutRecords_HasNoModelsAndNoRun()
    {
        var world = await factory.SeedPurchasesWorldAsync("FcLiquidityEmpty");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var models = await client.GetAtAsync($"{Root}/payment-models");
        Assert.Empty((await models.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        using var bands = await client.GetAtAsync($"{Root}/liquidity/confidence-bands");
        Assert.Equal(HttpStatusCode.NotFound, bands.StatusCode);
        Assert.Equal("forecast_run_not_found", (await bands.ReadJsonAsync()).GetProperty("code").GetString());
        using var train = await client.PostAtAsync($"{Root}/payment-models/train");
        Assert.Equal(HttpStatusCode.OK, train.StatusCode);
        var trained = (await train.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((0, 0), (trained.GetProperty("models_trained").GetInt32(), trained.GetProperty("invoices_updated").GetInt32()));
    }

    [Fact]
    public async Task TrainSimulateAndRead_FollowTheBehaviourOfTheCustomer()
    {
        var world = await factory.SeedPurchasesWorldAsync("FcLiquidityFlow");
        var customer = await factory.SeedForecastingLedgerAsync(world.Tenant);
        _ = await factory.AddBankBalanceAsync(world.Tenant, 50000m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var trained = await (await client.PostJsonAsync($"{Root}/payment-models/train", new { half_life_days = 90, lookback_months = 24 })).ReadJsonAsync();
        Assert.Equal((1, 2), (trained.GetProperty("data").GetProperty("models_trained").GetInt32(), trained.GetProperty("data").GetProperty("invoices_updated").GetInt32()));
        _ = await client.PostAtAsync($"{Root}/payment-models/train");

        using var models = await client.GetAtAsync($"{Root}/payment-models");
        var model = Assert.Single((await models.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(customer, model.GetProperty("customer_id").GetGuid());
        Assert.Equal("Slow Payer SA", model.GetProperty("customer_name").GetString());
        Assert.Equal((2, 10, "moderate"), (model.GetProperty("sample_size").GetInt32(), model.GetProperty("predicted_collection_date_offset_days").GetInt32(), model.GetProperty("payment_risk_tier").GetString()));
        Assert.Equal(["F-3", "F-4"], model.GetProperty("open_invoices").EnumerateArray().Select(i => i.GetProperty("invoice_number").GetString()));

        using var simulate = await client.PostJsonAsync($"{Root}/liquidity/simulate", new { horizon_days = 91 });
        Assert.Equal(HttpStatusCode.Created, simulate.StatusCode);
        var run = (await simulate.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(91, run.GetProperty("daily_projections").GetArrayLength());
        Assert.Equal(50000m, run.GetProperty("starting_cash_balance").AsDecimal());
        Assert.Equal(52500m, run.GetProperty("daily_projections")[90].GetProperty("balance").GetProperty("p50").AsDecimal());
        Assert.Equal(49500m, run.GetProperty("trough").GetProperty("balance").AsDecimal());
        var drivers = run.GetProperty("key_drivers");
        Assert.Equal(5, Assert.Single(drivers.GetProperty("overdue_invoices").EnumerateArray()).GetProperty("days_overdue").GetInt32());
        Assert.Equal(30000m, Assert.Single(drivers.GetProperty("customer_delays").EnumerateArray()).GetProperty("impact").AsDecimal());
        Assert.Equal(JsonValueKind.Null, run.GetProperty("what_if_parameters").ValueKind);

        using var bands = await client.GetAtAsync($"{Root}/liquidity/confidence-bands?horizon_days=91&run_id={run.Id()}");
        var chart = (await bands.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(run.Id(), chart.GetProperty("run_id").GetString());
        Assert.Equal(91, chart.GetProperty("p10").GetArrayLength());
        Assert.Equal(JsonValueKind.Array, chart.GetProperty("statutoryEvents").ValueKind);
        Assert.Equal(JsonValueKind.Object, chart.GetProperty("keyDrivers").ValueKind);
        Assert.Equal(JsonValueKind.Null, chart.GetProperty("whatIf").ValueKind);

        using var other = await factory.CreateBearerClientAsync((await factory.SeedPurchasesWorldAsync("FcLiquidityOther")).OwnerEmail);
        using var hidden = await other.GetAtAsync($"{Root}/liquidity/confidence-bands?run_id={run.Id()}");
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
    }

    [Fact]
    public async Task APreview_IsNotStored()
    {
        var world = await factory.SeedPurchasesWorldAsync("FcLiquidityPreview");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostJsonAsync($"{Root}/liquidity/simulate", new { horizon_days = 365, preview = true, what_if = new { revenue_growth_percentage = 5 } });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var run = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(5m, run.GetProperty("what_if_parameters").GetProperty("revenue_growth_percentage").AsDecimal());
        using var bands = await client.GetAtAsync($"{Root}/liquidity/confidence-bands");
        Assert.Equal(HttpStatusCode.NotFound, bands.StatusCode);
    }

    [Theory]
    [InlineData("liquidity/simulate", "{}", "horizon_days")]
    [InlineData("liquidity/simulate", /*lang=json,strict*/ "{\"horizon_days\":100}", "horizon_days")]
    [InlineData("liquidity/simulate", /*lang=json,strict*/ "{\"horizon_days\":91,\"what_if\":5}", "what_if")]
    [InlineData("liquidity/simulate", /*lang=json,strict*/ "{\"horizon_days\":91,\"what_if\":{\"interest_rate_delta\":30}}", "what_if.interest_rate_delta")]
    [InlineData("payment-models/train", /*lang=json,strict*/ "{\"half_life_days\":1}", "half_life_days")]
    [InlineData("payment-models/train", /*lang=json,strict*/ "{\"lookback_months\":\"x\"}", "lookback_months")]
    public async Task InvalidBodies_AreRefused(string path, string json, string field)
    {
        var world = await factory.SeedPurchasesWorldAsync("FcLiquidityInvalid" + Guid.NewGuid().ToString("N")[..6]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostJsonAsync($"{Root}/{path}", JsonElement.Parse(json));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError(field));
    }

    [Fact]
    public async Task AReadOnlyAccountant_ReadsButDoesNotWrite()
    {
        var world = await factory.SeedPurchasesWorldAsync("FcLiquidityReader");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var read = await client.GetAtAsync($"{Root}/payment-models");
        using var train = await client.PostAtAsync($"{Root}/payment-models/train");
        using var simulate = await client.PostJsonAsync($"{Root}/liquidity/simulate", new { horizon_days = 91 });
        using var bands = await client.GetAtAsync($"{Root}/liquidity/confidence-bands?horizon_days=5");

        Assert.Equal(
            (HttpStatusCode.OK, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.UnprocessableEntity),
            (read.StatusCode, train.StatusCode, simulate.StatusCode, bands.StatusCode));
    }
}
