// <copyright file="ManufacturingCostingOrderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.ManufacturingCosting.Orders;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The order cost ledgers, settlement and reports of manufacturing costing.</summary>
/// <param name="factory">The API host.</param>
public sealed class ManufacturingCostingOrderTests(CostingFactory factory) : IClassFixture<CostingFactory>
{
    private const string Orders = "/api/v1/manufacturing/costing/orders";
    private const string Reports = "/api/v1/manufacturing/costing/reports";

    [Fact]
    public async Task Order_IsPosted_Settled_AndReported()
    {
        var world = await factory.SeedPurchasesWorldAsync("MfcOrders");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, producer) = await factory.AddMemberAsync(world.Tenant, "mfc-order-producer", "production");
        using var production = await factory.CreateBearerClientAsync(producer);
        var order = Order("PO-1", "in_progress") with { ActualMaterialCost = 220m, ActualLaborCost = 270m, ActualOverheadCost = 50m, ReceivedValue = 550m };
        factory.Orders.Put(order);
        var url = $"{Orders}/{order.Id}";

        using var missing = await client.GetAtAsync($"{Orders}/{Guid.NewGuid()}");
        using var sheet = await client.GetAtAsync(url);
        using var invalid = await client.PostAsJsonAsync($"{url}/entries", new { entry_type = "material_issue", amount = 0 });
        using var noItem = await client.PostAsJsonAsync($"{url}/entries", new { entry_type = "by_product_recovery", amount = 1 });
        using var unknown = await client.PostAsJsonAsync($"{url}/entries", new { entry_type = "labor_time", amount = 1, work_center_id = Guid.NewGuid(), mfg_item_id = Guid.NewGuid() });
        using var wrongType = await client.PostAsJsonAsync($"{url}/entries", new { amount = "x" });
        using var posted = await client.PostAsJsonAsync($"{url}/entries", new { entry_type = "labor_time", amount = 60, quantity = 60, minutes = 60, standard_rate = 60, work_center_id = factory.Orders.Center.Id });
        using var badSettings = await client.PatchAsJsonAsync($"{url}/ledger", new { valuation_method = "x" });
        using var settings = await client.PatchAsJsonAsync($"{url}/ledger", new { valuation_method = "standard_cost", post_to_gl = true });
        using var early = await client.PostAsJsonAsync($"{url}/settle", new { });
        using var preview = await client.PostAsJsonAsync($"{url}/settlement/preview", new { });
        using var badPreview = await client.PostAsJsonAsync($"{url}/settlement/preview", new { valuation_method = "x" });
        factory.Orders.SetStatus(order.Id, "completed");
        using var forbidden = await production.PostAsJsonAsync($"{url}/settle", new { });
        using var settled = await client.PostAsJsonAsync($"{url}/settle", new { posting_date = "2027-03-31" });
        using var again = await client.PostAsJsonAsync($"{url}/settle", new { });
        using var locked = await client.PatchAsJsonAsync($"{url}/ledger", new { valuation_method = "actual_cost" });
        using var closed = await client.PostAsJsonAsync($"{url}/entries", new { entry_type = "labor_time", amount = 1 });
        using var after = await client.GetAtAsync(url);
        using var entries = await client.GetAtAsync($"{url}/entries");
        using var variances = await client.GetAtAsync($"{url}/variances");
        using var list = await client.GetAtAsync($"{Orders}?status=settled_closed&search=po-1");
        using var report = await client.GetAtAsync($"{Reports}/variance-analysis?department_code=DEP1&work_center_id={factory.Orders.Center.Id}&category=labor");
        using var badReport = await client.GetAtAsync($"{Reports}/variance-analysis?from=2027-02-01&to=2027-01-01&category=x&standard=x&fiscal_year=1&item_id={Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.False((await Data(sheet)).GetProperty("is_settled").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noItem.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.Created, posted.StatusCode);
        Assert.Equal(50m, (await Data(posted)).GetProperty("wip_balance_after").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSettings.StatusCode);
        Assert.Equal(HttpStatusCode.OK, settings.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(50m, (await Data(preview)).GetProperty("total_variance").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPreview.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.True((await Data(settled)).GetProperty("identity_holds").GetBoolean());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closed.StatusCode);
        Assert.True((await Data(after)).GetProperty("is_settled").GetBoolean());
        Assert.Equal(2, (await Data(entries)).GetArrayLength());
        Assert.Equal("order", (await Data(variances))[0].GetProperty("scope").GetString());
        Assert.Equal(1, (await Data(list)).GetArrayLength());
        Assert.Equal(30m, (await Data(report)).GetProperty("pareto").GetProperty("category")[0].GetProperty("value").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badReport.StatusCode);
    }

    [Fact]
    public async Task ActualCost_SplitsCoProducts_AndTheWipScheduleIsExported()
    {
        var world = await factory.SeedPurchasesWorldAsync("MfcActual");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bom = new CostingBom(Guid.NewGuid(), 1m, [], [new CostingBomOutput(factory.Structure.Offcut.Id, "co_product", 1m, 20m)]);
        var order = Order("PO-2", "completed") with { Bom = bom, StandardUnitMaterialCost = 80m, StandardUnitLaborCost = 0m, StandardUnitOverheadCost = 0m, ActualMaterialCost = 1000m, ReceivedValue = 700m, Lines = [], Operations = [] };
        factory.Orders.Put(order);
        var url = $"{Orders}/{order.Id}";

        using var opened = await client.PatchAsJsonAsync($"{url}/ledger", new { valuation_method = "actual_cost" });
        using var schedule = await client.GetAtAsync($"{Reports}/wip-valuation?standard=swiss_co_fer17&fiscal_year=2100");
        using var csv = await client.GetAtAsync($"{Reports}/export?dataset=wip");
        using var xlsx = await client.GetAtAsync($"{Reports}/export?format=xlsx&dataset=wip");
        using var pdf = await client.GetAtAsync($"{Reports}/export?format=pdf");
        using var json = await client.GetAtAsync($"{Reports}/export?format=json");
        using var badExport = await client.GetAtAsync($"{Reports}/export?format=x&dataset=x");
        using var settled = await client.PostAsJsonAsync($"{url}/settle", new { });
        using var entries = await client.GetAtAsync($"{url}/entries?entry_type=wip_settlement");

        Assert.Equal(HttpStatusCode.OK, opened.StatusCode);
        Assert.Equal(1, (await Data(schedule)).GetProperty("rows").GetArrayLength());
        Assert.Equal("text/csv", csv.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.OK, xlsx.StatusCode);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        Assert.Equal("application/json", json.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badExport.StatusCode);
        var plan = await Data(settled);
        Assert.Equal(800m, plan.GetProperty("finished_goods_value").GetDecimal());
        Assert.Equal(200m, plan.GetProperty("actual").GetProperty("co_product_allocated").GetDecimal());

        // The co-product receipt and the capitalisation of the residual.
        Assert.Equal(2, (await Data(entries)).GetArrayLength());
    }

    private static async Task<JsonElement> Data(HttpResponseMessage response)
    {
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private CostingOrder Order(string number, string status) => new()
    {
        Id = Guid.NewGuid(),
        Number = number,
        Status = status,
        ItemId = factory.Structure.Finished.Id,
        ItemCode = "FG-1",
        ItemName = "Finished good",
        PlannedStartDate = new(2027, 3, 1),
        TargetQuantity = 10m,
        CompletedQuantity = 10m,
        StandardUnitMaterialCost = 20m,
        StandardUnitLaborCost = 30m,
        StandardUnitOverheadCost = 5m,
        Lines = [new(Guid.NewGuid(), factory.Structure.Steel.Id, 20m, 2m, 10m, 22m, 220m, 0m)],
        Operations = [new(Guid.NewGuid(), 10, "OP10", "Cut", factory.Orders.Center.Id, 60m, 300m, 0m, 0m, 330m, 330m, 0m, 0m)],
    };
}
