// <copyright file="WmsVlmCallbackTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Wms.Vlm;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The anonymous callback of the lift gateways: the signature is the credential, a closed request never changes and a bad payload is
/// refused.
/// </summary>
/// <param name="factory">The API host with the scripted lift gateway.</param>
public sealed class WmsVlmCallbackTests(VlmFactory factory) : IClassFixture<VlmFactory>
{
    private const string Devices = "/api/v1/wms/vlm/devices";

    [Fact]
    public async Task Callback_AppliesTheStatusesOfTheGateway_AndKeepsClosedRequestsFinal()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmCallback");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var lift = await WmsVlmDevicesTests.CreateAsync(client, warehouse, "CB-1");
        var progress = await SubmitAsync(client, lift.Id, "T-1");
        var done = await SubmitAsync(client, lift.Id, "T-2");
        var broken = await SubmitAsync(client, lift.Id, "T-3");
        var silent = await SubmitAsync(client, lift.Id, "T-4");
        var cancelled = await SubmitAsync(client, lift.Id, "T-5");

        using var started = await CallbackAsync(anonymous, lift.Id, lift.Secret, new { correlation_id = progress, status = "in_progress" });
        using var completed = await CallbackAsync(anonymous, lift.Id, lift.Secret, new { correlation_id = done, status = "completed", quantity = 2.5 });
        using var completedAgain = await CallbackAsync(anonymous, lift.Id, lift.Secret, new { correlation_id = done, status = "failed", error = "late" });
        using var failed = await CallbackAsync(anonymous, lift.Id, lift.Secret, new { correlation_id = broken, status = "failed", error = "Tray stuck" });
        using var failedWithoutReason = await CallbackAsync(anonymous, lift.Id, lift.Secret, new { correlation_id = silent, status = "failed" });
        using var withdrawn = await CallbackAsync(anonymous, lift.Id, lift.Secret, new { correlation_id = cancelled, status = "cancelled" });
        using var device = await client.GetAtAsync($"{Devices}/{lift.Id}");

        Assert.Equal("in_progress", (await started.ReportDataAsync()).GetProperty("status").GetString());
        var closed = await completed.ReportDataAsync();
        Assert.Equal(("completed", 2.5m), (closed.GetProperty("status").GetString(), closed.GetProperty("quantity_confirmed").GetDecimal()));
        Assert.NotEqual(JsonValueKind.Null, closed.GetProperty("completed_at").ValueKind);
        var unchanged = await completedAgain.ReportDataAsync();
        Assert.Equal(("completed", JsonValueKind.Null), (unchanged.GetProperty("status").GetString(), unchanged.GetProperty("error_message").ValueKind));
        Assert.Equal("Tray stuck", (await failed.ReportDataAsync()).GetProperty("error_message").GetString());
        Assert.Equal("The lift reported a failure.", (await failedWithoutReason.ReportDataAsync()).GetProperty("error_message").GetString());
        Assert.Equal("cancelled", (await withdrawn.ReportDataAsync()).GetProperty("status").GetString());
        var state = await device.ReportDataAsync();
        Assert.Equal("busy", state.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, state.GetProperty("last_seen_at").ValueKind);
    }

    [Fact]
    public async Task Callback_TurnsTheLiftIdleWhenItsLastRequestCloses()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmCallbackIdle");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var lift = await WmsVlmDevicesTests.CreateAsync(client, warehouse, "CB-IDLE");
        var only = await SubmitAsync(client, lift.Id, "T-1");

        using var completed = await CallbackAsync(anonymous, lift.Id, lift.Secret, new { correlation_id = only, status = "completed" });
        using var device = await client.GetAtAsync($"{Devices}/{lift.Id}");

        Assert.Equal(HttpStatusCode.OK, completed.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await completed.ReportDataAsync()).GetProperty("quantity_confirmed").ValueKind);
        Assert.Equal("idle", (await device.ReportDataAsync()).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Callback_RefusesAWrongOrMissingSignature_AnUnknownLiftAndASwitchedOffLift()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmCallbackAuth");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var lift = await WmsVlmDevicesTests.CreateAsync(client, warehouse, "CB-AUTH");
        var off = await WmsVlmDevicesTests.CreateAsync(client, warehouse, "CB-OFF");
        using var sent = await client.PostAsJsonAsync($"{Devices}/{lift.Id}/requests", new { request_type = "inventory", tray_code = "T-1" });
        var submitted = await sent.ReportDataAsync();
        var request = submitted.GetProperty("correlation_id").GetString();
        var requestId = submitted.GetProperty("id").GetString();
        var offRequest = await SubmitAsync(client, off.Id, "T-2");
        using var switchedOff = await client.PutAsJsonAsync($"{Devices}/{off.Id}", new { is_active = false });
        var payload = new { correlation_id = request, status = "completed" };

        using var wrongSecret = await CallbackAsync(anonymous, lift.Id, "not-the-secret", payload);
        using var unsigned = await CallbackAsync(anonymous, lift.Id, secret: null, payload);
        using var otherBody = await CallbackAsync(anonymous, lift.Id, lift.Secret, payload, rawBody: /*lang=json,strict*/ "{\"correlation_id\":\"x\"}", signature: VlmSignature.Sign(JsonSerializer.Serialize(payload), lift.Secret));
        using var otherLift = await CallbackAsync(anonymous, off.Id, lift.Secret, payload);
        using var unknownLift = await CallbackAsync(anonymous, Guid.NewGuid(), lift.Secret, payload);
        using var inactive = await CallbackAsync(anonymous, off.Id, off.Secret, new { correlation_id = offRequest, status = "completed" });
        using var shown = await client.GetAtAsync($"/api/v1/wms/vlm/requests/{requestId}");

        Assert.Equal(HttpStatusCode.OK, switchedOff.StatusCode);
        Assert.All(new[] { wrongSecret, unsigned, otherBody, otherLift, unknownLift, inactive }, r => Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode));
        Assert.Equal("dispatched", (await shown.ReportDataAsync()).GetProperty("status").GetString());
    }

    [Fact]
    public async Task Callback_RefusesABadPayload_AndAnUnknownRequest()
    {
        factory.Gateway.Reset();
        var world = await factory.SeedInvoicingWorldAsync("VlmCallbackPayload");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var lift = await WmsVlmDevicesTests.CreateAsync(client, warehouse, "CB-BAD");
        var other = await WmsVlmDevicesTests.CreateAsync(client, warehouse, "CB-OTHER");
        var request = await SubmitAsync(client, lift.Id, "T-1");

        using var empty = await CallbackAsync(anonymous, lift.Id, lift.Secret, new { });
        using var badStatus = await CallbackAsync(anonymous, lift.Id, lift.Secret, new { correlation_id = request, status = "queued" });
        using var badQuantity = await CallbackAsync(anonymous, lift.Id, lift.Secret, new { correlation_id = request, status = "completed", quantity = -1 });
        using var badError = await CallbackAsync(anonymous, lift.Id, lift.Secret, new { correlation_id = request, status = "failed", error = new string('e', 1001) });
        using var notJson = await CallbackAsync(anonymous, lift.Id, lift.Secret, new { }, rawBody: "not json");
        using var unknownRequest = await CallbackAsync(anonymous, lift.Id, lift.Secret, new { correlation_id = Guid.NewGuid().ToString("D"), status = "completed" });
        using var ofAnotherLift = await CallbackAsync(anonymous, other.Id, other.Secret, new { correlation_id = request, status = "completed" });

        (await empty.ReadJsonAsync()).AssertErrors("correlation_id", "status");
        (await badStatus.ReadJsonAsync()).AssertErrors("status");
        (await badQuantity.ReadJsonAsync()).AssertErrors("quantity");
        (await badError.ReadJsonAsync()).AssertErrors("error");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notJson.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownRequest.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, ofAnotherLift.StatusCode);
    }

    internal static Task<HttpResponseMessage> CallbackAsync(HttpClient anonymous, Guid deviceId, string? secret, object payload, string? rawBody = null, string? signature = null)
    {
        ArgumentNullException.ThrowIfNull(anonymous);
        return CallbackCoreAsync(anonymous, deviceId, secret, payload, rawBody, signature);
    }

    private static async Task<HttpResponseMessage> CallbackCoreAsync(HttpClient anonymous, Guid deviceId, string? secret, object payload, string? rawBody, string? signature)
    {
        var body = rawBody ?? JsonSerializer.Serialize(payload);
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri($"/api/v1/wms/vlm/callbacks/{deviceId}", UriKind.Relative))
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        var header = signature ?? (secret is null ? null : VlmSignature.Sign(body, secret));
        if (header is not null)
        {
            request.Headers.Add(VlmSignature.Header, header);
        }

        return await anonymous.SendAsync(request);
    }

    private static async Task<string?> SubmitAsync(HttpClient client, Guid lift, string tray)
    {
        using var sent = await client.PostAsJsonAsync($"{Devices}/{lift}/requests", new { request_type = "inventory", tray_code = tray });
        Assert.Equal(HttpStatusCode.Created, sent.StatusCode);
        return (await sent.ReportDataAsync()).GetProperty("correlation_id").GetString();
    }
}
