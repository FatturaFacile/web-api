// <copyright file="CmmsWorkOrderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The work orders of the CMMS module over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CmmsWorkOrderTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/cmms";
    private const string Orders = Root + "/work-orders";

    /// <summary>A breakdown is worked on, waits for parts, consumes them, is completed, reopened and closed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Breakdown_RunsThroughItsLifecycle()
    {
        var world = await factory.SeedInventoryWorldAsync("CmmsBreakdown");
        var product = await factory.AddProductAsync(world.Tenant, "CMMS-SEAL", "Seal");
        var warehouse = await factory.AddStockAsync(world.Tenant, product, 5m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var asset = await client.CreateAsync($"{Root}/assets", new { asset_level = "machine", code = "WO-1", name = "Press" });

        using var denied = await reader.PostAsJsonAsync($"{Orders}/breakdown", new { asset_id = asset.Id(), title = "Leak" });
        using var invalid = await client.PostAsJsonAsync($"{Orders}/breakdown", new { priority = "x", failed_at = DateTime.UtcNow.AddDays(1) });
        var created = await client.SendForDataAsync($"{Orders}/breakdown", new { asset_id = asset.Id(), title = "Leak", symptom = "Oil" }, HttpStatusCode.Created);
        var item = $"{Orders}/{created.Id()}";

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("corrective", created.GetProperty("type").GetString());
        Assert.Equal("open", created.GetProperty("status").GetString());
        Assert.Equal("high", created.GetProperty("priority").GetString());

        using var wrongMove = await client.PostAsJsonAsync($"{item}/transition", new { to = "closed" });
        using var deleted = await client.DeleteAsync(new Uri($"{item}", UriKind.Relative));
        using var noTimer = await client.PostAsJsonAsync($"{item}/timer/stop", new { });
        var started = await client.SendForDataAsync($"{item}/timer/start", new { }, HttpStatusCode.OK);
        using var again = await client.PostAsJsonAsync($"{item}/timer/start", new { });
        _ = await client.SendForDataAsync($"{item}/timer/stop", new { }, HttpStatusCode.OK);
        var booked = await client.SendForDataAsync(
            $"{item}/time-logs",
            new { started_at = "2026-01-01T08:00:00Z", ended_at = "2026-01-01T09:00:00Z", notes = "Repair" },
            HttpStatusCode.Created);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongMove.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noTimer.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("in_progress", started.GetProperty("status").GetString());
        Assert.Equal(61, booked.GetProperty("labor_minutes").GetInt32());

        var planned = await client.SendForDataAsync($"{item}/parts", new { product_id = product, warehouse_id = warehouse, quantity = 1 }, HttpStatusCode.Created);
        var added = await client.SendForDataAsync($"{item}/parts", new { product_id = product, warehouse_id = warehouse, quantity = 1 }, HttpStatusCode.Created);
        var part = $"{item}/parts/{planned.GetProperty("parts")[0].Id()}/consume";
        _ = await client.SendForDataAsync($"{item}/transition", new { to = "waiting_parts", notes = "Seal" }, HttpStatusCode.OK);
        var consumed = await client.SendForDataAsync(part, new { }, HttpStatusCode.OK);
        using var nothingLeft = await client.PostAsJsonAsync(part, new { });
        using var tooMuch = await client.PostAsJsonAsync(part, new { quantity = 100 });
        using var unknownPart = await client.PostAsJsonAsync($"{item}/parts/{Guid.NewGuid()}/consume", new { });

        Assert.Equal(2m, added.GetProperty("parts")[0].GetProperty("quantity_planned").GetDecimal());
        Assert.Equal(2m, consumed.GetProperty("parts")[0].GetProperty("quantity_consumed").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothingLeft.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownPart.StatusCode);

        _ = await client.SendForDataAsync($"{item}/transition", new { to = "in_progress" }, HttpStatusCode.OK);
        using var early = await client.PostAsJsonAsync($"{item}/transition", new { to = "completed", restored_at = "2000-01-01T00:00:00Z" });
        var completed = await client.SendForDataAsync($"{item}/transition", new { to = "completed", root_cause = "Wear", resolution_notes = "Seal replaced" }, HttpStatusCode.OK);
        using var locked = await client.PutAsJsonAsync(item, new { title = "Late" });
        var reopened = await client.SendForDataAsync($"{item}/transition", new { to = "in_progress" }, HttpStatusCode.OK);
        _ = await client.SendForDataAsync($"{item}/transition", new { to = "completed" }, HttpStatusCode.OK);
        var closed = await client.SendForDataAsync($"{item}/transition", new { to = "closed" }, HttpStatusCode.OK);
        var listed = await reader.ReadDataAsync($"{Orders}?status=closed&type=corrective&priority=high&asset_id={asset.Id()}&search=leak&from=2000-01-01&to=2100-01-01");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal("completed", completed.GetProperty("status").GetString());
        Assert.Equal("Wear", completed.GetProperty("root_cause").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.Equal(JsonValueKind.Null, reopened.GetProperty("completed_at").ValueKind);
        Assert.Equal("closed", closed.GetProperty("status").GetString());
        Assert.Equal(created.Id(), Assert.Single(listed.EnumerateArray()).Id());
    }

    /// <summary>A draft is changed, assigned and deleted; the checklist of a plan order gates its completion.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DraftsAreManaged_AndChecklistsGateCompletion()
    {
        var world = await factory.SeedInventoryWorldAsync("CmmsOrders");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var asset = await client.CreateAsync($"{Root}/assets", new { asset_level = "machine", code = "WO-2", name = "Lathe" });

        using var invalid = await client.PostAsJsonAsync(Orders, new { type = "x", status = "completed", technician_id = Guid.NewGuid() });
        var draft = await client.CreateAsync(Orders, new { asset_id = asset.Id(), title = "Inspect", status = "draft", type = "preventive" });
        var item = $"{Orders}/{draft.Id()}";
        using var prohibited = await client.PutAsJsonAsync(item, new { asset_id = asset.Id(), type = "corrective", status = "open" });
        var due = DateTime.UtcNow.AddDays(-2).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        using var changed = await client.PutAsJsonAsync(item, new { title = "Inspect lathe", due_date = due, priority = "emergency" });
        var drafts = await client.ReadDataAsync($"{Orders}?status=draft&overdue=1");
        _ = await client.SendForDataAsync($"{item}/transition", new { to = "open" }, HttpStatusCode.OK);
        var assigned = await client.SendForDataAsync($"{item}/assign", new { scheduled_for = "2027-01-01T08:00:00Z" }, HttpStatusCode.OK);
        var second = await client.CreateAsync(Orders, new { asset_id = asset.Id(), title = "Drop", status = "draft" });
        using var removed = await client.DeleteAsync(new Uri($"{Orders}/{second.Id()}", UriKind.Relative));
        using var missing = await client.GetAtAsync($"{Orders}/{second.Id()}");
        var cancelled = await client.SendForDataAsync($"{item}/transition", new { to = "cancelled" }, HttpStatusCode.OK);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, prohibited.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(draft.Id(), Assert.Single(drafts.EnumerateArray()).Id());
        Assert.Equal("scheduled", assigned.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("cancelled", cancelled.GetProperty("status").GetString());

        var plan = await client.CreateAsync($"{Root}/plans", new
        {
            code = "WO-PLAN",
            name = "Weekly check",
            asset_id = asset.Id(),
            trigger_type = "time",
            time_interval = 1,
            time_unit = "weeks",
            tasks = new object[]
            {
                new { title = "Pressure", task_type = "measurement", min_value = 1, max_value = 9 },
                new { title = "Guard", task_type = "boolean" },
                new { title = "Remark", task_type = "text" },
            },
        });
        var generated = await client.SendForDataAsync($"{Root}/plans/{plan.Id()}/generate", new { }, HttpStatusCode.Created);
        var order = $"{Orders}/{generated.Id()}";
        _ = await client.SendForDataAsync($"{order}/transition", new { to = "in_progress" }, HttpStatusCode.OK);
        using var unchecked1 = await client.PostAsJsonAsync($"{order}/transition", new { to = "completed" });
        var sheet = await client.ReadDataAsync(order);
        var tasks = sheet.GetProperty("tasks").EnumerateArray().ToList();
        using var noValue = await client.PostAsJsonAsync($"{order}/tasks/{tasks[0].Id()}/result", new { });
        using var noTick = await client.PostAsJsonAsync($"{order}/tasks/{tasks[1].Id()}/result", new { });
        using var noText = await client.PostAsJsonAsync($"{order}/tasks/{tasks[2].Id()}/result", new { result_text = " " });
        using var unknownTask = await client.PostAsJsonAsync($"{order}/tasks/{Guid.NewGuid()}/result", new { });
        var measured = await client.SendForDataAsync($"{order}/tasks/{tasks[0].Id()}/result", new { result_value = 12 }, HttpStatusCode.OK);
        _ = await client.SendForDataAsync($"{order}/tasks/{tasks[1].Id()}/result", new { result_boolean = true }, HttpStatusCode.OK);
        _ = await client.SendForDataAsync($"{order}/tasks/{tasks[2].Id()}/result", new { result_text = "Fine", notes = "ok" }, HttpStatusCode.OK);
        var done = await client.SendForDataAsync($"{order}/transition", new { to = "completed" }, HttpStatusCode.OK);
        var rescheduled = await client.ReadDataAsync($"{Root}/plans/{plan.Id()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unchecked1.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noValue.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noTick.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noText.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownTask.StatusCode);
        Assert.False(measured.GetProperty("tasks")[0].GetProperty("is_ok").GetBoolean());
        Assert.Equal("completed", done.GetProperty("status").GetString());
        Assert.Equal(
            DateTime.UtcNow.AddDays(7).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            rescheduled.GetProperty("next_due_date").GetString());
    }
}
