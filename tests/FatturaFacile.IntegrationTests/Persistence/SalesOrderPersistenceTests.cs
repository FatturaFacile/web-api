// <copyright file="SalesOrderPersistenceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class SalesOrderPersistenceTests
{
    [Fact]
    public async Task Entities_MapToTheExpectedTablesAndColumns()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(ctx =>
        {
            var orders = ctx.Model.FindEntityType(typeof(SalesOrder))!;
            Assert.Equal("sales_orders", orders.GetTableName());
            Assert.Equal("order_number", orders.FindProperty(nameof(SalesOrder.OrderNumber))!.GetColumnName());
            Assert.Equal("quote_id", orders.FindProperty(nameof(SalesOrder.QuoteId))!.GetColumnName());
            var items = ctx.Model.FindEntityType(typeof(SalesOrderItem))!;
            Assert.Equal("sales_order_items", items.GetTableName());
            Assert.Equal("sales_order_id", items.FindProperty(nameof(SalesOrderItem.SalesOrderId))!.GetColumnName());
            Assert.Equal("quantity_delivered", items.FindProperty(nameof(SalesOrderItem.QuantityDelivered))!.GetColumnName());
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task OrdersAndLines_AreStoredPerTenantAndSoftDeleted()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenantA = Guid.Empty;
        var tenantB = Guid.Empty;
        var orderId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenantA = (await TestData.AddTenantAsync(ctx, "Tenant A")).Id;
            tenantB = (await TestData.AddTenantAsync(ctx, "Tenant B")).Id;
            var contact = new Contact(ContactTypes.Customer, "CH");
            contact.SetLegalProfile(LegalTypes.Company, "Acme", null, null);
            contact.AssignTenant(tenantA);
            ctx.Contacts.Add(contact);
            var order = new SalesOrder(contact.Id, "SO-2026-0001", new DateOnly(2026, 1, 1), "EUR");
            order.AssignTenant(tenantA);
            order.SetIncoterm("DAP", "Zurich");
            var item = new SalesOrderItem(order.Id, "Widget", 2m, 10.5m, 22m);
            item.AssignTenant(tenantA);
            item.SetFulfillment(1m, 0.5m, 0m);
            ctx.SalesOrders.Add(order);
            ctx.SalesOrderItems.Add(item);
            _ = await ctx.SaveChangesAsync();
            orderId = order.Id;
        });

        var visible = await db.InTenantAsync(tenantA, async (ctx, _) => await ctx.SalesOrders.CountAsync());
        var hidden = await db.InTenantAsync(tenantB, async (ctx, _) => await ctx.SalesOrders.CountAsync() + await ctx.SalesOrderItems.CountAsync());
        var reloaded = await db.InTenantAsync(tenantA, async (ctx, _) => await ctx.SalesOrderItems.SingleAsync(i => i.SalesOrderId == orderId));
        var deleted = await db.InTenantAsync(tenantA, async (ctx, _) =>
        {
            ctx.SalesOrders.Remove(await ctx.SalesOrders.SingleAsync());
            var saved = await ctx.SaveChangesAsync();
            return (saved, await ctx.SalesOrders.CountAsync());
        });

        Assert.Equal(1, visible);
        Assert.Equal(0, hidden);
        Assert.Equal((10.5m, 1m, 0.5m, 1m), (reloaded.UnitPrice, reloaded.QuantityDelivered, reloaded.QuantityReserved, reloaded.OpenQuantity));
        Assert.Equal((1, 0), deleted);
    }

    [Fact]
    public async Task Sequence_NumbersTheOrdersOnTheirOwnSeries()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenant = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenant = (await TestData.AddTenantAsync(ctx, "Tenant A")).Id;
            _ = await ctx.SaveChangesAsync();
        });

        var first = await db.InTenantAsync(tenant, (_, sp) => Next(sp, DocumentTypes.SalesOrder, 2026));
        var second = await db.InTenantAsync(tenant, (_, sp) => Next(sp, DocumentTypes.SalesOrder, 2026));
        var quote = await db.InTenantAsync(tenant, (_, sp) => Next(sp, DocumentTypes.Quote, 2026));

        Assert.Equal("SO-2026-0001", first.Number);
        Assert.Equal("SO-2026-0002", second.Number);
        Assert.Equal("QT-2026-0001", quote.Number);
    }

    private static Task<DocumentNumber> Next(IServiceProvider services, string type, int year) =>
        services.GetRequiredService<IDocumentSequence>().NextAsync(type, year, CancellationToken.None);
}
