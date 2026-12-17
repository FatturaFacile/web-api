// <copyright file="ManufacturingRoutingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The routings, work center capacity and item analysis of manufacturing.</summary>
/// <param name="factory">The API host.</param>
public sealed class ManufacturingRoutingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Items = "/api/v1/manufacturing/items";
    private const string Centers = "/api/v1/manufacturing/work-centers";
    private const string Boms = "/api/v1/manufacturing/boms";
    private const string Routings = "/api/v1/manufacturing/routings";

    [Fact]
    public async Task Routings_AreCreated_Calculated_Revised_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("MfgRoutings");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var raw = (await Create(client, Items, ItemBody("RM", "raw_material", 4m))).Id();
        var good = (await Create(client, Items, ItemBody("FG", "finished_good", 0m))).Id();
        var center = (await Create(client, Centers, CenterBody("WC-1"))).Id();
        var bom = await Create(client, Boms, new { mfg_item_id = good, name = "Bill", effective_from = "2026-01-01", components = new[] { new { component_item_id = raw, quantity_per = 3 } } });
        var bomId = bom.Id();
        var line = bom.GetProperty("components")[0].Id();
        using var released = await client.PostAsJsonAsync($"{Boms}/{bomId}/activate", new { });

        using var invalid = await client.PostAsJsonAsync(Routings, new { mfg_item_id = Guid.NewGuid(), bom_id = Guid.NewGuid(), effective_from = "2026-02-01", effective_to = "2026-01-01", operations = new[] { new { work_center_id = Guid.NewGuid(), machine_center_id = Guid.NewGuid(), subcontractor_contact_id = Guid.NewGuid(), alternate_work_center_ids = new[] { "x" } } } });
        using var withoutOperations = await client.PostAsJsonAsync(Routings, new { mfg_item_id = good, name = "x" });
        using var descending = await client.PostAsJsonAsync(Routings, Body(good, null, Operation(center, 20), Operation(center, 10)));
        using var noCost = await client.PostAsJsonAsync(Routings, Body(good, null, new { operation_code = "S", name = "S", work_center_id = center, is_subcontracted = true }));
        using var noBom = await client.PostAsJsonAsync(Routings, Body(good, null, new { operation_code = "A", name = "A", work_center_id = center, bom_components = new[] { new { bom_component_id = line } } }));
        using var selfAlternate = await client.PostAsJsonAsync(Routings, Body(good, null, new { operation_code = "A", name = "A", work_center_id = center, alternate_work_center_ids = new[] { center } }));

        var routing = await Create(client, Routings, Body(
            good,
            bomId,
            new { operation_code = "CUT", name = "Cut", work_center_id = center, setup_time_minutes = 30, run_time_minutes_per_unit = 6, bom_components = new[] { new { bom_component_id = line } } },
            new { operation_code = "OUT", name = "Paint", work_center_id = center, operation_type = "external_subcontracting", subcontract_unit_cost = 5 }));
        var id = routing.Id();
        using var taken = await client.PostAsJsonAsync(Routings, Body(good, null, Operation(center, 10)));
        using var calculated = await client.PostAsJsonAsync($"{Routings}/{id}/calculate-lead-time-and-cost", new { quantity = 10, start_datetime = "2026-03-02T08:00:00Z" });
        using var badQuantity = await client.PostAsJsonAsync($"{Routings}/{id}/calculate-lead-time-and-cost", new { quantity = 0 });
        using var clone = await client.PostAsJsonAsync($"{Routings}/{id}/clone-revision", new { });
        var copy = (await clone.ReadJsonAsync()).GetProperty("data").Clone();
        using var cloneAgain = await client.PostAsJsonAsync($"{Routings}/{id}/clone-revision", new { revision = "B" });
        using var promoted = await client.PutAsJsonAsync($"{Routings}/{copy.Id()}", new { status = "active", is_default = true, name = "Second", operations = new[] { Operation(center, 10) } });
        using var previous = await client.GetAtAsync($"{Routings}/{id}");
        using var unlinked = await client.PutAsJsonAsync($"{Routings}/{id}", new { bom_id = (Guid?)null });
        using var badPeriod = await client.PutAsJsonAsync($"{Routings}/{id}", new { effective_from = "2026-05-01", effective_to = "2026-04-01" });
        using var list = await client.GetAtAsync($"{Routings}?mfg_item_id={good}");
        using var badList = await client.GetAtAsync($"{Routings}?mfg_item_id=x");
        using var deleted = await client.DeleteAsync(new Uri($"{Routings}/{copy.Id()}", UriKind.Relative));
        using var missing = await client.GetAtAsync($"{Routings}/{copy.Id()}");

        Assert.Equal(HttpStatusCode.OK, released.StatusCode);
        Assert.All(
            new[] { invalid, withoutOperations, descending, noCost, noBom, selfAlternate, taken, badQuantity, cloneAgain, badPeriod, badList },
            response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal("RTG-FG", routing.GetProperty("routing_number").GetString());
        Assert.Equal(2, routing.GetProperty("operations_count").GetInt32());

        // Setup 30 + run 60 on the first step: setup 45, machine 120, labor 60, overhead 45, material 120; bought 50.
        var result = (await calculated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(90m, result.GetProperty("lead_time").GetProperty("total_minutes").GetDecimal());
        Assert.Equal(440m, result.GetProperty("cost").GetProperty("total").GetDecimal());
        Assert.Equal(HttpStatusCode.Created, clone.StatusCode);
        Assert.Equal("B", copy.GetProperty("revision").GetString());
        Assert.Equal("draft", copy.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, promoted.StatusCode);
        Assert.False((await previous.ReadJsonAsync()).GetProperty("data").GetProperty("is_default").GetBoolean());
        Assert.Equal(0, (await unlinked.ReadJsonAsync()).GetProperty("data").GetProperty("operations")[0].GetProperty("bom_components").GetArrayLength());
        Assert.Equal(2, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task WorkCenters_HaveCalendars_Hierarchy_AndAreDeletedWhenUnused()
    {
        var world = await factory.SeedPurchasesWorldAsync("MfgCapacity");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var parent = (await Create(client, Centers, CenterBody("WC-1"))).Id();
        var child = (await Create(client, Centers, new { work_center_code = "WC-2", name = "Child", parent_work_center_id = parent })).Id();

        using var badCalendar = await client.PutAsJsonAsync($"{Centers}/{parent}/calendar", new { days = new[] { new { weekday = 1, available_hours = 8 }, new { weekday = 1, available_hours = 25 } } });
        using var emptyCalendar = await client.PutAsJsonAsync($"{Centers}/{parent}/calendar", new { });
        using var first = await client.PutAsJsonAsync($"{Centers}/{parent}/calendar", new { days = new[] { new { weekday = 1, available_hours = 8 }, new { weekday = 2, available_hours = 8 } } });
        using var second = await client.PutAsJsonAsync($"{Centers}/{parent}/calendar", new { days = new[] { new { weekday = 1, available_hours = 6 }, new { weekday = 3, available_hours = 4 } } });
        using var closed = await client.PostAsJsonAsync($"{Centers}/{parent}/calendar-exceptions", new { calendar_date = "2026-03-04", available_hours = 0, reason = "Holiday" });
        using var changed = await client.PostAsJsonAsync($"{Centers}/{parent}/calendar-exceptions", new { calendar_date = "2026-03-04", available_hours = 2 });
        using var badException = await client.PostAsJsonAsync($"{Centers}/{parent}/calendar-exceptions", new { });
        using var shown = await client.GetAtAsync($"{Centers}/{parent}");
        using var capacity = await client.GetAtAsync($"{Centers}/{parent}/capacity?from=2026-03-02&to=2026-03-05");
        using var badWindow = await client.GetAtAsync($"{Centers}/{parent}/capacity?from=2026-03-05&to=2026-03-02");
        using var noWindow = await client.GetAtAsync($"{Centers}/{parent}/capacity");
        using var hierarchy = await client.GetAtAsync($"{Centers}/{parent}/hierarchy");
        using var inUse = await client.DeleteAsync(new Uri($"{Centers}/{parent}", UriKind.Relative));
        using var deletedChild = await client.DeleteAsync(new Uri($"{Centers}/{child}", UriKind.Relative));
        using var deletedParent = await client.DeleteAsync(new Uri($"{Centers}/{parent}", UriKind.Relative));
        using var missing = await client.GetAtAsync($"{Centers}/{parent}/hierarchy");

        Assert.All(
            new[] { badCalendar, emptyCalendar, badException, badWindow, noWindow },
            response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (first.StatusCode, second.StatusCode));
        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created), (closed.StatusCode, changed.StatusCode));
        Assert.Equal(2, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("shifts").GetArrayLength());

        // Monday 6, Tuesday without capacity, Wednesday replaced by the exception, Thursday without capacity.
        var days = (await capacity.ReadJsonAsync()).GetProperty("data");
        decimal[] gross = [.. days.EnumerateArray().Select(d => d.GetProperty("gross_hours").GetDecimal())];
        Assert.Equal([6m, 0m, 2m, 0m], gross);
        Assert.Equal(1, (await hierarchy.ReadJsonAsync()).GetProperty("data").GetProperty("children").GetArrayLength());
        Assert.Equal(HttpStatusCode.Conflict, inUse.StatusCode);
        Assert.Equal((HttpStatusCode.NoContent, HttpStatusCode.NoContent), (deletedChild.StatusCode, deletedParent.StatusCode));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Items_AreRolledUp_AndTraced()
    {
        var world = await factory.SeedPurchasesWorldAsync("MfgAnalysis");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var raw = (await Create(client, Items, ItemBody("RM", "raw_material", 4m))).Id();
        var phantom = (await Create(client, Items, ItemBody("PH", "phantom", 0m))).Id();
        var good = (await Create(client, Items, ItemBody("FG", "finished_good", 0m))).Id();
        var center = (await Create(client, Centers, CenterBody("WC-1"))).Id();
        await Release(client, phantom, raw, 3);
        await Release(client, good, phantom, 1);
        await Create(client, Routings, Body(good, null, new { operation_code = "A", name = "A", work_center_id = center, setup_time_minutes = 30, run_time_minutes_per_unit = 6 }));

        using var rolled = await client.PostAsJsonAsync($"{Items}/{good}/cost-rollup?date=2026-06-01", new { });
        using var badDate = await client.PostAsJsonAsync($"{Items}/{good}/cost-rollup?date=x", new { });
        using var whereUsed = await client.GetAtAsync($"{Items}/{raw}/where-used");
        using var implosion = await client.GetAtAsync($"{Items}/{raw}/implosion?date=2026-06-01");
        using var missing = await client.GetAtAsync($"{Items}/{Guid.NewGuid()}/implosion");
        using var version = await client.PostAsJsonAsync("/api/v1/manufacturing/costing/rollup-versions", new { code = "R1", name = "R1", fiscal_year = 2026, effective_from = "2026-06-01", valuation_standard = "swiss_co_fer17", item_ids = new[] { good } });

        // Material 3 x 4 = 12; labor 36 min at 60 = 36; overhead 36 min at 30 = 18.
        var cost = (await rolled.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(66m, cost.GetProperty("total").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(1, (await whereUsed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var tree = (await implosion.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, tree.GetProperty("parents").GetArrayLength());
        Assert.Equal(3m, tree.GetProperty("top_level")[0].GetProperty("cumulative_coefficient").GetDecimal());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Created, version.StatusCode);
    }

    private static object ItemBody(string code, string type, decimal cost) => new
    {
        item_code = code,
        name = "Item " + code,
        item_type = type,
        standard_cost = cost,
    };

    private static object CenterBody(string code) => new
    {
        work_center_code = code,
        name = "Center " + code,
        hourly_cost_rate = 60,
        hourly_overhead_rate = 30,
        hourly_setup_cost_rate = 90,
        hourly_machine_run_cost_rate = 120,
    };

    private static object Operation(string center, int sequence) => new { sequence, operation_code = "OP", name = "Op", work_center_id = center };

    private static object Body(string item, string? bom, params object[] operations) => new { mfg_item_id = item, bom_id = bom, name = "Routing", operations };

    private static async Task Release(HttpClient client, string item, string component, decimal quantity)
    {
        var bom = (await Create(client, Boms, new { mfg_item_id = item, name = "Bill", effective_from = "2026-01-01", components = new[] { new { component_item_id = component, quantity_per = quantity } } })).Id();
        using var released = await client.PostAsJsonAsync($"{Boms}/{bom}/activate", new { });
        Assert.Equal(HttpStatusCode.OK, released.StatusCode);
    }

    private static async Task<JsonElement> Create(HttpClient client, string url, object body)
    {
        using var response = await client.PostAsJsonAsync(url, body);
        Assert.True(response.StatusCode == HttpStatusCode.Created, await response.Content.ReadAsStringAsync());
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
