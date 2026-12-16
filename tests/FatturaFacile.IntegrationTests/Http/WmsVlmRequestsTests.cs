// <copyright file="WmsVlmRequestsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The requests to the vertical lifts: sending a request, the failures of the gateway kept on the request, polling, cancelling,
/// retrying and listing.
/// </summary>
/// <param name="factory">The API host with the scripted lift gateway.</param>
public sealed class WmsVlmRequestsTests(VlmFactory factory) : IClassFixture<VlmFactory>
{
    private const string Devices = "/api/v1/wms/vlm/devices";
    private const string Requests = "/api/v1/wms/vlm/requests";

    [Fact]
    public async Task Submit_SendsTheRequestToTheGateway_AndCopiesTheGoods()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmSubmit");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var item = await factory.AddStockItemAsync(world.Tenant, "SKU-VLM");
        var lot = await factory.AddEmptyLotAsync(world.Tenant, item, "LOT-9");
        var lift = await WmsVlmDevicesTests.CreateAsync(client, warehouse, "SUB-1");

        using var picked = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = "pick", tray_code = "T-07", bay = 2, position_code = "P3", stock_item_id = item, lot_id = lot, quantity = 4.5 });
        using var counted = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = "inventory", tray_code = "T-08" });

        Assert.Equal(HttpStatusCode.Created, picked.StatusCode);
        var data = await picked.ReportDataAsync();
        Assert.Equal(("dispatched", "pick", "T-07", 2, "P3", 4.5m, 1), (data.GetProperty("status").GetString(), data.GetProperty("request_type").GetString(), data.GetProperty("tray_code").GetString(), data.GetProperty("bay").GetInt32(), data.GetProperty("position_code").GetString(), data.GetProperty("quantity").GetDecimal(), data.GetProperty("attempts").GetInt32()));
        Assert.StartsWith("EXT-", data.GetProperty("external_reference").GetString(), StringComparison.Ordinal);
        Assert.Equal(("SKU-VLM", "SUB-1", "modula"), (data.GetProperty("stock_item").GetProperty("sku").GetString(), data.GetProperty("device").GetProperty("code").GetString(), data.GetProperty("device").GetProperty("vendor").GetString()));
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("dispatched_at").ValueKind);
        var call = factory.Gateway.Calls.First(c => string.Equals(c.TrayCode, "T-07", StringComparison.Ordinal));
        Assert.Equal(("pick", 2, 4.5m, "queued"), (call.RequestType, call.Bay, call.Quantity, call.Status));
        Assert.Contains("SKU-VLM", call.PayloadJson, StringComparison.Ordinal);
        Assert.Contains("LOT-9", call.PayloadJson, StringComparison.Ordinal);
        Assert.Equal($"/api/v1/wms/vlm/callbacks/{lift.Id}", call.CallbackUrl);
        Assert.Equal(("https://lift.example.test", null), (call.Target.EndpointUrl, call.Target.AuthToken));
        var plain = (await counted.ReportDataAsync()).Clone();
        Assert.Equal((1, JsonValueKind.Null), (plain.GetProperty("bay").GetInt32(), plain.GetProperty("quantity").ValueKind));
        using var shown = await client.GetAtAsync($"{Devices}/{lift.Id}");
        Assert.Equal("busy", (await shown.ReportDataAsync()).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Submit_PassesTheGatewayTokenInClearToTheTransportOnly()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmToken");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        using var stored = await client.PostAsJsonAsync(Devices, new { warehouse_id = warehouse, code = "TOK-1", name = "Tok", vendor = "kardex", endpoint_url = "https://lift.example.test", auth_token = "gateway-token", settings = new { dispatch_path = "/x" } });
        var id = (await stored.ReportDataAsync()).GetProperty("id").GetGuid();

        using var sent = await client.PostAsJsonAsync($"{Devices}/{id}/requests", new { request_type = "inventory", tray_code = "T-1" });

        Assert.Equal(HttpStatusCode.Created, sent.StatusCode);
        var call = Assert.Single(factory.Gateway.Calls);
        Assert.Equal(("gateway-token", "kardex"), (call.Target.AuthToken, call.Target.Vendor));
        Assert.Contains("/x", call.Target.SettingsJson, StringComparison.Ordinal);
        Assert.DoesNotContain("gateway-token", await sent.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Submit_RefusesMissingInvalidAndForeignValues_AndASwitchedOffLift()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmSubmitInvalid");
        var other = await factory.SeedInvoicingWorldAsync("VlmSubmitInvalidOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var foreignItem = await factory.AddStockItemAsync(other.Tenant, "FOREIGN");
        var item = await factory.AddStockItemAsync(world.Tenant, "OWN");
        var lift = await WmsVlmDevicesTests.CreateAsync(client, warehouse, "INV-1");
        var off = await WmsVlmDevicesTests.CreateAsync(client, warehouse, "INV-2", active: false);

        using var empty = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { });
        using var invalid = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = "teleport", tray_code = new string('t', 61), bay = 100, position_code = new string('p', 61), quantity = 0 });
        using var lowBay = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = "inventory", tray_code = "T", bay = 0, quantity = -1 });
        using var typed = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = 1, tray_code = true, bay = "x", position_code = 5, stock_item_id = "nope", lot_id = "nope", quantity = "many" });
        using var unknown = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = "inventory", tray_code = "T", stock_item_id = Guid.NewGuid(), lot_id = Guid.NewGuid(), quantity = 1 });
        using var foreign = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = "inventory", tray_code = "T", stock_item_id = foreignItem, quantity = 1 });
        using var needsQuantity = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = "inventory", tray_code = "T", stock_item_id = item });
        using var putAway = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = "put_away", tray_code = "T" });
        using var inactive = await client.PostAsJsonAsync($"{Devices}/{off.Id}/requests", new { request_type = "inventory", tray_code = "T" });
        using var missing = await client.PostAsJsonAsync($"{Devices}/{Guid.NewGuid()}/requests", new { request_type = "inventory", tray_code = "T" });

        (await empty.ReadJsonAsync()).AssertErrors("request_type", "tray_code");
        (await invalid.ReadJsonAsync()).AssertErrors("request_type", "tray_code", "bay", "position_code", "quantity");
        (await lowBay.ReadJsonAsync()).AssertErrors("bay", "quantity");
        (await typed.ReadJsonAsync()).AssertErrors("request_type", "tray_code", "bay", "position_code", "stock_item_id", "lot_id", "quantity");
        (await unknown.ReadJsonAsync()).AssertErrors("stock_item_id", "lot_id");
        (await foreign.ReadJsonAsync()).AssertErrors("stock_item_id");
        (await needsQuantity.ReadJsonAsync()).AssertErrors("quantity");
        (await putAway.ReadJsonAsync()).AssertErrors("quantity");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inactive.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Empty(factory.Gateway.Calls);
    }

    [Fact]
    public async Task Submit_KeepsAGatewayFailureOnTheRequest_AndRetryResendsIt()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmFailures");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var lift = await WmsVlmDevicesTests.CreateAsync(client, warehouse, "FAIL-1");

        factory.Gateway.Dispatch = "fail";
        using var unreachable = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = "inventory", tray_code = "T-1" });
        using var afterFailure = await client.GetAtAsync($"{Devices}/{lift.Id}");
        factory.Gateway.Dispatch = "refuse";
        using var refused = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = "inventory", tray_code = "T-2" });
        var failedId = (await unreachable.ReportDataAsync()).GetProperty("id").GetString();
        factory.Gateway.Dispatch = "accept";
        using var retried = await client.PostAsync(new Uri($"{Requests}/{failedId}/retry", UriKind.Relative), content: null);
        using var retriedAgain = await client.PostAsync(new Uri($"{Requests}/{failedId}/retry", UriKind.Relative), content: null);
        using var missing = await client.PostAsync(new Uri($"{Requests}/{Guid.NewGuid()}/retry", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.Created, unreachable.StatusCode);
        var failed = await unreachable.ReportDataAsync();
        Assert.Equal(("failed", "Gateway unreachable.", 1), (failed.GetProperty("status").GetString(), failed.GetProperty("error_message").GetString(), failed.GetProperty("attempts").GetInt32()));
        Assert.NotEqual(JsonValueKind.Null, failed.GetProperty("completed_at").ValueKind);
        var device = await afterFailure.ReportDataAsync();
        Assert.Equal(("error", "Gateway unreachable."), (device.GetProperty("status").GetString(), device.GetProperty("last_error").GetString()));
        var refusal = await refused.ReportDataAsync();
        Assert.Equal(("failed", "Tray is locked."), (refusal.GetProperty("status").GetString(), refusal.GetProperty("error_message").GetString()));
        var again = await retried.ReportDataAsync();
        Assert.Equal(("dispatched", 2, JsonValueKind.Null, JsonValueKind.Null), (again.GetProperty("status").GetString(), again.GetProperty("attempts").GetInt32(), again.GetProperty("error_message").ValueKind, again.GetProperty("completed_at").ValueKind));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, retriedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Poll_AppliesTheStateOfTheGateway_AndLeavesClosedRequestsAlone()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmPoll");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var lift = await WmsVlmDevicesTests.CreateAsync(client, warehouse, "POLL-1");
        var running = await SendAsync(client, lift.Id, "T-1");
        var finishing = await SendAsync(client, lift.Id, "T-2");
        var breaking = await SendAsync(client, lift.Id, "T-3");
        var unsent = await SendFailedAsync(client, lift.Id, "T-4");

        factory.Gateway.Status = "in_progress";
        using var inProgress = await PostAsync(client, $"{Requests}/{running}/poll");
        factory.Gateway.Status = "completed";
        factory.Gateway.StatusQuantity = 3;
        using var completed = await PostAsync(client, $"{Requests}/{finishing}/poll");
        using var completedAgain = await PostAsync(client, $"{Requests}/{finishing}/poll");
        factory.Gateway.Status = "failed";
        factory.Gateway.StatusError = "Motor stalled";
        using var failed = await PostAsync(client, $"{Requests}/{breaking}/poll");
        using var neverSent = await PostAsync(client, $"{Requests}/{unsent}/poll");
        factory.Gateway.FailStatus = true;
        using var unreachable = await PostAsync(client, $"{Requests}/{running}/poll");
        using var afterwards = await client.GetAtAsync($"{Devices}/{lift.Id}");
        using var missing = await PostAsync(client, $"{Requests}/{Guid.NewGuid()}/poll");

        Assert.Equal("in_progress", (await inProgress.ReportDataAsync()).GetProperty("status").GetString());
        var done = await completed.ReportDataAsync();
        Assert.Equal(("completed", 3m), (done.GetProperty("status").GetString(), done.GetProperty("quantity_confirmed").GetDecimal()));
        Assert.Equal("completed", (await completedAgain.ReportDataAsync()).GetProperty("status").GetString());
        var broken = await failed.ReportDataAsync();
        Assert.Equal(("failed", "Motor stalled"), (broken.GetProperty("status").GetString(), broken.GetProperty("error_message").GetString()));
        Assert.Equal("failed", (await neverSent.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unreachable.StatusCode);
        var device = await afterwards.ReportDataAsync();
        Assert.Equal(("error", "Status unreachable."), (device.GetProperty("status").GetString(), device.GetProperty("last_error").GetString()));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Cancel_WithdrawsTheRequestAtTheGateway_AndClosesIt()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmCancel");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var lift = await WmsVlmDevicesTests.CreateAsync(client, warehouse, "CAN-1");
        var open = await SendAsync(client, lift.Id, "T-1");
        var refused = await SendAsync(client, lift.Id, "T-2");
        var unreachable = await SendAsync(client, lift.Id, "T-3");
        var unsent = await SendFailedAsync(client, lift.Id, "T-4");

        factory.Gateway.Withdraws = false;
        using var refusedByGateway = await PostAsync(client, $"{Requests}/{refused}/cancel");
        factory.Gateway.FailCancel = true;
        using var unreachableGateway = await PostAsync(client, $"{Requests}/{unreachable}/cancel");
        factory.Gateway.Reset();
        using var cancelled = await PostAsync(client, $"{Requests}/{open}/cancel");
        using var closed = await PostAsync(client, $"{Requests}/{open}/cancel");
        using var neverSent = await PostAsync(client, $"{Requests}/{unsent}/cancel");
        using var missing = await PostAsync(client, $"{Requests}/{Guid.NewGuid()}/cancel");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refusedByGateway.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unreachableGateway.StatusCode);
        var data = await cancelled.ReportDataAsync();
        Assert.Equal("cancelled", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("completed_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, neverSent.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Index_FiltersAndShowReadsARequest()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmRequestIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var first = await WmsVlmDevicesTests.CreateAsync(client, warehouse, "IDX-1");
        var second = await WmsVlmDevicesTests.CreateAsync(client, warehouse, "IDX-2");
        var a = await SendAsync(client, first.Id, "TRAY-A");
        _ = await SendAsync(client, second.Id, "TRAY-B");
        factory.Gateway.Dispatch = "fail";
        _ = await SendAsync(client, second.Id, "TRAY-C", expected: HttpStatusCode.Created);

        Assert.Equal(["TRAY-C", "TRAY-B", "TRAY-A"], await TraysAsync(client, string.Empty));
        Assert.Equal(["TRAY-A"], await TraysAsync(client, "?vlm_device_id=" + first.Id));
        Assert.Equal(["TRAY-C"], await TraysAsync(client, "?status=failed"));
        Assert.Equal(["TRAY-C", "TRAY-B", "TRAY-A"], await TraysAsync(client, "?request_type=inventory"));
        Assert.Empty(await TraysAsync(client, "?request_type=pick"));
        Assert.Empty(await TraysAsync(client, "?picking_task_id=" + Guid.NewGuid()));
        Assert.Equal(["TRAY-A", "TRAY-B", "TRAY-C"], await TraysAsync(client, "?sort_by=tray_code&sort_dir=asc"));
        using var values = await client.GetAtAsync(Requests + "?grid_values=status");
        using var invalid = await client.GetAtAsync(Requests + "?vlm_device_id=x&status=gone&request_type=teleport&picking_task_id=x");
        using var shown = await client.GetAtAsync($"{Requests}/{a}");
        using var missing = await client.GetAtAsync($"{Requests}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("vlm_device_id", "status", "request_type", "picking_task_id");
        Assert.Equal("TRAY-A", (await shown.ReportDataAsync()).GetProperty("tray_code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    private static async Task<HttpResponseMessage> PostAsync(HttpClient client, string path) =>
        await client.PostAsync(new Uri(path, UriKind.Relative), content: null);

    private static async Task<string?> SendAsync(HttpClient client, Guid lift, string tray, HttpStatusCode expected = HttpStatusCode.Created)
    {
        using var sent = await client.PostAsJsonAsync($"{Devices}/{lift}/requests", new { request_type = "inventory", tray_code = tray });
        Assert.Equal(expected, sent.StatusCode);
        return (await sent.ReportDataAsync()).GetProperty("id").GetString();
    }

    private static async Task<List<string?>> TraysAsync(HttpClient client, string query)
    {
        using var listed = await client.GetAtAsync(Requests + query);
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        return [.. (await listed.ReportDataAsync()).EnumerateArray().Select(r => r.GetProperty("tray_code").GetString())];
    }

    private async Task<string?> SendFailedAsync(HttpClient client, Guid lift, string tray)
    {
        var before = factory.Gateway.Dispatch;
        factory.Gateway.Dispatch = "fail";
        var id = await SendAsync(client, lift, tray);
        factory.Gateway.Dispatch = before;
        return id;
    }
}
