// <copyright file="AssetMaintenanceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The maintenance plans, work orders, alerts and register of the assets over HTTP.</summary>
/// <param name="factory">The application factory.</param>
public sealed class AssetMaintenanceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Plans = MaintenanceTestSupport.Maintenance + "/plans";

    private const string Orders = MaintenanceTestSupport.Maintenance + "/work-orders";

    [Fact]
    public async Task Plans_AreCreated_Listed_Changed_AndOpenOneWorkOrder()
    {
        var world = await factory.SeedInventoryWorldAsync("EamPlans");
        var asset = await factory.AddAssetAsync(world.Tenant, "PL-1");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var plan = await owner.SendForDataAsync(Plans, new { name = "Oil change", asset_id = asset, frequency_days = 30, checklist = new[] { "drain" }, next_due_date = "2020-01-01" }, HttpStatusCode.Created);
        var id = plan.GetProperty("id").GetString()!;
        using var invalid = await owner.PostAtAsync(Plans, new { trigger_type = "meter" });
        using var forbidden = await reader.PostAtAsync(Plans, new { name = "No", asset_id = asset });
        using var list = await reader.GetAtAsync(Plans + "?active=1&asset_id=" + asset);
        using var due = await reader.GetAtAsync(Plans + "/due");
        using var badDate = await reader.GetAtAsync(Plans + "/due?as_of=soon");
        using var shown = await reader.GetAtAsync(Plans + "/" + id);
        using var changed = await owner.PutAtAsync(Plans + "/" + id, new { estimated_cost = 12.5 });
        using var missing = await reader.GetAtAsync(Plans + "/" + Guid.NewGuid());
        var order = await owner.SendForDataAsync(Plans + "/" + id + "/work-orders", new { }, HttpStatusCode.Created);
        using var twice = await owner.PostAtAsync(Plans + "/" + id + "/work-orders", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(id, (await due.ReadJsonAsync()).GetProperty("data")[0].GetProperty("id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal("12.50", (await changed.ReadJsonAsync()).GetProperty("data").GetProperty("estimated_cost").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(("scheduled", "2020-01-01"), (order.GetProperty("status").GetString(), order.GetProperty("scheduled_date").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
    }

    [Fact]
    public async Task WorkOrders_IssueStock_AreCompletedAsUpgrade_AndFeedTheSummaryAndTheRegister()
    {
        var world = await factory.SeedInventoryWorldAsync("EamOrders");
        var asset = await factory.AddAssetAsync(world.Tenant, "WO-1");
        var product = await factory.AddProductAsync(world.Tenant, "EAM-PART-" + Guid.NewGuid().ToString("N")[..8]);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddStockAsync(world.Tenant, product, 3m);
        var today = DateTime.UtcNow;
        var fiscalYear = await owner.CreateFiscalYearAsync(today.Year);
        _ = await owner.CreateFiscalPeriodAsync(fiscalYear.GetProperty("id").GetString()!, today.Year, today.Month);

        var order = await owner.SendForDataAsync(Orders, new { asset_id = asset, maintenance_type = "corrective", estimated_cost = 50 }, HttpStatusCode.Created);
        var path = Orders + "/" + order.GetProperty("id").GetString();
        var started = await owner.SendForDataAsync(path + "/start", new { }, HttpStatusCode.OK);
        var issuedPart = await owner.SendForDataAsync(path + "/parts", new { product_id = product, quantity = 1, warehouse_id = warehouse }, HttpStatusCode.Created);
        using var noStock = await owner.PostAtAsync(path + "/parts", new { product_id = product, quantity = 100 });
        var completed = await owner.SendForDataAsync(
            path + "/complete",
            new { labor_cost = 100, external_service_cost = 20.5, capitalize_as_upgrade = true, resolution_notes = "Replaced", parts_consumed = new[] { new { description = "Seal", quantity = 2 } } },
            HttpStatusCode.OK);
        using var again = await owner.PostAtAsync(path + "/complete", new { });
        using var cancel = await owner.PostAtAsync(path + "/cancel", new { });
        using var shown = await owner.GetAtAsync(path);
        using var list = await owner.GetAtAsync(Orders + "?status=completed&maintenance_type=corrective&asset_id=" + asset);
        using var summary = await owner.GetAtAsync(MaintenanceTestSupport.Root + "/assets/" + asset + "/maintenance-summary");
        var year = DateTime.UtcNow.Year.ToString(System.Globalization.CultureInfo.InvariantCulture);
        using var register = await owner.GetAtAsync(MaintenanceTestSupport.Root + "/reports/asset-register?year=" + year);
        using var csv = await owner.GetAtAsync(MaintenanceTestSupport.Root + "/reports/asset-register?format=csv&year=" + year);
        using var pdf = await owner.GetAtAsync(MaintenanceTestSupport.Root + "/reports/asset-register?format=pdf&locale=it&year=" + year);
        using var noYear = await owner.GetAtAsync(MaintenanceTestSupport.Root + "/reports/asset-register");

        Assert.Equal("in_progress", started.GetProperty("status").GetString());
        Assert.Equal(("completed", "128.50"), (completed.GetProperty("status").GetString(), completed.GetProperty("total_cost").GetString()));
        Assert.Equal(JsonValueKind.String, completed.GetProperty("journal_entry_id").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancel.StatusCode);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("128.50", (await summary.ReadJsonAsync()).GetProperty("data").GetProperty("capitalized_cost").GetString());
        Assert.Equal(HttpStatusCode.OK, register.StatusCode);
        Assert.Equal("text/csv", csv.Content.Headers.ContentType!.MediaType);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType!.MediaType);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noStock.StatusCode);
        Assert.Equal(JsonValueKind.String, issuedPart.GetProperty("stock_movement_id").ValueKind);
    }

    [Fact]
    public async Task AnOrderWithoutStockTracking_TakesPartsAtCost_AndAScheduledOneIsCancelled()
    {
        var world = await factory.SeedInventoryWorldAsync("EamParts");
        var asset = await factory.AddAssetAsync(world.Tenant, "CA-1");
        var product = await factory.AddProductAsync(world.Tenant, "EAM-SRV-" + Guid.NewGuid().ToString("N")[..8]);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var issued = await owner.SendForDataAsync(Orders, new { asset_id = asset }, HttpStatusCode.Created);
        var part = await owner.SendForDataAsync(Orders + "/" + issued.GetProperty("id").GetString() + "/parts", new { product_id = product, quantity = 2.5 }, HttpStatusCode.Created);
        using var foreignProduct = await owner.PostAtAsync(Orders + "/" + issued.GetProperty("id").GetString() + "/parts", new { product_id = Guid.NewGuid(), quantity = 1 });
        var other = await owner.SendForDataAsync(Orders, new { asset_id = asset, priority = "critical" }, HttpStatusCode.Created);
        var cancelled = await owner.SendForDataAsync(Orders + "/" + other.GetProperty("id").GetString() + "/cancel", new { reason = "duplicate" }, HttpStatusCode.OK);
        using var expiring = await owner.GetAtAsync(MaintenanceTestSupport.Root + "/alerts/expiring?days=60");

        Assert.Equal(("2.5000", "8.0000", "20.00"), (part.GetProperty("quantity").GetString(), part.GetProperty("unit_cost").GetString(), part.GetProperty("total_cost").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignProduct.StatusCode);
        Assert.Equal("cancelled", cancelled.GetProperty("status").GetString());
        Assert.Equal(1, (await expiring.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }
}
