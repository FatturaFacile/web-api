// <copyright file="GoodsReceivingWorkflowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.GoodsReceivingTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The life of a draft goods receipt: change, delete, cancel, the buyer decision on an out-of-tolerance delivery and the voucher.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class GoodsReceivingWorkflowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Update_ReplacesTheLinesOfADraft()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrUpdate");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m), (world.LotCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await client.DraftAsync(world, order, new { purchase_order_line_id = lines[0], received_quantity = 2m });
        var body = ReceiptBody(world, order, [new { purchase_order_line_id = lines[1], received_quantity = 6m, tracking = new[] { new { lot_number = "U-1", quantity = 6m } } }]);
        body["supplier_ddt_number"] = "DDT-2";
        body["notes"] = "Corrected";

        var updated = await client.CallAsync(HttpMethod.Put, $"{Root}/{draft.Id()}", body);
        var shown = await client.CallAsync(HttpMethod.Get, $"{Root}/{draft.Id()}");

        Assert.Equal(HttpStatusCode.OK, updated.Status);
        Assert.Equal((draft.Id(), "draft", "DDT-2", "Corrected", 1), (updated.Body.Id(), updated.Body.GetProperty("status").GetString(), updated.Body.GetProperty("supplier_ddt_number").GetString(), updated.Body.GetProperty("notes").GetString(), updated.Body.GetProperty("lines_count").GetInt32()));
        var shownLine = shown.Body.GetProperty("lines")[0];
        Assert.Equal((1, 6m, "U-1"), (shown.Body.GetProperty("lines").GetArrayLength(), shownLine.GetProperty("received_quantity").GetDecimal(), shownLine.GetProperty("tracking")[0].GetProperty("lot_number").GetString()));
        var stored = await factory.ReadAsync(async ctx => await ctx.Set<GoodsReceivingLine>().IgnoreQueryFilters([QueryFilterNames.Tenant]).AsNoTracking().CountAsync(l => l.GoodsReceiptId == Guid.Parse(draft.Id())));
        Assert.Equal(1, stored);
    }

    [Fact]
    public async Task Update_RefusesTheWrongRequests()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrUpdateRules");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var draft = await client.DraftAsync(world, order, new { purchase_order_line_id = lines[0], received_quantity = 2m });
        var good = ReceiptBody(world, order, [new { purchase_order_line_id = lines[0], received_quantity = 3m }]);
        var invalid = ReceiptBody(world, order, [new { purchase_order_line_id = lines[0], received_quantity = 0m }]);
        var wrongLine = ReceiptBody(world, order, [new { purchase_order_line_id = Guid.NewGuid(), received_quantity = 1m }]);
        var url = $"{Root}/{draft.Id()}";

        HttpStatusCode[] results =
        [
            (await client.CallAsync(HttpMethod.Put, $"{Root}/{Guid.NewGuid()}", good)).Status,
            (await client.CallAsync(HttpMethod.Put, url, invalid)).Status,
            (await client.CallAsync(HttpMethod.Put, url, wrongLine)).Status,
            (await reader.CallAsync(HttpMethod.Put, url, good)).Status,
            (await anonymous.CallAsync(HttpMethod.Put, url, good)).Status,
        ];
        _ = await client.CallAsync(HttpMethod.Post, $"{url}/cancel");
        var cancelled = await client.CallAsync(HttpMethod.Put, url, good);

        Assert.Equal<HttpStatusCode>([HttpStatusCode.NotFound, HttpStatusCode.UnprocessableEntity, HttpStatusCode.UnprocessableEntity, HttpStatusCode.Forbidden, HttpStatusCode.Unauthorized], results);
        Assert.Equal(HttpStatusCode.Forbidden, cancelled.Status);
    }

    [Fact]
    public async Task Destroy_DeletesADraftOnly()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrDestroy");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var draft = await client.DraftAsync(world, order, new { purchase_order_line_id = lines[0], received_quantity = 2m, destination_location_id = world.Bin });
        var posted = await client.DraftAsync(world, order, new { purchase_order_line_id = lines[0], received_quantity = 1m, destination_location_id = world.Bin });
        _ = await client.PostReceiptAsync(posted.Id());

        var asReader = await reader.CallAsync(HttpMethod.Delete, $"{Root}/{draft.Id()}");
        var deleted = await client.CallAsync(HttpMethod.Delete, $"{Root}/{draft.Id()}");
        var again = await client.CallAsync(HttpMethod.Delete, $"{Root}/{draft.Id()}");
        var afterPosting = await client.CallAsync(HttpMethod.Delete, $"{Root}/{posted.Id()}");
        var shown = await client.CallAsync(HttpMethod.Get, $"{Root}/{draft.Id()}");
        var remaining = await factory.ReadAsync(async ctx => await ctx.Set<GoodsReceivingLine>().IgnoreQueryFilters([QueryFilterNames.Tenant]).AsNoTracking().CountAsync(l => l.GoodsReceiptId == Guid.Parse(draft.Id())));

        Assert.Equal([HttpStatusCode.Forbidden, HttpStatusCode.OK, HttpStatusCode.NotFound, HttpStatusCode.Forbidden, HttpStatusCode.NotFound], [asReader.Status, deleted.Status, again.Status, afterPosting.Status, shown.Status]);
        Assert.Equal(0, remaining);
    }

    [Fact]
    public async Task Cancel_CancelsADraftButNotAPostedReceipt()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrCancel");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await client.DraftAsync(world, order, new { purchase_order_line_id = lines[0], received_quantity = 2m, destination_location_id = world.Bin });
        var posted = await client.DraftAsync(world, order, new { purchase_order_line_id = lines[0], received_quantity = 1m, destination_location_id = world.Bin });
        _ = await client.PostReceiptAsync(posted.Id());

        var cancelled = await client.CallAsync(HttpMethod.Post, $"{Root}/{draft.Id()}/cancel");
        var twice = await client.CallAsync(HttpMethod.Post, $"{Root}/{draft.Id()}/cancel");
        var afterPosting = await client.CallAsync(HttpMethod.Post, $"{Root}/{posted.Id()}/cancel");
        var unknown = await client.CallAsync(HttpMethod.Post, $"{Root}/{Guid.NewGuid()}/cancel");

        Assert.Equal("cancelled", cancelled.Body.GetProperty("status").GetString());
        Assert.Equal([HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.NotFound], [twice.Status, afterPosting.Status, unknown.Status]);
    }

    [Fact]
    public async Task Tolerance_AnOutOfToleranceDeliveryWaitsForAnotherBuyerAndPostsOnceAuthorised()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrToleranceFlow");
        _ = await factory.AddToleranceAsync(world.Tenant, DeliveryToleranceScopes.Tenant, null, 0m, 0m, EnforcementModes.BlockRequireBuyerApproval);
        var buyerEmail = await factory.AddBuyerAsync(world);
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        using var receiver = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var buyer = await factory.CreateBearerClientAsync(buyerEmail);
        var draft = await receiver.DraftAsync(world, order, new { purchase_order_line_id = lines[0], received_quantity = 12m, destination_location_id = world.Bin });
        var id = draft.Id();

        var held = await receiver.PostReceiptAsync(id);
        var heldLine = held.GetProperty("lines")[0];
        var byReceiver = await receiver.CallAsync(HttpMethod.Post, $"{Root}/{id}/approve-tolerance", new { notes = "I approve myself" });
        var withoutNotes = await buyer.CallAsync(HttpMethod.Post, $"{Root}/{id}/approve-tolerance", new { });
        var shortNotes = await buyer.CallAsync(HttpMethod.Post, $"{Root}/{id}/approve-tolerance", new { notes = "ok" });
        var emptyBody = await buyer.CallAsync(HttpMethod.Post, $"{Root}/{id}/reject-tolerance");
        var approved = await buyer.CallAsync(HttpMethod.Post, $"{Root}/{id}/approve-tolerance", new { notes = " Supplier called, accepted " });
        var approvedLine = approved.Body.GetProperty("lines")[0];
        var posted = await receiver.PostReceiptAsync(id);
        var notPending = await buyer.CallAsync(HttpMethod.Post, $"{Root}/{id}/approve-tolerance", new { notes = "again please" });

        Assert.Equal(("pending_tolerance_approval", "over_tolerance_blocked", 1), (held.GetProperty("status").GetString(), heldLine.GetProperty("tolerance_status").GetString(), held.GetProperty("tolerance_warnings").GetArrayLength()));
        Assert.False(held.GetProperty("abilities").GetProperty("approve_tolerance").GetBoolean());
        Assert.Equal([HttpStatusCode.Forbidden, HttpStatusCode.UnprocessableEntity, HttpStatusCode.UnprocessableEntity, HttpStatusCode.UnprocessableEntity], [byReceiver.Status, withoutNotes.Status, shortNotes.Status, emptyBody.Status]);
        Assert.Equal(("draft", "approved", "approved_override", "Supplier called, accepted"), (approved.Body.GetProperty("status").GetString(), approved.Body.GetProperty("tolerance_decision").GetString(), approvedLine.GetProperty("tolerance_status").GetString(), approved.Body.GetProperty("tolerance_approval_notes").GetString()));
        Assert.NotEqual(JsonValueKind.Null, approved.Body.GetProperty("tolerance_approved_by_name").ValueKind);
        Assert.Equal(("posted", "approved_override"), (posted.GetProperty("status").GetString(), posted.GetProperty("lines")[0].GetProperty("tolerance_status").GetString()));
        Assert.Equal(12m, await factory.OnHandAsync(world.PlainItem, world.Bin));
        Assert.Equal(HttpStatusCode.Forbidden, notPending.Status);
    }

    [Fact]
    public async Task Tolerance_AHeldDeliveryBooksNothingUntilTheBuyerDecides()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrToleranceHeld");
        _ = await factory.AddToleranceAsync(world.Tenant, DeliveryToleranceScopes.Tenant, null, 0m, 0m, EnforcementModes.BlockRequireBuyerApproval);
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        using var receiver = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await receiver.DraftAsync(world, order, new { purchase_order_line_id = lines[0], received_quantity = 11m, destination_location_id = world.Bin });

        var held = await receiver.PostReceiptAsync(draft.Id());
        var receipts = await factory.ReadAsync(async ctx => await ctx.Set<Domain.Procurement.PurchaseReceipt>().IgnoreQueryFilters([QueryFilterNames.Tenant]).AsNoTracking().CountAsync(r => r.PurchaseOrderId == order));

        Assert.Equal("pending_tolerance_approval", held.GetProperty("status").GetString());
        Assert.Equal((0m, 0), (await factory.OnHandAsync(world.PlainItem, world.Bin), receipts));
    }

    [Fact]
    public async Task Tolerance_ARefusalSendsTheReceiptBackToTheReceiver()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrToleranceReject");
        _ = await factory.AddToleranceAsync(world.Tenant, DeliveryToleranceScopes.Tenant, null, 0m, 0m, EnforcementModes.BlockRequireBuyerApproval);
        var buyerEmail = await factory.AddBuyerAsync(world);
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        using var receiver = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var buyer = await factory.CreateBearerClientAsync(buyerEmail);
        using var accountant = await factory.CreateBearerClientAsync(world.AccountantEmail);
        var draft = await receiver.DraftAsync(world, order, new { purchase_order_line_id = lines[0], received_quantity = 14m, destination_location_id = world.Bin });
        var id = draft.Id();
        var notHeld = await buyer.CallAsync(HttpMethod.Post, $"{Root}/{id}/reject-tolerance", new { notes = "Not held yet" });
        _ = await receiver.PostReceiptAsync(id);

        var notABuyer = await accountant.CallAsync(HttpMethod.Post, $"{Root}/{id}/reject-tolerance", new { notes = "Not a buyer" });
        var rejected = await buyer.CallAsync(HttpMethod.Post, $"{Root}/{id}/reject-tolerance", new { notes = "Send back the surplus" });
        var cancelled = await receiver.CallAsync(HttpMethod.Post, $"{Root}/{id}/cancel");

        Assert.Equal([HttpStatusCode.Forbidden, HttpStatusCode.Forbidden], [notHeld.Status, notABuyer.Status]);
        Assert.Equal(("draft", "rejected", "Send back the surplus", JsonValueKind.String), (rejected.Body.GetProperty("status").GetString(), rejected.Body.GetProperty("tolerance_decision").GetString(), rejected.Body.GetProperty("tolerance_rejection_notes").GetString(), rejected.Body.GetProperty("tolerance_rejected_at").ValueKind));
        Assert.Equal("cancelled", cancelled.Body.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Voucher_IsAvailableOnceTheReceiptIsPosted()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrVoucher");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.LotCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var draft = await client.DraftAsync(world, order, new { purchase_order_line_id = lines[0], received_quantity = 5m, destination_location_id = world.Bin, tracking = new[] { new { lot_number = "V-1", expiration_date = "2030-02-02", quantity = 5m, storage_location_id = world.Bin } } });
        var id = draft.Id();
        var beforeJson = await client.CallAsync(HttpMethod.Get, $"{Root}/{id}/voucher");
        var beforePdf = await client.CallAsync(HttpMethod.Get, $"{Root}/{id}/voucher-pdf");
        _ = await client.PostReceiptAsync(id);

        var voucher = await reader.CallAsync(HttpMethod.Get, $"{Root}/{id}/voucher");
        using var pdf = await client.GetAtAsync($"{Root}/{id}/voucher-pdf");
        var bytes = await pdf.Content.ReadAsByteArrayAsync();
        var unknown = await client.CallAsync(HttpMethod.Get, $"{Root}/{Guid.NewGuid()}/voucher");
        var unknownPdf = await client.CallAsync(HttpMethod.Get, $"{Root}/{Guid.NewGuid()}/voucher-pdf");

        Assert.Equal([HttpStatusCode.Forbidden, HttpStatusCode.Forbidden], [beforeJson.Status, beforePdf.Status]);
        Assert.Equal(HttpStatusCode.OK, voucher.Status);
        Assert.StartsWith("GRN-", voucher.Body.GetProperty("receipt_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(("posted", "Receiving supplier", "Receiving warehouse", "DDT-1"), (voucher.Body.GetProperty("status").GetString(), voucher.Body.GetProperty("supplier").GetProperty("name").GetString(), voucher.Body.GetProperty("warehouse").GetProperty("name").GetString(), voucher.Body.GetProperty("supplier_ddt_number").GetString()));
        var line = voucher.Body.GetProperty("lines")[0];
        var part = line.GetProperty("tracking")[0];
        Assert.Equal((1, 5m, "B1", false, "V-1", "2030-02-02", "B1"), (line.GetProperty("line_number").GetInt32(), line.GetProperty("accepted_quantity").GetDecimal(), line.GetProperty("destination_location").GetString(), line.GetProperty("is_quarantined").GetBoolean(), part.GetProperty("lot_number").GetString(), part.GetProperty("expiration_date").GetString(), part.GetProperty("storage_location").GetString()));
        Assert.Equal(("application/pdf", "%PDF"), (pdf.Content.Headers.ContentType?.MediaType, System.Text.Encoding.ASCII.GetString(bytes, 0, 4)));
        Assert.EndsWith(".pdf", pdf.Content.Headers.ContentDisposition?.FileName?.Trim('"'), StringComparison.Ordinal);
        Assert.Equal([HttpStatusCode.NotFound, HttpStatusCode.NotFound], [unknown.Status, unknownPdf.Status]);
    }
}
