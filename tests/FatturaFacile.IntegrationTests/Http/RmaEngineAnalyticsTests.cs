// <copyright file="RmaEngineAnalyticsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.RmaEngineSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The return rate analytics of the RMA engine.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class RmaEngineAnalyticsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Rates = EngineRoot + "/analytics/return-rates";

    [Fact]
    public async Task ReturnRates_GroupTheReturnedUnitsByReasonDispositionProductAndCategory()
    {
        var world = await factory.SeedReturnsWorldAsync("EngRates");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Returns", primary: true);
        _ = await factory.AddStockedProductAsync(world, warehouse);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sale = await client.SellAsync(world, 5);
        using var created = await client.PostAsJsonAsync(EngineRmas, new
        {
            customer_id = world.Customer,
            return_channel = "portal",
            source_type = "invoice",
            source_id = sale.Invoice,
            lines = new[]
            {
                new { source_line_id = sale.Item, requested_qty = 1, return_reason_code = "defective" },
                new { source_line_id = sale.Item, requested_qty = 1, return_reason_code = "customer_remorse" },
            },
        });
        var rma = (await created.ReadJsonAsync()).GetProperty("data").Clone();
        var id = rma.Id();
        var lines = rma.EngineLineIds();
        _ = await client.DoEngineAsync(id, "approve", new { warehouse_id = warehouse, generate_label = false });
        _ = await client.DoEngineAsync(id, "receive-inspect", new { lines = new[] { new { line_id = lines[0], disposition = "scrap_write_off" }, new { line_id = lines[1], disposition = "restock_sellable" } } });
        _ = await client.DoEngineAsync(id, "settle", new { resolutions = new[] { new { line_id = lines[0], financial_resolution = "credit_note_refund", restocking_fee_percent = 0 }, new { line_id = lines[1], financial_resolution = "credit_note_refund", restocking_fee_percent = 10 } } });

        using var response = await client.GetAtAsync(Rates);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        using var filtered = await client.GetAtAsync($"{Rates}?product_id={world.Product}&channel=portal&legal_entity_id={Guid.NewGuid()}&supplier_id={Guid.NewGuid()}&from=2020-01-01&to=2099-12-31");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var totals = data.GetProperty("totals");
        Assert.Equal((1, 2m, 180m - 9m, 9m, 1m), (totals.GetProperty("rma_count").GetInt32(), totals.GetProperty("returned_units").AsDecimal(), totals.GetProperty("refund_amount").AsDecimal(), totals.GetProperty("restocking_fee_recovered").AsDecimal(), totals.GetProperty("write_off_units").AsDecimal()));
        Assert.True(totals.GetProperty("units_sold").AsDecimal() >= 3m);
        Assert.True(totals.GetProperty("return_rate_percent").AsDecimal() > 0m);
        Assert.Equal(["customer_remorse", "defective"], [.. data.GetProperty("by_reason").EnumerateArray().Select(r => r.GetProperty("reason").GetString()!).Order(StringComparer.Ordinal)]);
        Assert.Equal(50m, data.GetProperty("by_reason")[0].GetProperty("share_percent").AsDecimal());
        Assert.Equal(["restock_sellable", "scrap_write_off"], [.. data.GetProperty("by_disposition").EnumerateArray().Select(r => r.GetProperty("disposition").GetString()!).Order(StringComparer.Ordinal)]);
        var product = data.GetProperty("by_product")[0];
        Assert.Equal((world.Product.ToString(), 2m), (product.GetProperty("product_id").GetString(), product.GetProperty("returned_units").AsDecimal()));
        Assert.Equal((1, 0), (data.GetProperty("by_category").GetArrayLength(), data.GetProperty("by_vendor").GetArrayLength()));
        Assert.Equal(HttpStatusCode.OK, filtered.StatusCode);
        Assert.Equal(0, (await filtered.ReadJsonAsync()).GetProperty("data").GetProperty("totals").GetProperty("rma_count").GetInt32());
    }

    [Fact]
    public async Task ReturnRates_ValidateTheFiltersAndTheAccess()
    {
        var world = await factory.SeedReturnsWorldAsync("EngRatesRules");
        var denied = await factory.AddEngineDeniedAsync(world);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var blocked = await factory.CreateBearerClientAsync(denied);

        using var invalid = await client.GetAtAsync($"{Rates}?from=yesterday&to=x&legal_entity_id=x&channel=fax&supplier_id=y&product_id=z");
        using var empty = await reader.GetAtAsync(Rates);
        using var forbidden = await blocked.GetAtAsync(Rates);

        Assert.Equal(["channel", "from", "legal_entity_id", "product_id", "supplier_id", "to"], [.. (await invalid.ErrorKeysAsync()).Order(StringComparer.Ordinal)]);
        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
        var data = (await empty.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((0, 0m, 0), (data.GetProperty("totals").GetProperty("rma_count").GetInt32(), data.GetProperty("totals").GetProperty("return_rate_percent").AsDecimal(), data.GetProperty("by_product").GetArrayLength()));
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }
}
