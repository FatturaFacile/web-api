// <copyright file="CmmsPlanTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The maintenance plans and spare parts of the CMMS module over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CmmsPlanTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/cmms";
    private const string Plans = Root + "/plans";
    private const string SpareParts = Root + "/spare-parts";

    /// <summary>Plans are validated, created, scheduled, changed, turned into work orders once and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Plans_AreManaged_AndGenerateWorkOrders()
    {
        var world = await factory.SeedInventoryWorldAsync("CmmsPlans");
        var product = await factory.AddProductAsync(world.Tenant, "CMMS-FILTER", "Filter");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var asset = await client.CreateAsync($"{Root}/assets", new { asset_level = "machine", code = "PM-1", name = "Press" });
        var yesterday = DateTime.UtcNow.AddDays(-40).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        var plan = await client.CreateAsync(Plans, new
        {
            code = "P-MONTHLY",
            name = "Monthly check",
            description = "Check the press",
            asset_id = asset.Id(),
            trigger_type = "time",
            time_interval = 1,
            time_unit = "months",
            start_date = yesterday,
            priority = "high",
            safety_instructions = "Gloves",
            loto_procedure = "Cut power",
            required_skills = new[] { "electrician" },
            tasks = new object[] { new { title = "Pressure", task_type = "measurement", unit = "bar", min_value = 1, max_value = 9 } },
            parts = new object[] { new { product_id = product, quantity = 2 } },
        });
        var item = $"{Plans}/{plan.Id()}";

        using var denied = await reader.PostAsJsonAsync(Plans, new { code = "X" });
        using var invalid = await client.PostAsJsonAsync(Plans, new { trigger_type = "x", tasks = new object[] { new { min_value = 5, max_value = 1 } }, parts = new object[] { new { quantity = 0 } } });
        using var incomplete = await client.PostAsJsonAsync(Plans, new { code = "P-U", name = "Usage", asset_id = asset.Id(), trigger_type = "usage" });
        using var duplicate = await client.PostAsJsonAsync(Plans, new { code = "P-MONTHLY", name = "Copy", asset_id = asset.Id(), trigger_type = "time", time_interval = 1, time_unit = "days" });
        using var badProduct = await client.PostAsJsonAsync(Plans, new { code = "P-BAD", name = "Bad", asset_id = asset.Id(), trigger_type = "time", time_interval = 1, time_unit = "days", parts = new object[] { new { product_id = Guid.NewGuid() } } });
        using var moved = await client.PutAsJsonAsync(item, new { asset_id = asset.Id() });
        using var changed = await client.PutAsJsonAsync(item, new { tolerance_days = 3, name = "Monthly service" });
        using var listed = await reader.GetAtAsync($"{Plans}?asset_id={asset.Id()}&trigger_type=time&is_active=true&search=monthly");
        using var calendar = await reader.GetAtAsync($"{Plans}/calendar");
        using var evaluated = await client.PostAsJsonAsync($"{Plans}/evaluate", new { });
        using var again = await client.PostAsJsonAsync($"{Plans}/evaluate", new { });
        using var busy = await client.PostAsJsonAsync($"{item}/generate", new { });
        using var scheduled = await reader.GetAtAsync($"{Plans}/calendar?from={yesterday}&to=2999-01-01");
        using var blocked = await client.DeleteAsync(new Uri(item, UriKind.Relative));

        var free = await client.CreateAsync(Plans, new { code = "P-FREE", name = "Yearly", asset_id = asset.Id(), trigger_type = "time", time_interval = 1, time_unit = "years" });
        using var generated = await client.PostAsJsonAsync($"{Plans}/{free.Id()}/generate", new { });
        var spare = await client.CreateAsync(Plans, new { code = "P-SPARE", name = "Weekly", asset_id = asset.Id(), trigger_type = "time", time_interval = 1, time_unit = "weeks" });
        using var deleted = await client.DeleteAsync(new Uri($"{Plans}/{spare.Id()}", UriKind.Relative));
        using var gone = await reader.GetAtAsync($"{Plans}/{spare.Id()}");

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, incomplete.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badProduct.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, moved.StatusCode);
        var updated = await DataAsync(changed);
        Assert.Equal("Monthly service", updated.GetProperty("name").GetString());
        Assert.Equal(1, updated.GetProperty("tasks").GetArrayLength());
        Assert.Equal("CMMS-FILTER", updated.GetProperty("parts")[0].GetProperty("sku").GetString());
        Assert.Equal([plan.Id()], (await listed.ReadJsonAsync()).Strings("id"));
        Assert.Equal("overdue", (await DataAsync(calendar))[0].GetProperty("state").GetString());
        var outcome = await DataAsync(evaluated);
        Assert.Equal(1, outcome.GetProperty("count").GetInt32());
        Assert.Equal("high", outcome.GetProperty("generated")[0].GetProperty("priority").GetString());
        Assert.Equal(2m, outcome.GetProperty("generated")[0].GetProperty("parts")[0].GetProperty("quantity_planned").GetDecimal());
        Assert.Equal(0, (await DataAsync(again)).GetProperty("count").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, busy.StatusCode);
        Assert.Equal("generated", (await DataAsync(scheduled))[0].GetProperty("state").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.Created, generated.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>A reading past the threshold raises the work order of a usage plan.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task UsagePlans_FallDue_OnTheReading()
    {
        var world = await factory.SeedInventoryWorldAsync("CmmsUsage");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var asset = await client.CreateAsync($"{Root}/assets", new { asset_level = "machine", code = "U-1", name = "Compressor", meter_type = "operating_hours" });
        var readings = $"{Root}/assets/{asset.Id()}/meter-readings";
        var plan = await client.CreateAsync(Plans, new { code = "U-500", name = "Oil change", asset_id = asset.Id(), trigger_type = "usage", usage_interval = 500 });

        using var first = await client.PostAsJsonAsync(readings, new { reading_value = 100 });
        using var projected = await client.GetAtAsync($"{Plans}/calendar?to=2999-01-01");
        using var reached = await client.PostAsJsonAsync(readings, new { reading_value = 510 });
        using var calendar = await client.GetAtAsync($"{Plans}/calendar?to=2999-01-01");

        Assert.Equal(500m, plan.GetProperty("next_due_reading").GetDecimal());
        Assert.Equal("upcoming", (await DataAsync(projected))[0].GetProperty("state").GetString());
        Assert.Equal(HttpStatusCode.Created, reached.StatusCode);
        Assert.Equal("generated", (await DataAsync(calendar))[0].GetProperty("state").GetString());
    }

    /// <summary>Spare parts show the stock of their product and are filtered by its state.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SpareParts_ShowStockAndHealth()
    {
        var world = await factory.SeedInventoryWorldAsync("CmmsSpares");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var stocked = await factory.AddProductAsync(world.Tenant, "CMMS-BEARING", "Bearing");
        var missing = await factory.AddProductAsync(world.Tenant, "CMMS-BELT", "Belt");
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var linked = await ctx.StockItems.IgnoreQueryFilters().FirstAsync(x => x.Id == stock.ItemA);
            linked.Link(companyId: null, stocked);
            return await ctx.SaveChangesAsync();
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var asset = await client.CreateAsync($"{Root}/assets", new { asset_level = "machine", code = "S-1", name = "Lathe" });
        var bill = $"{Root}/assets/{asset.Id()}/spare-parts";

        var bearing = await client.CreateAsync(bill, new { product_id = stocked, warehouse_id = stock.Warehouse, reorder_point = 10, is_critical = true });
        var belt = await client.CreateAsync(SpareParts, new { asset_id = asset.Id(), product_id = missing });
        using var duplicate = await client.PostAsJsonAsync(bill, new { product_id = stocked });
        using var invalid = await client.PostAsJsonAsync(SpareParts, new { reorder_point = -1, lead_time_days = -1 });
        using var badWarehouse = await client.PutAsJsonAsync($"{SpareParts}/{belt.Id()}", new { warehouse_id = Guid.NewGuid() });
        using var badSupplier = await client.PutAsJsonAsync($"{SpareParts}/{belt.Id()}", new { supplier_id = Guid.NewGuid() });
        using var changed = await client.PutAsJsonAsync($"{SpareParts}/{bearing.Id()}", new { reorder_point = 600 });
        using var all = await reader.GetAtAsync($"{SpareParts}?asset_id={asset.Id()}");
        using var critical = await reader.GetAtAsync($"{SpareParts}?health=critical&asset_id={asset.Id()}");
        using var found = await reader.GetAtAsync($"{SpareParts}?search=bear&is_critical=1&asset_id={asset.Id()}");
        using var ofAsset = await reader.GetAtAsync(bill);
        using var removed = await client.DeleteAsync(new Uri($"{SpareParts}/{belt.Id()}", UriKind.Relative));
        using var gone = await client.DeleteAsync(new Uri($"{SpareParts}/{belt.Id()}", UriKind.Relative));

        Assert.Equal(500m, bearing.GetProperty("on_hand").GetDecimal());
        Assert.Equal("ok", bearing.GetProperty("health").GetString());
        Assert.Equal("critical", belt.GetProperty("health").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badWarehouse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSupplier.StatusCode);
        Assert.Equal("low", (await DataAsync(changed)).GetProperty("health").GetString());
        Assert.Equal([bearing.Id(), belt.Id()], (await all.ReadJsonAsync()).Strings("id"));
        Assert.Equal([belt.Id()], (await critical.ReadJsonAsync()).Strings("id"));
        Assert.Equal([bearing.Id()], (await found.ReadJsonAsync()).Strings("id"));
        Assert.Equal(2, (await DataAsync(ofAsset)).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("data");
}
