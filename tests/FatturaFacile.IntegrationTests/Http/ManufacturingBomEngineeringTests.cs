// <copyright file="ManufacturingBomEngineeringTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Multi-level BOM management, engineering changes and the costing of production orders.</summary>
/// <param name="factory">The API host.</param>
public sealed class ManufacturingBomEngineeringTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/manufacturing";
    private const string Boms = Root + "/boms";
    private const string Changes = Root + "/engineering-changes";
    private const string Costing = Root + "/costing/orders";

    private static string Today => DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    [Fact]
    public async Task Draft_IsAnalysed_CompletedWithCoProducts_AndImported()
    {
        var plant = await Plant.CreateAsync(factory, "MfgBomAnalysis");
        var client = plant.Client;
        var draft = await Send(client, HttpMethod.Post, $"{Boms}/revisions", HttpStatusCode.Created, new { mfg_item_id = plant.Assembly, name = "Assembly", effective_from = "2020-01-01", components = new[] { new { component_item_id = plant.Product, quantity_per = 2 } } });
        var id = draft.GetProperty("bom").Id();
        var coProducts = new { co_products = new[] { new { product_item_id = plant.Side, output_ratio_qty = 1, cost_allocation_percentage = 20 } } };
        var replaced = await Send(client, HttpMethod.Put, $"{Boms}/{id}/co-products", HttpStatusCode.OK, coProducts);
        _ = await Send(client, HttpMethod.Put, $"{Boms}/{id}/co-products", HttpStatusCode.UnprocessableEntity, new { co_products = new[] { new { product_item_id = plant.Assembly, output_ratio_qty = 1, cost_allocation_percentage = 20 } } });
        _ = await Send(client, HttpMethod.Put, $"{Boms}/{id}/co-products", HttpStatusCode.UnprocessableEntity, new { co_products = new[] { new { product_item_id = plant.Side, output_ratio_qty = 0, cost_allocation_percentage = 101 } } });
        var allocation = await Send(client, HttpMethod.Get, $"{Boms}/{id}/cost-allocation", HttpStatusCode.OK);
        var explosion = await Send(client, HttpMethod.Get, $"{Boms}/{id}/explosion?quantity=3&date={Today}&flatten_phantoms=true", HttpStatusCode.OK);
        _ = await Send(client, HttpMethod.Get, $"{Boms}/{id}/explosion?quantity=-1&multi_level=x&flatten_phantoms=y&date=z", HttpStatusCode.UnprocessableEntity);
        var origin = await Send(client, HttpMethod.Get, $"{Boms}/{id}/preferential-origin?threshold_percentage=10", HttpStatusCode.OK);
        _ = await Send(client, HttpMethod.Get, $"{Boms}/{plant.Bom}/preferential-origin", HttpStatusCode.UnprocessableEntity);
        _ = await Send(client, HttpMethod.Get, $"{Boms}/{id}/preferential-origin?threshold_percentage=200", HttpStatusCode.UnprocessableEntity);
        var diff = await Send(client, HttpMethod.Get, $"{Boms}/{id}/diff/{plant.Bom}", HttpStatusCode.OK);
        _ = await Send(client, HttpMethod.Get, $"{Boms}/{id}/diff/{Guid.NewGuid()}", HttpStatusCode.NotFound);

        object[] rows = [new { item_code = "RM2", quantity_per = "1.5" }, new { item_code = "RM2", quantity_per = "1" }, new { item_code = "??", quantity_per = "x" }, new { item_code = "SIDE", quantity_per = "1", uom = "KG" }, new { item_code = "ASM", quantity_per = "1" }];
        var report = await Send(client, HttpMethod.Post, $"{Boms}/import", HttpStatusCode.OK, new { product_code = "ASM", dry_run = true, rows });
        using var rejected = await client.PostAsJsonAsync($"{Boms}/import", new { product_code = "ASM", name = "Bad", dry_run = false, rows });
        var circular = await Send(client, HttpMethod.Post, $"{Boms}/import", HttpStatusCode.OK, new { product_code = "RM", dry_run = true, rows = new[] { new { item_code = "ASM", quantity_per = "1" } } });
        var imported = await Send(client, HttpMethod.Post, $"{Boms}/import", HttpStatusCode.Created, new { product_code = "SIDE", name = "Imported", dry_run = false, rows = new[] { new { item_code = "RM2", quantity_per = "1" } } });
        _ = await Send(client, HttpMethod.Post, $"{Boms}/import", HttpStatusCode.UnprocessableEntity, new { product_code = "SIDE" });

        Assert.Equal(80m, replaced.GetProperty("allocation").GetProperty("primary_percentage").GetDecimal());
        Assert.Equal(1, allocation.GetProperty("co_products").GetArrayLength());
        Assert.Equal(12m, explosion.GetProperty("lines")[1].GetProperty("effective_quantity").GetDecimal());
        Assert.False(origin.GetProperty("eligible").GetBoolean());
        Assert.Equal(1, diff.GetProperty("summary").GetProperty("added").GetInt32());
        Assert.False(report.GetProperty("report").GetProperty("valid").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejected.StatusCode);
        Assert.False(circular.GetProperty("report").GetProperty("valid").GetBoolean());
        Assert.Equal("draft", imported.GetProperty("bom").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Change_IsProposed_Decided_AndImplemented()
    {
        var plant = await Plant.CreateAsync(factory, "MfgEco");
        var client = plant.Client;
        var report = await Send(client, HttpMethod.Post, $"{Boms}/mass-replace", HttpStatusCode.OK, new { obsolete_item_id = plant.Raw, substitute_item_id = plant.Substitute, reason = "Supplier", dry_run = true });
        var replaced = await Send(client, HttpMethod.Post, $"{Boms}/mass-replace", HttpStatusCode.OK, new { obsolete_item_id = plant.Raw, substitute_item_id = plant.Substitute, reason = "Supplier", effective_from = Today });
        _ = await Send(client, HttpMethod.Post, $"{Boms}/mass-replace", HttpStatusCode.UnprocessableEntity, new { obsolete_item_id = plant.Raw, substitute_item_id = plant.Raw, reason = "Same" });
        var massChange = replaced.GetProperty("replaced")[0].GetProperty("eco_id").GetString();
        var (_, manager) = await factory.AddMemberAsync(plant.Tenant, "mfg-eco-manager", "production");
        var approver = await factory.CreateBearerClientAsync(manager);
        _ = await Send(client, HttpMethod.Post, $"{Changes}/{massChange}/approve", HttpStatusCode.Forbidden);
        _ = await Send(client, HttpMethod.Post, $"{Changes}/{massChange}/reject", HttpStatusCode.Forbidden, new { reason = "Own" });
        var rejected = await Send(approver, HttpMethod.Post, $"{Changes}/{massChange}/reject", HttpStatusCode.OK, new { reason = "Not now" });

        var proposed = await Send(client, HttpMethod.Post, $"{Boms}/revisions", HttpStatusCode.Created, new { source_bom_id = plant.Bom, new_revision = "C", reason = "Less waste", components = new[] { new { action = "update", component_item_id = plant.Raw, quantity_per = 3 } } });
        var change = proposed.GetProperty("engineering_change").Id();
        _ = await Send(client, HttpMethod.Post, $"{Changes}/{change}/implement", HttpStatusCode.UnprocessableEntity);
        _ = await Send(approver, HttpMethod.Post, $"{Changes}/{change}/approve", HttpStatusCode.OK);
        var implemented = await Send(approver, HttpMethod.Post, $"{Changes}/{change}/implement", HttpStatusCode.OK);
        var released = implemented.GetProperty("resulting_bom_id").GetString()!;

        var created = await Send(client, HttpMethod.Post, Changes, HttpStatusCode.Created, new { bom_id = released, title = "Add part", reason = "Design", components = new[] { new { action = "add", component_item_id = plant.Substitute, quantity_per = 1 } } });
        var draft = created.Id();
        _ = await Send(client, HttpMethod.Post, $"{Changes}/{draft}/submit", HttpStatusCode.OK);
        _ = await Send(client, HttpMethod.Post, $"{Changes}/{draft}/submit", HttpStatusCode.UnprocessableEntity);
        _ = await Send(approver, HttpMethod.Post, $"{Changes}/{draft}/approve", HttpStatusCode.OK);
        // The released revision is already effective today.
        _ = await Send(approver, HttpMethod.Post, $"{Changes}/{draft}/implement", HttpStatusCode.UnprocessableEntity);
        _ = await Send(client, HttpMethod.Post, Changes, HttpStatusCode.UnprocessableEntity, new { bom_id = Guid.NewGuid(), effective_date = "2000-01-01" });
        var list = await Send(client, HttpMethod.Get, $"{Changes}?status=implemented", HttpStatusCode.OK);
        var shown = await Send(client, HttpMethod.Get, $"{Changes}/{change}", HttpStatusCode.OK);
        _ = await Send(client, HttpMethod.Get, $"{Changes}/{Guid.NewGuid()}", HttpStatusCode.NotFound);

        Assert.Equal(JsonValueKind.Null, report.GetProperty("replaced")[0].GetProperty("eco_id").ValueKind);
        Assert.Equal("rejected", rejected.GetProperty("status").GetString());
        Assert.Equal("implemented", implemented.GetProperty("status").GetString());
        Assert.Equal(1, list.GetArrayLength());
        Assert.Equal(1, shown.GetProperty("diff_payload").GetProperty("summary").GetProperty("modified").GetInt32());
    }

    [Theory]
    [InlineData("standard_cost")]
    [InlineData("actual_cost")]
    public async Task ProductionOrder_IsCosted_AndSettled_WithItsCoProduct(string method)
    {
        var plant = await Plant.CreateAsync(factory, "MfgSettle" + method, withCoProduct: true);
        var client = plant.Client;
        var order = (await Send(client, HttpMethod.Post, Root + "/production-orders", HttpStatusCode.Created, new { mfg_item_id = plant.Product, target_quantity = 10, planned_start_date = Today, planned_end_date = Today })).Id();
        var released = await Send(client, HttpMethod.Post, $"{Root}/production-orders/{order}/release", HttpStatusCode.OK);
        var line = released.GetProperty("lines")[0].Id();
        _ = await Send(client, HttpMethod.Post, $"{Root}/production-orders/{order}/issues", HttpStatusCode.Created, new { lines = new[] { new { line_id = line, quantity = 20 } } });
        _ = await Send(client, HttpMethod.Post, $"{Costing}/{order}/entries", HttpStatusCode.Created, new { entry_type = "overhead_absorption", amount = 15 });
        _ = await Send(client, HttpMethod.Post, $"{Costing}/{order}/entries", HttpStatusCode.Created, new { entry_type = "labor_time", amount = 12, minutes = 30 });
        _ = await Send(client, HttpMethod.Post, $"{Costing}/{order}/entries", HttpStatusCode.Created, new { entry_type = "by_product_recovery", amount = 2, quantity = 1, mfg_item_id = plant.Side });
        _ = await Send(client, HttpMethod.Post, $"{Root}/production-orders/{order}/receipts", HttpStatusCode.Created, new { quantity = 10, generate_lot = true });
        _ = await Send(client, HttpMethod.Post, $"{Root}/production-orders/{order}/complete", HttpStatusCode.OK);
        var listed = await Send(client, HttpMethod.Get, Costing, HttpStatusCode.OK);
        var plan = await Send(client, HttpMethod.Post, $"{Costing}/{order}/settlement/preview", HttpStatusCode.OK, new { valuation_method = method });
        _ = await Send(client, HttpMethod.Post, $"{Costing}/{order}/settle", HttpStatusCode.OK, new { valuation_method = method });
        var shown = await Send(client, HttpMethod.Get, $"{Root}/production-orders/{order}", HttpStatusCode.OK);

        Assert.NotEqual(0, listed.GetArrayLength());
        Assert.Equal(1, plan.GetProperty("co_products").GetArrayLength());
        Assert.Equal("closed", shown.GetProperty("status").GetString());
        Assert.Equal(0m, shown.GetProperty("wip_balance").GetDecimal());
    }

    private static async Task<JsonElement> Send(HttpClient client, HttpMethod method, string url, HttpStatusCode expected, object? body = null)
    {
        var request = method == HttpMethod.Get
            ? client.GetAtAsync(url)
            : Write(client, method, url, body ?? new { });
        using var response = await request;
        var json = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, $"{url} {response.StatusCode} {json}");
        return json.TryGetProperty("data", out var data) ? data.Clone() : json.Clone();
    }

    private static Task<HttpResponseMessage> Write(HttpClient client, HttpMethod method, string url, object body) =>
        method == HttpMethod.Put ? client.PutAsJsonAsync(url, body) : client.PostAsJsonAsync(url, body);

    private sealed record Plant(HttpClient Client, Guid Tenant, string Raw, string Substitute, string Product, string Side, string Assembly, string Bom)
    {
        public static async Task<Plant> CreateAsync(ApiFactory factory, string label, bool withCoProduct = false)
        {
            var world = await factory.SeedInventoryWorldAsync(label);
            var stock = await factory.SeedStockAsync(world.Tenant);
            var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
            var year = DateTime.UtcNow.Year;
            var fiscalYear = await client.CreateFiscalYearAsync(year);
            _ = await client.CreateFiscalPeriodAsync(fiscalYear.Id(), year, DateTime.UtcNow.Month);

            // All items move the lot-tracked stock item that has stock.
            async Task<string> Item(string code, string type, int exw) =>
                (await Send(client, HttpMethod.Post, Root + "/items", HttpStatusCode.Created, new { item_code = code, name = code, item_type = type, uom = "PCE", standard_cost = 8, exw_price = exw, stock_item_id = stock.ItemA })).Id();

            var raw = await Item("RM", "raw_material", 0);
            var substitute = await Item("RM2", "raw_material", 0);
            var product = await Item("FG", "finished_good", 0);
            var side = await Item("SIDE", "subassembly", 0);
            var assembly = await Item("ASM", "finished_good", 20);
            var bom = (await Send(client, HttpMethod.Post, Boms, HttpStatusCode.Created, new { mfg_item_id = product, name = "Bill", effective_from = "2020-01-01", components = new[] { new { component_item_id = raw, quantity_per = 2 } } })).Id();
            if (withCoProduct)
            {
                _ = await Send(client, HttpMethod.Put, $"{Boms}/{bom}/co-products", HttpStatusCode.OK, new { co_products = new[] { new { product_item_id = side, output_ratio_qty = 1, cost_allocation_percentage = 10 } } });
            }

            _ = await Send(client, HttpMethod.Post, $"{Boms}/{bom}/activate", HttpStatusCode.OK);
            return new Plant(client, world.Tenant, raw, substitute, product, side, assembly, bom);
        }
    }
}
