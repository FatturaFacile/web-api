// <copyright file="SupplierOrderCollaborationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP integration tests of the order collaboration of the supplier portal.</summary>
/// <param name="factory">The API factory.</param>
public sealed class SupplierOrderCollaborationTests(CustomerPortalTests.PortalApiFactory factory) : IClassFixture<CustomerPortalTests.PortalApiFactory>
{
    private const string Staff = "/api/v1/supplier-portal";
    private const string Self = "/api/v1/supplier-self-service";

    /// <summary>The supplier proposes a change, the buyer approves it and the order follows.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Proposal_ApprovedAmendsTheOrder()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpOrder");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-O1");
        var outsider = await factory.AddSupplierAsync(world.Tenant, "SP-O2");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var portal = await factory.SignInSupplierAsync(world, supplier);
        using var stranger = await factory.SignInSupplierAsync(world, outsider);

        Assert.Equal(1, (await DataAsync(portal, $"{Self}/purchase-orders")).GetArrayLength());
        Assert.Equal(0, (await DataAsync(stranger, $"{Self}/purchase-orders")).GetArrayLength());
        using var foreign = await stranger.GetAsync($"{Self}/purchase-orders/{order}/workspace");
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(1, (await DataAsync(portal, $"{Self}/purchase-orders/{order}")).GetProperty("lines").GetArrayLength());
        var workspace = await DataAsync(portal, $"{Self}/purchase-orders/{order}/workspace");
        Assert.True(workspace.GetProperty("collaboration").GetProperty("can_confirm").GetBoolean());
        Assert.False(workspace.GetProperty("lines")[0].GetProperty("lot_required").GetBoolean());
        Assert.False(workspace.GetProperty("lines")[0].GetProperty("expiry_required").GetBoolean());
        var line = workspace.GetProperty("lines")[0].GetProperty("id").GetGuid();

        using var unchanged = await portal.PostJsonAsync($"{Self}/purchase-orders/{order}/change-proposals", new { lines = new[] { new { purchase_order_line_id = line, quantity = 10m } } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unchanged.StatusCode);
        var body = new { header_note = "New price", lines = new[] { new { purchase_order_line_id = line, quantity = 12m, unit_price = 11m } } };
        using var sent = await portal.PostJsonAsync($"{Self}/purchase-orders/{order}/change-proposals", body);
        var proposal = (await sent.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").GetProperty("id").GetGuid();
        using var twice = await portal.PostJsonAsync($"{Self}/purchase-orders/{order}/change-proposals", body);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        using var blocked = await portal.PostJsonAsync($"{Self}/purchase-orders/{order}/confirm", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        using var hidden = await stranger.GetAsync($"{Self}/change-proposals/{proposal}");
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);

        Assert.Equal(1, (await DataAsync(client, $"{Staff}/change-proposals?status=PENDING")).GetArrayLength());
        Assert.Equal("132.00", (await DataAsync(client, $"{Staff}/change-proposals/{proposal}")).GetProperty("proposed_total_net").GetString());
        using var approved = await client.PostJsonAsync($"{Staff}/change-proposals/{proposal}/approve", new { });
        Assert.Equal("APPROVED", (await approved.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("status").GetString());
        using var again = await client.PostJsonAsync($"{Staff}/change-proposals/{proposal}/reject", new { reason = "Late" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);

        var amended = await DataAsync(portal, $"{Self}/purchase-orders/{order}/workspace");
        Assert.Equal("132.00", amended.GetProperty("total_net").GetString());
        Assert.Equal("12.0000", amended.GetProperty("lines")[0].GetProperty("quantity_ordered").GetString());
        Assert.Equal("12.0000", amended.GetProperty("lines")[0].GetProperty("confirmed_quantity").GetString());
        Assert.Equal("confirmed", amended.GetProperty("status").GetString());
    }

    /// <summary>A proposal can be withdrawn or rejected, and an order confirmed as it is.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Proposal_WithdrawnAndRejectedLeaveTheOrder()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpOrderNo");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-O3");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var portal = await factory.SignInSupplierAsync(world, supplier);
        var line = (await DataAsync(portal, $"{Self}/purchase-orders/{order}/workspace")).GetProperty("lines")[0].GetProperty("id").GetGuid();
        var body = new { lines = new[] { new { purchase_order_line_id = line, unit_price = 12m } } };

        var first = await ProposeAsync(portal, order, body);
        using var withdrawn = await portal.PostJsonAsync($"{Self}/change-proposals/{first}/withdraw", new { });
        _ = await withdrawn.ReadJsonExpectingAsync(HttpStatusCode.OK);
        var second = await ProposeAsync(portal, order, body);
        using var noReason = await client.PostJsonAsync($"{Staff}/change-proposals/{second}/reject", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        using var rejected = await client.PostJsonAsync($"{Staff}/change-proposals/{second}/reject", new { reason = "Too expensive" });
        _ = await rejected.ReadJsonExpectingAsync(HttpStatusCode.OK);
        Assert.Equal(2, (await DataAsync(portal, $"{Self}/change-proposals")).GetArrayLength());

        using var confirmed = await portal.PostJsonAsync($"{Self}/purchase-orders/{order}/confirm", new { confirmation_number = "AB-1" });
        var workspace = (await confirmed.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("confirmed", workspace.GetProperty("collaboration").GetProperty("confirmation_state").GetString());
        using var twice = await portal.PostJsonAsync($"{Self}/purchase-orders/{order}/confirm", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
    }

    /// <summary>Only the files shared on an order of the supplier can be read.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Attachments_AreSharedAndRemoved()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpFiles");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-O4");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var portal = await factory.SignInSupplierAsync(world, supplier);

        using var wrong = await UploadAsync(client, order, "tool.exe");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        using var uploaded = await UploadAsync(client, order, "drawing.pdf");
        var share = (await uploaded.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").GetProperty("id").GetGuid();

        Assert.Equal(1, (await DataAsync(client, $"{Staff}/purchase-orders/{order}/attachments")).GetArrayLength());
        Assert.Equal(1, (await DataAsync(portal, $"{Self}/purchase-orders/{order}/attachments")).GetArrayLength());
        using var download = await portal.GetAsync($"{Self}/purchase-orders/{order}/attachments/{share}/download");
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        using var removed = await client.DeleteAsync($"{Staff}/order-attachment-shares/{share}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        using var gone = await portal.GetAsync($"{Self}/purchase-orders/{order}/attachments/{share}/download");
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    private static async Task<Guid> ProposeAsync(HttpClient portal, Guid order, object body)
    {
        using var response = await portal.PostJsonAsync($"{Self}/purchase-orders/{order}/change-proposals", body);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").GetProperty("id").GetGuid();
    }

    private static async Task<HttpResponseMessage> UploadAsync(HttpClient client, Guid order, string name)
    {
        using var form = new MultipartFormDataContent();
        using var file = new ByteArrayContent("%PDF-1.4"u8.ToArray());
        using var kind = new StringContent("drawing");
        form.Add(file, "file", name);
        form.Add(kind, "kind");
        return await client.PostAsync(new Uri($"{Staff}/purchase-orders/{order}/attachments", UriKind.Relative), form);
    }
}
