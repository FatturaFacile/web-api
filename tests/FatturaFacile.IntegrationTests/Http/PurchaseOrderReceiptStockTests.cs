// <copyright file="PurchaseOrderReceiptStockTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The stock booked by "POST /api/v1/purchases/orders/{id}/receive".
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class PurchaseOrderReceiptStockTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Orders = "/api/v1/purchases/orders";

    [Fact]
    public async Task Receive_BooksTheTrackedProducts_AndCreatesTheirStockItem()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("PoStock");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var supplier = await factory.AddContactAsync(world.Tenant, "Fornitore", ContactTypes.Supplier);
        var (tracked, untracked) = await factory.InGlobalScopeAsync(async ctx =>
        {
            var goods = new CatalogProduct("PO-GOODS", "Goods");
            goods.AssignTenant(world.Tenant);
            var service = new CatalogProduct("PO-SERVICE", "Service");
            service.AssignTenant(world.Tenant);
            service.SetTracking(trackInventory: false);
            ctx.Set<CatalogProduct>().AddRange(goods, service);
            _ = await ctx.SaveChangesAsync();
            return (goods.Id, service.Id);
        });

        using var created = await client.PostAsJsonAsync(Orders, new
        {
            supplier_id = supplier,
            date = "2026-03-10",
            currency = "EUR",
            items = new object[]
            {
                new { product_id = tracked, description = "Goods", quantity = 10m, unit_price = 4m, tax_rate = 22m },
                new { product_id = untracked, description = "Service", quantity = 1m, unit_price = 100m, tax_rate = 22m },
            },
        });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = (await created.DataAsync()).GetProperty("id").GetString();
        using var confirmed = await client.PostAsJsonAsync($"{Orders}/{id}/confirm", new { });
        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);

        using var received = await client.PostAsJsonAsync($"{Orders}/{id}/receive", new { });
        Assert.True(received.IsSuccessStatusCode, await received.Content.ReadAsStringAsync());

        var items = await factory.ReadAsync(async ctx => await ctx.Set<StockItem>().AsNoTracking().IgnoreQueryFilters([QueryFilterNames.Tenant]).Where(i => i.ProductId == tracked || i.ProductId == untracked).ToListAsync());
        var item = Assert.Single(items);
        Assert.Equal((tracked, "PO-GOODS", 4m), (item.ProductId, item.Sku, item.CurrentMovingAverageCost));
        var movements = await factory.ReadAsync(async ctx => await ctx.Set<StockMovement>().AsNoTracking().IgnoreQueryFilters([QueryFilterNames.Tenant]).Where(m => m.ProductId == tracked).ToListAsync());
        var movement = Assert.Single(movements);
        Assert.Equal((10m, 4m, StockMovement.GoodsReceiptIn, "goods_receipt"), (movement.SignedQuantity, movement.UnitCost, movement.MovementType, movement.ReferenceType));
        Assert.Equal(10m, await factory.ReadAsync(async ctx => (await ctx.Set<StockQuant>().AsNoTracking().IgnoreQueryFilters([QueryFilterNames.Tenant]).Where(q => q.StockItemId == item.Id).ToListAsync()).Sum(q => q.QuantityOnHand)));
    }
}
