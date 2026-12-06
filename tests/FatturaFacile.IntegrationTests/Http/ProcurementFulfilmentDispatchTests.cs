// <copyright file="ProcurementFulfilmentDispatchTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementFulfilmentTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementFulfilmentDispatchTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Dispatch_OfAnApprovedOrder_RecordsTheTransmissionAndMovesTheOrderToSent()
    {
        var world = await factory.SeedProcurementWorldAsync("FulDispatch");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(OrderPath(order, "dispatch"), new { channel = "email", recipient = "  buyer@supplier.test " }, HttpStatusCode.Created);

        Assert.Equal(("email", "sent", "buyer@supplier.test", order.ToString()), (data.GetProperty("channel").GetString(), data.GetProperty("status").GetString(), data.GetProperty("recipient").GetString(), data.GetProperty("purchase_order_id").GetString()));
        Assert.StartsWith("EMAIL-PO-SEED-", data.GetProperty("message_reference").GetString(), StringComparison.Ordinal);
        Assert.Equal("sent", data.GetProperty("metadata").GetProperty("po_status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("dispatched_by").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("dispatched_at").ValueKind);
        Assert.Equal("sent", (await factory.OrderStateAsync(order)).Status);
        Assert.Equal("email", (await factory.OrderFulfilmentStateAsync(order)).DispatchChannel);
    }

    [Fact]
    public async Task Dispatch_AsPdf_NeedsNoRecipient()
    {
        var world = await factory.SeedProcurementWorldAsync("FulDispatchPdf");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(OrderPath(order, "dispatch"), new { channel = "pdf" }, HttpStatusCode.Created);

        Assert.Equal(JsonValueKind.Null, data.GetProperty("recipient").ValueKind);
        Assert.StartsWith("PDF-PO-SEED-", data.GetProperty("message_reference").GetString(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("sent")]
    [InlineData("confirmed")]
    [InlineData("partially_received")]
    public async Task Dispatch_OfAnOrderThatIsAlreadyWithTheSupplier_KeepsItsStatus(string status)
    {
        var world = await factory.SeedProcurementWorldAsync("FulDispatchKeep");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, string.Equals(status, "partially_received", StringComparison.Ordinal) ? PurchaseOrderStatus.Sent : status);
        if (string.Equals(status, "partially_received", StringComparison.Ordinal))
        {
            await factory.ForceAsync<PurchaseOrder>(order, nameof(PurchaseOrder.Status), status);
        }

        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(OrderPath(order, "dispatch"), new { channel = "edi", recipient = "EDI-1" }, HttpStatusCode.Created);

        Assert.Equal(status, data.GetProperty("metadata").GetProperty("po_status").GetString());
        Assert.Equal(status, (await factory.OrderStateAsync(order)).Status);
    }

    [Theory]
    [InlineData("draft")]
    [InlineData("pending_approval")]
    [InlineData("rejected")]
    [InlineData("closed")]
    [InlineData("cancelled")]
    public async Task Dispatch_IsForbiddenWhenTheOrderIsNotOpen(string status)
    {
        var world = await factory.SeedProcurementWorldAsync("FulDispatchBad");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, status);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrderPath(order, "dispatch"), new { channel = "pdf" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(status, (await factory.OrderStateAsync(order)).Status);
    }

    [Theory]
    [InlineData("email")]
    [InlineData("edi")]
    [InlineData("peppol")]
    public async Task Dispatch_WithoutARecipientIsRejectedForEveryChannelButPdf(string channel)
    {
        var world = await factory.SeedProcurementWorldAsync("FulDispatchRcpt");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await http.PostAsJsonAsync(OrderPath(order, "dispatch"), new { channel });
        using var blank = await http.PostAsJsonAsync(OrderPath(order, "dispatch"), new { channel, recipient = "   " });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        Assert.Equal(["recipient"], await missing.ErrorKeysAsync());
        Assert.Equal(["recipient"], await blank.ErrorKeysAsync());
        Assert.Equal("approved", (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task Dispatch_RejectsInvalidBodiesWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("FulDispatchBody");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.PostAsJsonAsync(OrderPath(order, "dispatch"), new { });
        using var array = await http.PostAsJsonAsync(OrderPath(order, "dispatch"), new[] { 1 });
        using var malformed = await http.PostRawBodyAsync(OrderPath(order, "dispatch"), "{ not json");
        using var unknown = await http.PostAsJsonAsync(OrderPath(order, "dispatch"), new { channel = "fax" });
        using var typed = await http.PostAsJsonAsync(OrderPath(order, "dispatch"), new { channel = 5, recipient = new[] { 1 } });
        using var tooLong = await http.PostAsJsonAsync(OrderPath(order, "dispatch"), new { channel = "email", recipient = new string('r', 191) });

        Assert.All(new[] { empty, array, malformed, unknown, typed, tooLong }, response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal(["channel"], await empty.ErrorKeysAsync());
        Assert.Equal(["channel"], await array.ErrorKeysAsync());
        Assert.Equal(["channel"], await unknown.ErrorKeysAsync());
        Assert.Equal(["channel", "recipient"], await typed.ErrorKeysAsync());
        Assert.Equal(["recipient"], await tooLong.ErrorKeysAsync());
        Assert.Equal("approved", (await factory.OrderStateAsync(order)).Status);
    }

    [Fact]
    public async Task Dispatch_OfAnUnknownOrderIsRejectedWith404()
    {
        var world = await factory.SeedProcurementWorldAsync("FulDispatch404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(OrderPath(Guid.NewGuid(), "dispatch"), new { channel = "pdf" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Dispatch_WithAnIdempotencyKey_RunsOnlyOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("FulDispatchIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "dispatch-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(OrderPath(order, "dispatch"), new { channel = "pdf" }, key);
        using var replay = await http.PostIdempotentAsync(OrderPath(order, "dispatch"), new { channel = "pdf" }, key);
        var rows = await http.ReadDataAsync(OrderPath(order, "dispatches"));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        _ = Assert.Single(rows.EnumerateArray());
    }

    /// <summary>The list of dispatches of an order is a plain unpaged list: it takes no grid parameters.</summary>
    /// <returns>A task that completes when the checks are done.</returns>
    [Fact]
    public async Task Dispatches_ListsTheTransmissionsLatestFirst()
    {
        var world = await factory.SeedProcurementWorldAsync("FulDispatchList");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.PostForDataAsync(OrderPath(order, "dispatch"), new { channel = "pdf" }, HttpStatusCode.Created);
        _ = await http.PostForDataAsync(OrderPath(order, "dispatch"), new { channel = "email", recipient = "a@b.test" }, HttpStatusCode.Created);
        _ = await http.PostForDataAsync(OrderPath(order, "dispatch"), new { channel = "peppol", recipient = "0088:1" }, HttpStatusCode.Created);

        var rows = await http.ReadDataAsync(OrderPath(order, "dispatches"));

        Assert.Equal(["peppol", "email", "pdf"], rows.EnumerateArray().Select(row => row.GetProperty("channel").GetString()));
    }

    [Fact]
    public async Task Dispatches_IsEmptyWithoutTransmissionsAndMissingOrdersAre404()
    {
        var world = await factory.SeedProcurementWorldAsync("FulDispatchNone");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var rows = await http.ReadDataAsync(OrderPath(order, "dispatches"));
        using var missing = await http.GetAtAsync(OrderPath(Guid.NewGuid(), "dispatches"));

        Assert.Equal(JsonValueKind.Array, rows.ValueKind);
        Assert.Equal(0, rows.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }
}
