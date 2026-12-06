// <copyright file="ProcurementFulfilmentRemindersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementFulfilmentTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementFulfilmentRemindersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string RunPath = "/api/v1/procurement/purchase-orders/reminders/run";

    [Fact]
    public async Task Remind_OfAnOverdueOrder_RecordsAManualReminder()
    {
        var world = await factory.SeedProcurementWorldAsync("FulRemind");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: -10);
        var lineId = Assert.Single(await factory.LineIdsAsync(order));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(OrderPath(order, "reminders"), new { }, HttpStatusCode.Created);

        Assert.Equal((1, "email", "manual", order.ToString()), (data.GetProperty("level").GetInt32(), data.GetProperty("channel").GetString(), data.GetProperty("trigger").GetString(), data.GetProperty("purchase_order_id").GetString()));
        Assert.InRange(data.GetProperty("days_overdue").GetInt32(), 9, 11);
        Assert.Equal([lineId.ToString()], data.GetProperty("overdue_line_ids").EnumerateArray().Select(id => id.GetString()));
        Assert.StartsWith("REM-PO-SEED-", data.GetProperty("message_reference").GetString(), StringComparison.Ordinal);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("sent_by").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("sent_at").ValueKind);
        Assert.Equal(1, (await factory.OrderFulfilmentStateAsync(order)).ReminderCount);
    }

    [Theory]
    [InlineData("edi", "edi")]
    [InlineData("pdf", "email")]
    [InlineData("peppol", "peppol")]
    public async Task Remind_UsesTheDispatchChannelOfTheOrderExceptPdf(string dispatchChannel, string expected)
    {
        var world = await factory.SeedProcurementWorldAsync("FulRemindChannel");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: -10);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.PostForDataAsync(OrderPath(order, "dispatch"), new { channel = dispatchChannel, recipient = "R-1" }, HttpStatusCode.Created);

        var data = await http.PostForDataAsync(OrderPath(order, "reminders"), new { }, HttpStatusCode.Created);

        Assert.Equal(expected, data.GetProperty("channel").GetString());
    }

    [Theory]
    [InlineData("confirmed")]
    [InlineData("partially_received")]
    public async Task Remind_IsAllowedForConfirmedAndPartiallyReceivedOrders(string status)
    {
        var world = await factory.SeedProcurementWorldAsync("FulRemindStatus");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, string.Equals(status, "confirmed", StringComparison.Ordinal) ? status : PurchaseOrderStatus.Sent, expectedOffset: -4);
        if (string.Equals(status, "partially_received", StringComparison.Ordinal))
        {
            await factory.ForceAsync<PurchaseOrder>(order, nameof(PurchaseOrder.Status), status);
        }

        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        _ = await http.PostForDataAsync(OrderPath(order, "reminders"), new { }, HttpStatusCode.Created);

        Assert.Equal(status, (await factory.OrderStateAsync(order)).Status);
    }

    [Theory]
    [InlineData("draft")]
    [InlineData("approved")]
    [InlineData("closed")]
    [InlineData("cancelled")]
    public async Task Remind_IsForbiddenForStatusesThatAreNotWithTheSupplier(string status)
    {
        var world = await factory.SeedProcurementWorldAsync("FulRemindBad");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, status, expectedOffset: -10);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrderPath(order, "reminders"), new { });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(0, (await factory.OrderFulfilmentStateAsync(order)).ReminderCount);
    }

    [Fact]
    public async Task Remind_WithoutOverdueOpenLinesIsRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("FulRemindNone");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var notLate = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: 5);
        var closedLines = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: -5);
        await factory.ForceAsync<PurchaseOrderLine>(Assert.Single(await factory.LineIdsAsync(closedLines)), nameof(PurchaseOrderLine.IsClosed), value: true);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await http.PostAsJsonAsync(OrderPath(notLate, "reminders"), new { });
        using var second = await http.PostAsJsonAsync(OrderPath(closedLines, "reminders"), new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.Equal(["status"], await first.ErrorKeysAsync());
        Assert.Equal(["status"], await second.ErrorKeysAsync());
    }

    [Fact]
    public async Task Remind_OfAnUnknownOrderIsRejectedWith404()
    {
        var world = await factory.SeedProcurementWorldAsync("FulRemind404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrderPath(Guid.NewGuid(), "reminders"), new { });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    /// <summary>The list of reminders of an order is a plain unpaged list: it takes no grid parameters.</summary>
    /// <returns>A task that completes when the checks are done.</returns>
    [Fact]
    public async Task Reminders_ListsTheRemindersLatestFirst()
    {
        var world = await factory.SeedProcurementWorldAsync("FulRemindList");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: -10);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.PostForDataAsync(OrderPath(order, "reminders"), new { }, HttpStatusCode.Created);
        _ = await http.PostForDataAsync(OrderPath(order, "reminders"), new { }, HttpStatusCode.Created);
        _ = await http.PostForDataAsync(OrderPath(order, "reminders"), new { }, HttpStatusCode.Created);

        var rows = await http.ReadDataAsync(OrderPath(order, "reminders"));

        Assert.Equal([3, 2, 1], rows.EnumerateArray().Select(row => row.GetProperty("level").GetInt32()));
        Assert.Equal(3, (await factory.OrderFulfilmentStateAsync(order)).ReminderCount);
    }

    [Fact]
    public async Task Reminders_IsEmptyWithoutRemindersAndMissingOrdersAre404()
    {
        var world = await factory.SeedProcurementWorldAsync("FulRemindEmpty");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var rows = await http.ReadDataAsync(OrderPath(order, "reminders"));
        using var missing = await http.GetAtAsync(OrderPath(Guid.NewGuid(), "reminders"));

        Assert.Equal(JsonValueKind.Array, rows.ValueKind);
        Assert.Equal(0, rows.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Remind_WithAnIdempotencyKey_RunsOnlyOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("FulRemindIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: -10);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "remind-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(OrderPath(order, "reminders"), new { }, key);
        using var replay = await http.PostIdempotentAsync(OrderPath(order, "reminders"), new { }, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, (await factory.OrderFulfilmentStateAsync(order)).ReminderCount);
    }

    [Fact]
    public async Task Run_SendsAnAutomaticReminderForEveryDueOverdueOrder()
    {
        var world = await factory.SeedProcurementWorldAsync("FulRun");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var first = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: -10);
        var second = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Confirmed, expectedOffset: -3);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(RunPath, new { }, HttpStatusCode.OK);
        var again = await http.PostForDataAsync(RunPath, new { }, HttpStatusCode.OK);
        var reminders = await http.ReadDataAsync(OrderPath(first, "reminders"));

        Assert.Equal(2, data.GetProperty("sent").GetInt32());
        Assert.Equal(0, again.GetProperty("sent").GetInt32());
        var reminder = Assert.Single(reminders.EnumerateArray());
        Assert.Equal(("auto", 1), (reminder.GetProperty("trigger").GetString(), reminder.GetProperty("level").GetInt32()));
        Assert.Equal(JsonValueKind.Null, reminder.GetProperty("sent_by").ValueKind);
        Assert.Equal((1, 1), ((await factory.OrderFulfilmentStateAsync(first)).ReminderCount, (await factory.OrderFulfilmentStateAsync(second)).ReminderCount));
    }

    [Fact]
    public async Task Run_SkipsOrdersThatAreNotLateNotOpenOrAtTheAutomaticLevelCap()
    {
        var world = await factory.SeedProcurementWorldAsync("FulRunSkip");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        _ = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: 5);
        _ = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved, expectedOffset: -5);
        _ = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Draft, expectedOffset: -5);
        var capped = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: -5);
        await factory.ForceAsync<PurchaseOrder>(capped, nameof(PurchaseOrder.ReminderCount), 3);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(RunPath, new { }, HttpStatusCode.OK);

        Assert.Equal(0, data.GetProperty("sent").GetInt32());
        Assert.Equal(3, (await factory.OrderFulfilmentStateAsync(capped)).ReminderCount);
    }

    [Fact]
    public async Task Run_WaitsSevenDaysBetweenTwoReminders()
    {
        var world = await factory.SeedProcurementWorldAsync("FulRunInterval");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var recent = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: -20);
        var old = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: -20);
        await factory.ForceAsync<PurchaseOrder>(recent, nameof(PurchaseOrder.ReminderCount), 1);
        await factory.ForceAsync<PurchaseOrder>(recent, nameof(PurchaseOrder.LastReminderAt), DateTime.UtcNow.AddDays(-3));
        await factory.ForceAsync<PurchaseOrder>(old, nameof(PurchaseOrder.ReminderCount), 1);
        await factory.ForceAsync<PurchaseOrder>(old, nameof(PurchaseOrder.LastReminderAt), DateTime.UtcNow.AddDays(-9));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(RunPath, new { }, HttpStatusCode.OK);
        var rows = await http.ReadDataAsync(OrderPath(old, "reminders"));

        Assert.Equal(1, data.GetProperty("sent").GetInt32());
        Assert.Equal((1, 2), ((await factory.OrderFulfilmentStateAsync(recent)).ReminderCount, (await factory.OrderFulfilmentStateAsync(old)).ReminderCount));
        Assert.Equal(2, Assert.Single(rows.EnumerateArray()).GetProperty("level").GetInt32());
    }

    [Fact]
    public async Task Run_IsZeroWithoutOrdersAndHonoursAnIdempotencyKey()
    {
        var world = await factory.SeedProcurementWorldAsync("FulRunIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var empty = await http.PostForDataAsync(RunPath, new { }, HttpStatusCode.OK);
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: -10);
        var key = "run-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(RunPath, new { }, key);
        using var replay = await http.PostIdempotentAsync(RunPath, new { }, key);
        var replayed = (await replay.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(0, empty.GetProperty("sent").GetInt32());
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(1, replayed.GetProperty("sent").GetInt32());
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, (await factory.OrderFulfilmentStateAsync(order)).ReminderCount);
    }
}
