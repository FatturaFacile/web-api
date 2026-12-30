// <copyright file="GoodsReceivingPostingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.GoodsReceivingTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Posting a goods receipt: the stock ledger, the lots and serial numbers, the order balance and the procurement receipts.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class GoodsReceivingPostingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Post_BooksTheStockTheOrderAndTheProcurementReceipt()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrPost");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m), (world.LotCatalog, 10m), (world.SerialCatalog, 2m), (null, 5m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await client.DraftAsync(
            world,
            order,
            new { purchase_order_line_id = lines[0], received_quantity = 4m, rejected_quantity = 1m, destination_location_id = world.Bin },
            new { purchase_order_line_id = lines[1], received_quantity = 5m, tracking = new[] { new { lot_number = "L-1", expiration_date = "2030-01-31", manufacturing_date = "2029-01-31", quantity = 5m, storage_location_id = world.Bin } } },
            new { purchase_order_line_id = lines[2], received_quantity = 2m, tracking = new[] { new { serial_number = "S-1", quantity = 1m }, new { serial_number = "S-2", quantity = 1m } } },
            new { purchase_order_line_id = lines[3], received_quantity = 5m });
        var id = draft.Id();

        var posted = await client.PostReceiptAsync(id);
        var again = await client.CallAsync(HttpMethod.Post, $"{Root}/{id}/post", new { });

        Assert.Equal("posted", posted.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, posted.GetProperty("posted_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, posted.GetProperty("internal_voucher_generated_at").ValueKind);
        Assert.True(posted.GetProperty("abilities").GetProperty("download_voucher").GetBoolean());
        Assert.False(posted.GetProperty("abilities").GetProperty("update").GetBoolean());
        Assert.Equal([3m, 5m, 2m, 5m], posted.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("accepted_quantity").GetDecimal()));
        Assert.Equal(HttpStatusCode.Forbidden, again.Status);

        Assert.Equal([3m, 5m, 2m], [await factory.OnHandAsync(world.PlainItem, world.Bin), await factory.OnHandAsync(world.LotItem, world.Bin), await factory.OnHandAsync(world.SerialItem, world.Bin)]);
        var movements = await factory.ReadAsync(async ctx => await ctx.Set<StockMovement>().IgnoreQueryFilters([QueryFilterNames.Tenant]).CountAsync(m => ctx.Set<PurchaseReceipt>().Any(r => r.PurchaseOrderId == order && r.Id == m.OriginDocumentId) && m.MovementType == StockMovement.GoodsReceiptIn));
        var serials = await factory.ReadAsync(async ctx => await ctx.Set<StockSerialNumber>().IgnoreQueryFilters([QueryFilterNames.Tenant]).CountAsync(s => s.StockItemId == world.SerialItem && s.Status == StockSerialNumber.InStock));
        var receipts = await factory.ReadAsync(async ctx => await ctx.Set<PurchaseReceipt>().IgnoreQueryFilters([QueryFilterNames.Tenant]).CountAsync(r => r.PurchaseOrderId == order));
        var received = await factory.ReadAsync(async ctx => (await ctx.Set<PurchaseOrderLine>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(l => l.Id == lines[0])).QuantityReceived);
        var status = await factory.ReadAsync(async ctx => (await ctx.Set<PurchaseOrder>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(o => o.Id == order)).Status);
        var lot = await factory.ReadAsync(async ctx => await ctx.Set<StockLot>().IgnoreQueryFilters([QueryFilterNames.Tenant]).AsNoTracking().SingleAsync(l => l.StockItemId == world.LotItem));
        Assert.Equal((4, 2, 1, 3m, PurchaseOrderStatus.PartiallyReceived), (movements, serials, receipts, received, status));
        Assert.Equal((new DateOnly(2030, 1, 31), new DateOnly(2029, 1, 31)), (lot.ExpirationDate!.Value, lot.ManufacturingDate!.Value));
    }

    [Fact]
    public async Task Post_PutsGoodsWithoutALocationInTheReceivingBinAndFillsLotDates()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrDefaultBin");
        var receivingBin = await factory.AddExtraBinAsync(world, "receiving");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m), (world.LotCatalog, 20m));
        var (secondOrder, secondLines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.LotCatalog, 20m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await client.DraftAsync(
            world,
            order,
            new { purchase_order_line_id = lines[0], received_quantity = 2m },
            new { purchase_order_line_id = lines[1], received_quantity = 4m, tracking = new[] { new { lot_number = "SHARED", quantity = 4m } } });
        var second = await client.DraftAsync(world, secondOrder, new { purchase_order_line_id = secondLines[0], received_quantity = 3m, tracking = new[] { new { lot_number = "SHARED", expiration_date = "2031-05-05", manufacturing_date = "2030-05-05", quantity = 3m } } });

        _ = await client.PostReceiptAsync(first.Id());
        _ = await client.PostReceiptAsync(second.Id());

        var lots = await factory.ReadAsync(async ctx => await ctx.Set<StockLot>().IgnoreQueryFilters([QueryFilterNames.Tenant]).AsNoTracking().Where(l => l.StockItemId == world.LotItem).ToListAsync());
        var lot = Assert.Single(lots);
        Assert.Equal((new DateOnly(2031, 5, 5), new DateOnly(2030, 5, 5)), (lot.ExpirationDate!.Value, lot.ManufacturingDate!.Value));
        Assert.Equal([2m, 7m, 0m], [await factory.OnHandAsync(world.PlainItem, receivingBin), await factory.OnHandAsync(world.LotItem, receivingBin), await factory.OnHandAsync(world.LotItem, world.Bin)]);
    }

    [Fact]
    public async Task Post_AClosingDeliveryClosesTheOrderLine()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrClose");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 4m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await client.DraftAsync(world, order, new { purchase_order_line_id = lines[0], received_quantity = 4m, is_final_delivery = true, destination_location_id = world.Bin });

        var posted = await client.PostReceiptAsync(draft.Id());

        Assert.Equal("posted", posted.GetProperty("status").GetString());
        var status = await factory.ReadAsync(async ctx => (await ctx.Set<PurchaseOrder>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(o => o.Id == order)).Status);
        Assert.Equal(PurchaseOrderStatus.Received, status);
    }

    [Fact]
    public async Task Post_RefusesAWarehouseWithoutAnyBin()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrNoBin");
        var empty = await factory.AddEmptyWarehouseAsync(world);
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = ReceiptBody(world, order, [new { purchase_order_line_id = lines[0], received_quantity = 2m }]);
        body["warehouse_id"] = empty;
        var stored = await client.CallAsync(HttpMethod.Post, Root, body);

        var post = await client.CallAsync(HttpMethod.Post, $"{Root}/{stored.Body.Id()}/post", new { });

        Assert.Equal((HttpStatusCode.UnprocessableEntity, "no_receiving_location"), (post.Status, post.Code));
        var shown = await client.CallAsync(HttpMethod.Get, $"{Root}/{stored.Body.Id()}");
        Assert.Equal("draft", shown.Body.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Post_RefusesUnknownReceiptsReadersAndAnonymousCallers()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrPostAuth");
        var (order, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var draft = await owner.DraftAsync(world, order, new { purchase_order_line_id = lines[0], received_quantity = 2m });
        var url = $"{Root}/{draft.Id()}/post";

        HttpStatusCode[] statuses =
        [
            (await owner.CallAsync(HttpMethod.Post, $"{Root}/{Guid.NewGuid()}/post", new { })).Status,
            (await reader.CallAsync(HttpMethod.Post, url, new { })).Status,
            (await denied.CallAsync(HttpMethod.Post, url, new { })).Status,
            (await anonymous.CallAsync(HttpMethod.Post, url, new { })).Status,
        ];

        Assert.Equal<HttpStatusCode>([HttpStatusCode.NotFound, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Unauthorized], statuses);
    }
}
