// <copyright file="ForecastingDemandTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Forecasting;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.ForecastingTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The SKU demand forecasts, their accuracy and the reorder rules.</summary>
/// <param name="factory">The API host.</param>
public sealed class ForecastingDemandTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task GenerateListAndApply_WriteTheReorderRule()
    {
        var world = await factory.SeedPurchasesWorldAsync("FcDemandFlow");
        var seed = await factory.SeedForecastingDemandAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var generate = await client.PostJsonAsync($"{Root}/demand/generate", new { periods_ahead = 1 });
        Assert.Equal(HttpStatusCode.Created, generate.StatusCode);
        var forecast = Assert.Single((await generate.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(seed.Warehouse, forecast.GetProperty("warehouse_id").GetGuid());
        Assert.Equal(10m, forecast.GetProperty("predicted_demand_qty").AsDecimal());
        Assert.Equal("mean", forecast.GetProperty("model").GetString());
        Assert.Equal(2.3333m, forecast.GetProperty("recommended_reorder_point").AsDecimal());

        using var again = await client.PostJsonAsync($"{Root}/demand/generate", new { product_id = seed.Product, warehouse_id = seed.Warehouse, service_level = 0.99 });
        Assert.Equal(forecast.Id(), Assert.Single((await again.ReadJsonAsync()).GetProperty("data").EnumerateArray()).Id());

        using var apply = await client.PostJsonAsync($"{Root}/demand/apply-reorder-rules", new { forecast_ids = new[] { forecast.Id() }, product_ids = new[] { seed.Product } });
        Assert.Equal(HttpStatusCode.OK, apply.StatusCode);
        var applied = Assert.Single((await apply.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(2.3333m, applied.GetProperty("reorder_point").AsDecimal());
        var rule = await factory.InGlobalScopeAsync(ctx => ctx.Set<StockReorderRule>().IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == applied.GetProperty("reorder_rule_id").GetGuid()));
        Assert.Equal((10m, 12.3333m, 7), (rule!.EconomicOrderQuantity, rule.MaxStockLevel, rule.LeadTimeDays));
        using var reapply = await client.PostJsonAsync($"{Root}/demand/apply-reorder-rules", new { product_ids = new[] { seed.Product } });
        Assert.Equal(HttpStatusCode.OK, reapply.StatusCode);

        using var list = await client.GetAtAsync($"{Root}/demand/forecasts?warehouse_id={seed.Warehouse}&search=widget");
        var row = Assert.Single((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(12, row.GetProperty("history").GetArrayLength());
        Assert.Equal(10m, row.GetProperty("history")[11].GetProperty("quantity").AsDecimal());
        Assert.Equal(2.3333m, row.GetProperty("current_reorder_point").AsDecimal());
        using var none = await client.GetAtAsync($"{Root}/demand/forecasts?search=nothing");
        Assert.Empty((await none.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Accuracy_ComparesTheClosedForecastsWithTheSales()
    {
        var world = await factory.SeedPurchasesWorldAsync("FcDemandAccuracy");
        var seed = await factory.SeedForecastingDemandAsync(world.Tenant);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var start = new DateOnly(today.Year, today.Month, 1).AddMonths(-1);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var forecast = new SkuDemandForecast
            {
                ProductId = seed.Product,
                WarehouseId = seed.Warehouse,
                ForecastPeriodStart = start,
                ForecastPeriodEnd = start.AddMonths(1).AddDays(-1),
                PredictedDemandQty = 8m,
                Model = "mean",
            };
            forecast.AssignTenant(world.Tenant);
            _ = ctx.Add(forecast);
            return await ctx.SaveChangesAsync();
        });
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var response = await client.GetAtAsync($"{Root}/demand/accuracy?product_id={seed.Product}&search=widget");

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((20m, 20m), (data.GetProperty("global").GetProperty("mape").AsDecimal(), data.GetProperty("global").GetProperty("wape").AsDecimal()));
        Assert.Single(data.GetProperty("by_warehouse").EnumerateArray());
        Assert.Single(data.GetProperty("by_sku").EnumerateArray());
        Assert.Equal(10m, Assert.Single(data.GetProperty("periods").EnumerateArray()).GetProperty("actual_qty").AsDecimal());
        using var none = await client.GetAtAsync($"{Root}/demand/accuracy?search=nothing");
        Assert.Equal(0, (await none.ReadJsonAsync()).GetProperty("data").GetProperty("global").GetProperty("sample_size").GetInt32());
    }

    [Fact]
    public async Task Apply_RefusesUnknownForecastsAndProductsWithoutStockItem()
    {
        var world = await factory.SeedPurchasesWorldAsync("FcDemandRefusals");
        var seed = await factory.SeedForecastingDemandAsync(world.Tenant, withStockItem: false);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var generate = await client.PostAtAsync($"{Root}/demand/generate");

        using var unknown = await client.PostJsonAsync($"{Root}/demand/apply-reorder-rules", new { forecast_ids = new[] { Guid.NewGuid() } });
        using var nothing = await client.PostJsonAsync($"{Root}/demand/apply-reorder-rules", new { product_ids = new[] { Guid.NewGuid() } });
        using var noItem = await client.PostJsonAsync($"{Root}/demand/apply-reorder-rules", new { product_ids = new[] { seed.Product } });
        using var empty = await client.PostAtAsync($"{Root}/demand/apply-reorder-rules");

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("forecast_nothing_to_apply", (await nothing.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("forecast_no_stock_item", (await noItem.ReadJsonAsync()).GetProperty("code").GetString());
        var errors = await empty.ReadJsonAsync();
        Assert.True(errors.HasError("forecast_ids") && errors.HasError("product_ids"));
    }

    [Fact]
    public async Task InvalidRequestsAndReadOnlyWrites_AreRefused()
    {
        var world = await factory.SeedPurchasesWorldAsync("FcDemandInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var periods = await owner.PostJsonAsync($"{Root}/demand/generate", new { periods_ahead = 13 });
        using var query = await owner.GetAtAsync($"{Root}/demand/forecasts?warehouse_id=x");
        using var search = await owner.GetAtAsync($"{Root}/demand/accuracy?search={new string('a', 101)}");
        using var forbidden = await reader.PostAtAsync($"{Root}/demand/generate");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, periods.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, query.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, search.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }
}
