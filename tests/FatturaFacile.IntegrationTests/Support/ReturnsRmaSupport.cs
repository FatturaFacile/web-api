// <copyright file="ReturnsRmaSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using static FatturaFacile.IntegrationTests.Support.ReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds and calls what the return authorisation tests need: a stocked product, a member who is not an approver, and the requests
/// of the workflow.
/// </summary>
public static class ReturnsRmaSupport
{
    /// <summary>
    /// Links a stock item of the world product to a bin of a warehouse, so the movements of the returns reach the stock ledger.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="world">The seeded world.</param>
    /// <param name="warehouse">The warehouse that gets a storage bin.</param>
    /// <param name="withBin">Whether the warehouse gets its bin.</param>
    /// <returns>The stock item.</returns>
    public static Task<Guid> AddStockedProductAsync(this ApiFactory factory, ReturnsWorld world, Guid warehouse, bool withBin = true)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return StockAsync(factory, world, warehouse, withBin);
    }

    /// <summary>
    /// Adds a member who can write the returns but is not an approver.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="world">The seeded world.</param>
    /// <returns>The e-mail of the member.</returns>
    public static Task<string> AddRequesterAsync(this ApiFactory factory, ReturnsWorld world)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var email = $"requester-{Guid.NewGuid():N}@api.test";
            var user = await TestData.AddUserAsync(ctx, email, activeTenantId: world.Tenant);
            _ = await TestData.AddMembershipAsync(ctx, world.Tenant, user.Id, TenantRoles.Member, "returns.write");
            return email;
        });
    }

    /// <summary>
    /// Adds a sales order of a customer with one line of the world product (10 units at 50, no discount).
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="world">The seeded world.</param>
    /// <param name="customer">The customer.</param>
    /// <param name="daysAgo">How many days ago the order is dated.</param>
    /// <param name="confirmed">Whether the order is confirmed (otherwise it stays a draft).</param>
    /// <returns>The order and its line.</returns>
    public static Task<(Guid Order, Guid Item)> AddSalesOrderAsync(this ApiFactory factory, ReturnsWorld world, Guid customer, int daysAgo, bool confirmed)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var order = new SalesOrder(customer, "SO-" + Guid.NewGuid().ToString("N")[..8], Today.AddDays(-daysAgo), "EUR");
            order.AssignTenant(world.Tenant);
            if (confirmed)
            {
                order.Confirm(DateTime.UtcNow);
            }

            var item = new SalesOrderItem(order.Id, "Ordered router", 10m, 50m, 22m);
            item.AssignTenant(world.Tenant);
            item.SetProduct(world.Product);
            _ = ctx.Set<SalesOrder>().Add(order);
            _ = ctx.Set<SalesOrderItem>().Add(item);
            _ = await ctx.SaveChangesAsync();
            return (order.Id, item.Id);
        });
    }

    /// <summary>
    /// Requests a return of two units of a sale.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="world">The seeded world.</param>
    /// <param name="sale">The sale.</param>
    /// <param name="quantity">The quantity to return.</param>
    /// <param name="reason">The reason code.</param>
    /// <returns>The return authorisation.</returns>
    public static Task<JsonElement> RequestRmaAsync(this HttpClient client, ReturnsWorld world, ReturnSale sale, decimal quantity = 2m, string reason = "changed_mind")
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(sale);
        return RequestCoreAsync(client, world, sale, quantity, reason);
    }

    /// <summary>
    /// Posts to a return authorisation and returns its data.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="id">The return authorisation.</param>
    /// <param name="action">The action.</param>
    /// <param name="body">The body.</param>
    /// <returns>The data of the response.</returns>
    public static Task<JsonElement> DoAsync(this HttpClient client, string id, string action, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return DoCoreAsync(client, id, action, body);
    }

    private static async Task<Guid> StockAsync(ApiFactory factory, ReturnsWorld world, Guid warehouse, bool withBin)
    {
        var item = await factory.InGlobalScopeAsync(async ctx =>
        {
            var suffix = Guid.NewGuid().ToString("N")[..8];
            var category = new StockItemCategory($"CAT-{suffix}", "Goods");
            category.AssignTenant(world.Tenant);
            _ = ctx.StockItemCategories.Add(category);
            _ = await ctx.SaveChangesAsync();
            var stockItem = new StockItem(category.Id, $"SKU-{suffix}", "Returned router");
            stockItem.AssignTenant(world.Tenant);
            stockItem.Describe(null, null, null, "PCE", "none");
            stockItem.Link(null, world.Product);
            _ = ctx.StockItems.Add(stockItem);
            _ = await ctx.SaveChangesAsync();
            return stockItem.Id;
        });
        if (withBin)
        {
            _ = await factory.AddBinAsync(world.Tenant, warehouse, "storage", "storage");
        }

        return item;
    }

    private static async Task<JsonElement> RequestCoreAsync(HttpClient client, ReturnsWorld world, ReturnSale sale, decimal quantity, string reason)
    {
        using var response = await client.PostAsJsonAsync(Root + "/rmas", new
        {
            contact_id = world.Customer,
            invoice_id = sale.Invoice,
            reason_code = reason,
            lines = new[] { new { invoice_item_id = sale.Item, quantity } },
        });
        Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<JsonElement> DoCoreAsync(HttpClient client, string id, string action, object body)
    {
        using var response = await client.PostAsJsonAsync($"{Root}/rmas/{id}/{action}", body);
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
