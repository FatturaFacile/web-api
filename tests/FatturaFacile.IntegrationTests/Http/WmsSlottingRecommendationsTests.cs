// <copyright file="WmsSlottingRecommendationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The slotting recommendations of the WMS module: the analysis of the picks, the rules that steer it, listing and filtering, acceptance
/// (which creates a move task) and rejection, validation, access, the isolation between companies and the dashboard count.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsSlottingRecommendationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Recommendations = "/api/v1/wms/slotting-recommendations";
    private const string SlottingRules = "/api/v1/wms/slotting-rules";

    [Fact]
    public async Task Generate_ProposesTheMovesTheVelocityOfTheItemsAsksFor()
    {
        var world = await factory.SeedInvoicingWorldAsync("SlGen");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);

        using var response = await client.PostAsJsonAsync(Recommendations + "/generate", new { warehouse_id = floor.Warehouse });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = await response.ReportDataAsync();
        var summary = data.GetProperty("summary");
        Assert.Equal((3, 2, 0, 30), (summary.GetProperty("analysed_items").GetInt32(), summary.GetProperty("recommendations").GetInt32(), summary.GetProperty("without_free_bin").GetInt32(), summary.GetProperty("period_days").GetInt32()));
        var rows = data.GetProperty("recommendations").EnumerateArray().ToDictionary(r => Guid.Parse(r.GetProperty("stock_item_id").GetString()!));
        Assert.Equal(2, rows.Count);
        var fast = rows[floor.Fast];
        Assert.Equal(("A", 0.2666m, floor.Storage.ToString(), floor.PickNear.ToString(), "picking", "pending"), (fast.GetProperty("abc_class").GetString(), fast.GetProperty("velocity").GetDecimal(), fast.GetProperty("from_bin_id").GetString(), fast.GetProperty("to_bin_id").GetString(), fast.GetProperty("target_bin_type").GetString(), fast.GetProperty("status").GetString()));
        Assert.Equal(("S1", "P1"), (fast.GetProperty("from_bin").GetProperty("code").GetString(), fast.GetProperty("to_bin").GetProperty("code").GetString()));
        Assert.StartsWith("FAST-", fast.GetProperty("stock_item").GetProperty("sku").GetString(), StringComparison.Ordinal);
        Assert.Contains("picking", fast.GetProperty("reason").GetString(), StringComparison.Ordinal);
        Assert.Equal(JsonValueKind.Null, fast.GetProperty("task_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, fast.GetProperty("decided_at").ValueKind);
        var slow = rows[floor.Slow];
        Assert.Equal(("C", 0m, floor.PickHolding.ToString(), floor.BulkFar.ToString(), "bulk"), (slow.GetProperty("abc_class").GetString(), slow.GetProperty("velocity").GetDecimal(), slow.GetProperty("from_bin_id").GetString(), slow.GetProperty("to_bin_id").GetString(), slow.GetProperty("target_bin_type").GetString()));
        Assert.False(rows.ContainsKey(floor.Medium));
    }

    [Fact]
    public async Task Generate_ReplacesThePendingProposals_AndKeepsTheDecidedOnes()
    {
        var world = await factory.SeedInvoicingWorldAsync("SlRegen");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var first = await GenerateAsync(client, floor.Warehouse);
        var rejected = first.Single(r => r.Item == floor.Slow).Id;
        var replaced = first.Single(r => r.Item == floor.Fast).Id;
        using var reject = await client.PostAsync($"{Recommendations}/{rejected}/reject", null);

        using var again = await client.PostAsJsonAsync(Recommendations + "/generate", new { warehouse_id = floor.Warehouse, period_days = 45 });

        Assert.Equal(HttpStatusCode.OK, reject.StatusCode);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(45, (await again.ReportDataAsync()).GetProperty("summary").GetProperty("period_days").GetInt32());
        var pending = await IdsAsync(client, "?status=pending");
        var all = await IdsAsync(client, string.Empty);
        Assert.Equal(2, pending.Length);
        Assert.DoesNotContain(replaced, pending);
        Assert.DoesNotContain(rejected, pending);
        Assert.Contains(rejected, all);
        Assert.Equal(3, all.Length);
    }

    [Fact]
    public async Task Generate_FollowsTheActiveRulesOfTheWarehouse()
    {
        var world = await factory.SeedInvoicingWorldAsync("SlRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        _ = await CreateRuleAsync(client, new { warehouse_id = floor.Warehouse, name = "Mid to bulk", abc_class = "B", target_bin_type = "bulk", priority = 1 });
        _ = await CreateRuleAsync(client, new { warehouse_id = floor.Warehouse, name = "Fast to quarantine", abc_class = "A", target_bin_type = "quarantine", priority = 2 });
        _ = await CreateRuleAsync(client, new { warehouse_id = floor.Warehouse, name = "Off", abc_class = "C", target_bin_type = "staging", priority = 0, is_active = false });
        _ = await CreateRuleAsync(client, new { warehouse_id = floor.Warehouse, name = "Slow zone", abc_class = "C", min_velocity = 0, max_velocity = 1, target_bin_type = "bulk", target_zone_id = floor.Zone, priority = 3 });

        using var response = await client.PostAsJsonAsync(Recommendations + "/generate", new { warehouse_id = floor.Warehouse });

        var data = await response.ReportDataAsync();
        var summary = data.GetProperty("summary");
        Assert.Equal((2, 1), (summary.GetProperty("recommendations").GetInt32(), summary.GetProperty("without_free_bin").GetInt32()));
        var rows = data.GetProperty("recommendations").EnumerateArray().ToDictionary(r => Guid.Parse(r.GetProperty("stock_item_id").GetString()!));
        Assert.Equal(floor.BulkNear.ToString(), rows[floor.Medium].GetProperty("to_bin_id").GetString());
        Assert.Equal(JsonValueKind.String, rows[floor.Medium].GetProperty("slotting_rule_id").ValueKind);
        Assert.Equal(floor.BulkFar.ToString(), rows[floor.Slow].GetProperty("to_bin_id").GetString());
        Assert.False(rows.ContainsKey(floor.Fast));
    }

    [Fact]
    public async Task Generate_RefusesMissingAndInvalidValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("SlInvalid");
        var other = await factory.SeedInvoicingWorldAsync("SlInvalidOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var foreignWarehouse = await factory.AddWarehouseAsync(other.Tenant, "Elsewhere");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Own");

        using var empty = await client.PostAsJsonAsync(Recommendations + "/generate", new { });
        using var typed = await client.PostAsJsonAsync(Recommendations + "/generate", new { warehouse_id = "nope", period_days = "x" });
        using var unknown = await client.PostAsJsonAsync(Recommendations + "/generate", new { warehouse_id = Guid.NewGuid() });
        using var foreign = await client.PostAsJsonAsync(Recommendations + "/generate", new { warehouse_id = foreignWarehouse });
        using var tooShort = await client.PostAsJsonAsync(Recommendations + "/generate", new { warehouse_id = warehouse, period_days = 6 });
        using var tooLong = await client.PostAsJsonAsync(Recommendations + "/generate", new { warehouse_id = warehouse, period_days = 366 });
        using var emptyWarehouse = await client.PostAsJsonAsync(Recommendations + "/generate", new { warehouse_id = warehouse });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("warehouse_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("warehouse_id", "period_days");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        (await foreign.ReadJsonAsync()).AssertErrors("warehouse_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooShort.StatusCode);
        (await tooShort.ReadJsonAsync()).AssertErrors("period_days");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.OK, emptyWarehouse.StatusCode);
        Assert.Equal(0, (await emptyWarehouse.ReportDataAsync()).GetProperty("summary").GetProperty("analysed_items").GetInt32());
    }

    [Fact]
    public async Task Accept_CreatesAMoveTask_ForTheStockOfTheSourceBin()
    {
        var world = await factory.SeedInvoicingWorldAsync("SlAccept");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var generated = await GenerateAsync(client, floor.Warehouse);
        var fast = generated.Single(r => r.Item == floor.Fast).Id;

        using var accept = await client.PostAsync($"{Recommendations}/{fast}/accept", null);
        using var acceptAgain = await client.PostAsync($"{Recommendations}/{fast}/accept", null);
        using var rejectAccepted = await client.PostAsync($"{Recommendations}/{fast}/reject", null);

        Assert.Equal(HttpStatusCode.OK, accept.StatusCode);
        var data = await accept.ReportDataAsync();
        Assert.Equal("accepted", data.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.String, data.GetProperty("task_id").ValueKind);
        Assert.Equal(JsonValueKind.String, data.GetProperty("decided_at").ValueKind);
        var task = await factory.TaskByReferenceAsync($"slotting:{fast}");
        Assert.Equal((WmsTaskTypes.Move, WmsTaskStatuses.Open, 40, 10m), (task.TaskType, task.Status, task.Priority, task.PlannedQuantity));
        Assert.Equal((floor.Storage, floor.PickNear, floor.Fast, floor.Warehouse), (task.SourceBinId, task.DestinationBinId, task.StockItemId, task.WarehouseId));
        Assert.Equal(data.GetProperty("task_id").GetString(), task.Id.ToString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, acceptAgain.StatusCode);
        (await acceptAgain.ReadJsonAsync()).AssertErrors("status");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejectAccepted.StatusCode);
    }

    [Fact]
    public async Task Accept_RefusesAMoveTheStockOrTheBinNoLongerAllows()
    {
        var world = await factory.SeedInvoicingWorldAsync("SlStale");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var generated = await GenerateAsync(client, floor.Warehouse);
        var fast = generated.Single(r => r.Item == floor.Fast).Id;
        var slow = generated.Single(r => r.Item == floor.Slow).Id;
        await factory.LockBinAsync(floor.PickNear);
        await factory.EmptyBinAsync(floor.PickHolding, floor.Slow);

        using var locked = await client.PostAsync($"{Recommendations}/{fast}/accept", null);
        using var gone = await client.PostAsync($"{Recommendations}/{slow}/accept", null);
        using var rejected = await client.PostAsync($"{Recommendations}/{fast}/reject", null);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        (await locked.ReadJsonAsync()).AssertErrors("destination_bin_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, gone.StatusCode);
        (await gone.ReadJsonAsync()).AssertErrors("status");
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        var data = await rejected.ReportDataAsync();
        Assert.Equal("rejected", data.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.String, data.GetProperty("decided_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("task_id").ValueKind);
    }

    [Fact]
    public async Task Index_FiltersAndShowsTheRecommendations_AndRefusesBadFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("SlIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var generated = await GenerateAsync(client, floor.Warehouse);
        var fast = generated.Single(r => r.Item == floor.Fast).Id;
        var slow = generated.Single(r => r.Item == floor.Slow).Id;
        using var reject = await client.PostAsync($"{Recommendations}/{slow}/reject", null);
        Assert.Equal(HttpStatusCode.OK, reject.StatusCode);

        var byWarehouse = await IdsAsync(client, $"?warehouse_id={floor.Warehouse}");
        var elsewhere = await IdsAsync(client, $"?warehouse_id={Guid.NewGuid()}");
        var byStatus = await IdsAsync(client, "?status=rejected");
        var byClass = await IdsAsync(client, "?abc_class=A");
        var byItem = await IdsAsync(client, $"?stock_item_id={floor.Slow}");
        var sorted = await IdsAsync(client, "?sort_by=abc_class&sort_dir=desc");
        using var shown = await client.GetAtAsync($"{Recommendations}/{fast}");
        using var missing = await client.GetAtAsync($"{Recommendations}/{Guid.NewGuid()}");
        using var badWarehouse = await client.GetAtAsync($"{Recommendations}?warehouse_id=nope");
        using var badStatus = await client.GetAtAsync($"{Recommendations}?status=done");
        using var badClass = await client.GetAtAsync($"{Recommendations}?abc_class=D");
        using var badItem = await client.GetAtAsync($"{Recommendations}?stock_item_id=nope");

        Assert.Equal(2, byWarehouse.Length);
        Assert.Empty(elsewhere);
        Assert.Equal([slow], byStatus);
        Assert.Equal([fast], byClass);
        Assert.Equal([slow], byItem);
        Assert.Equal([slow, fast], sorted);
        var data = await shown.ReportDataAsync();
        Assert.Equal((fast.ToString(), "pending", "A"), (data.GetProperty("id").GetString(), data.GetProperty("status").GetString(), data.GetProperty("abc_class").GetString()));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        foreach (var (response, field) in new[] { (badWarehouse, "warehouse_id"), (badStatus, "status"), (badClass, "abc_class"), (badItem, "stock_item_id") })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            (await response.ReadJsonAsync()).AssertErrors(field);
        }
    }

    [Fact]
    public async Task Recommendations_AreIsolatedBetweenCompanies_AndNeedAccessToTheWmsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("SlAccess");
        var other = await factory.SeedInvoicingWorldAsync("SlAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "SlDenied", TenantRoles.Member, "deny:wms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var generated = await GenerateAsync(client, floor.Warehouse);
        var id = generated[0].Id;

        using var crossShow = await foreign.GetAtAsync($"{Recommendations}/{id}");
        using var crossAccept = await foreign.PostAsync($"{Recommendations}/{id}/accept", null);
        using var crossReject = await foreign.PostAsync($"{Recommendations}/{id}/reject", null);
        using var crossGenerate = await foreign.PostAsJsonAsync(Recommendations + "/generate", new { warehouse_id = floor.Warehouse });
        using var crossList = await foreign.GetAtAsync(Recommendations);
        using var deniedList = await denied.GetAtAsync(Recommendations);
        using var readerList = await reader.GetAtAsync(Recommendations);
        using var readerShow = await reader.GetAtAsync($"{Recommendations}/{id}");
        using var readerGenerate = await reader.PostAsJsonAsync(Recommendations + "/generate", new { warehouse_id = floor.Warehouse });
        using var readerAccept = await reader.PostAsync($"{Recommendations}/{id}/accept", null);
        using var readerReject = await reader.PostAsync($"{Recommendations}/{id}/reject", null);
        using var anonymousList = await anonymous.GetAtAsync(Recommendations);

        Assert.Equal(HttpStatusCode.NotFound, crossShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossAccept.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossReject.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, crossGenerate.StatusCode);
        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerGenerate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerAccept.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerReject.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    [Fact]
    public async Task TheDashboard_CountsThePendingRecommendations()
    {
        var world = await factory.SeedInvoicingWorldAsync("SlDashboard");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var floor = await factory.SeedWmsFloorAsync(world.Tenant);
        var generated = await GenerateAsync(client, floor.Warehouse);
        using var reject = await client.PostAsync($"{Recommendations}/{generated[0].Id}/reject", null);

        using var dashboard = await client.GetAtAsync($"/api/v1/wms/dashboard?warehouse_id={floor.Warehouse}");
        using var elsewhere = await client.GetAtAsync($"/api/v1/wms/dashboard?warehouse_id={Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, reject.StatusCode);
        Assert.Equal(1, (await dashboard.ReportDataAsync()).GetProperty("pending_recommendations").GetInt32());
        Assert.Equal(0, (await elsewhere.ReportDataAsync()).GetProperty("pending_recommendations").GetInt32());
    }

    private static async Task<Guid> CreateRuleAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(SlottingRules, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<(Guid Id, Guid Item)[]> GenerateAsync(HttpClient client, Guid warehouse)
    {
        using var response = await client.PostAsJsonAsync(Recommendations + "/generate", new { warehouse_id = warehouse });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReportDataAsync()).GetProperty("recommendations").EnumerateArray().Select(r => (Guid.Parse(r.GetProperty("id").GetString()!), Guid.Parse(r.GetProperty("stock_item_id").GetString()!)))];
    }

    private static async Task<Guid[]> IdsAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Recommendations + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(d => Guid.Parse(d.GetProperty("id").GetString()!))];
    }
}
