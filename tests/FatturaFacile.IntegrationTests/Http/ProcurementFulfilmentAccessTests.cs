// <copyright file="ProcurementFulfilmentAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementFulfilmentTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementFulfilmentAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string RunPath = "/api/v1/procurement/purchase-orders/reminders/run";

    [Fact]
    public async Task Anonymous_RequestsAreRejectedWith401()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var reads = await SendReadsAsync(anonymous, Guid.NewGuid());
        var writes = await SendWritesAsync(anonymous, Guid.NewGuid());

        Assert.Equal(3, reads.Length);
        Assert.Equal(10, writes.Length);
        Assert.All(reads.Concat(writes), status => Assert.Equal(HttpStatusCode.Unauthorized, status));
    }

    [Fact]
    public async Task DeniedUser_IsRejectedWith403OnEveryEndpoint()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulDenied");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: -5);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var reads = await SendReadsAsync(denied, order);
        var writes = await SendWritesAsync(denied, order);

        Assert.All(reads.Concat(writes), status => Assert.Equal(HttpStatusCode.Forbidden, status));
        Assert.Equal("sent", (await factory.OrderStateAsync(order)).Status);
        Assert.Equal(0, (await factory.OrderFulfilmentStateAsync(order)).ReminderCount);
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadTheListsButNotWrite()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulReader");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: -5);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var reads = await SendReadsAsync(reader, order);
        var writes = await SendWritesAsync(reader, order);

        Assert.All(reads, status => Assert.Equal(HttpStatusCode.OK, status));
        Assert.All(writes, status => Assert.Equal(HttpStatusCode.Forbidden, status));
        Assert.Equal("sent", (await factory.OrderStateAsync(order)).Status);
        Assert.Equal(0, (await factory.OrderFulfilmentStateAsync(order)).ReminderCount);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419OnEveryWrite()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        var writes = await SendWritesAsync(client, Guid.NewGuid());

        Assert.Equal(10, writes.Length);
        Assert.All(writes, status => Assert.Equal(419, (int)status));
    }

    [Fact]
    public async Task OrdersOfAnotherTenant_AreInvisibleAndUntouchable()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulTenancy");
        var foreignWorld = await factory.SeedProcurementPostingWorldAsync("FulForeign");
        var foreignSupplier = await factory.AddSupplierAsync(foreignWorld.Tenant, "FOR-1");
        var foreignOrder = await factory.AddProcurementOrderAsync(foreignWorld.Tenant, foreignSupplier, PurchaseOrderStatus.Sent, expectedOffset: -5);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var reads = await SendReadsAsync(http, foreignOrder);
        var writes = await SendWritesAsync(http, foreignOrder, skipRun: true);

        Assert.Equal(3, reads.Length);
        Assert.Equal(9, writes.Length);
        Assert.All(reads.Concat(writes), status => Assert.Equal(HttpStatusCode.NotFound, status));
        Assert.Equal("sent", (await factory.OrderStateAsync(foreignOrder)).Status);
        Assert.Equal(0, (await factory.OrderFulfilmentStateAsync(foreignOrder)).ReminderCount);
    }

    [Fact]
    public async Task RunReminders_OnlyTouchesTheOrdersOfTheTenantOfTheCaller()
    {
        var world = await factory.SeedProcurementPostingWorldAsync("FulRunTenancy");
        var foreignWorld = await factory.SeedProcurementPostingWorldAsync("FulRunForeign");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var foreignSupplier = await factory.AddSupplierAsync(foreignWorld.Tenant, "FOR-1");
        var own = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent, expectedOffset: -5);
        var foreign = await factory.AddProcurementOrderAsync(foreignWorld.Tenant, foreignSupplier, PurchaseOrderStatus.Sent, expectedOffset: -5);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(RunPath, new { }, HttpStatusCode.OK);

        Assert.Equal(1, data.GetProperty("sent").GetInt32());
        Assert.Equal(1, (await factory.OrderFulfilmentStateAsync(own)).ReminderCount);
        Assert.Equal(0, (await factory.OrderFulfilmentStateAsync(foreign)).ReminderCount);
    }

    private static async Task<HttpStatusCode[]> SendReadsAsync(HttpClient client, Guid order)
    {
        var responses = new[]
        {
            await client.GetAtAsync(OrderPath(order, "dispatches")),
            await client.GetAtAsync(OrderPath(order, "confirmations")),
            await client.GetAtAsync(OrderPath(order, "reminders")),
        };
        return Statuses(responses);
    }

    private static async Task<HttpStatusCode[]> SendWritesAsync(HttpClient client, Guid order, bool skipRun = false)
    {
        var line = Guid.NewGuid();
        var confirmation = Guid.NewGuid();
        var responses = new List<HttpResponseMessage>();
        if (!skipRun)
        {
            responses.Add(await client.PostAsJsonAsync(RunPath, new { }));
        }

        responses.Add(await client.PostAsJsonAsync(OrderPath(order, "close"), new { }));
        responses.Add(await client.PostAsJsonAsync(OrderPath(order, "reopen"), new { }));
        responses.Add(await client.PostAsJsonAsync(OrderPath(order, "dispatch"), new { channel = "pdf" }));
        responses.Add(await client.PostAsJsonAsync(OrderPath(order, "confirmations"), new { confirmation_number = "SC-1" }));
        responses.Add(await client.PostAsJsonAsync(OrderPath(order, $"confirmations/{confirmation}/approve"), new { }));
        responses.Add(await client.PostAsJsonAsync(OrderPath(order, $"confirmations/{confirmation}/reject"), new { reason = "Not agreed" }));
        responses.Add(await client.PostAsJsonAsync(OrderPath(order, "reminders"), new { }));
        responses.Add(await client.PostAsJsonAsync(OrderPath(order, "goods-receipt"), ReceiptBody(line, 1m)));
        responses.Add(await client.PostAsJsonAsync(OrderPath(order, "returns"), ReturnBody(line, 1m)));
        return Statuses([.. responses]);
    }

    private static HttpStatusCode[] Statuses(HttpResponseMessage[] responses)
    {
        var statuses = responses.Select(response => response.StatusCode).ToArray();
        foreach (var response in responses)
        {
            response.Dispose();
        }

        return statuses;
    }
}
