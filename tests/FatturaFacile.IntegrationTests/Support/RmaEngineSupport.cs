// <copyright file="RmaEngineSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.RmaEngine;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.ReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds and calls what the RMA engine tests need: members with their own access, stock records for lots and serial numbers, and
/// the requests and approvals of the workflow.
/// </summary>
public static class RmaEngineSupport
{
    /// <summary>The route of the RMA engine module.</summary>
    public const string EngineRoot = "/api/v1/rma-engine";

    /// <summary>The route of the returns of the RMA engine.</summary>
    public const string EngineRmas = EngineRoot + "/rmas";

    /// <summary>
    /// Gets the number of an RMA of the engine.
    /// </summary>
    /// <param name="number">The position in the year.</param>
    /// <returns>The number, "RMA-yyyy-00001".</returns>
    public static string EngineNumber(int number) => string.Create(CultureInfo.InvariantCulture, $"RMA-{Today.Year}-{number:00000}");

    /// <summary>
    /// Adds a member who can write the RMA engine but is not an approver.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="world">The seeded world.</param>
    /// <returns>The e-mail of the member.</returns>
    public static Task<string> AddEngineWriterAsync(this ApiFactory factory, ReturnsWorld world)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var email = $"engine-writer-{Guid.NewGuid():N}@api.test";
            var user = await TestData.AddUserAsync(ctx, email, activeTenantId: world.Tenant);
            _ = await TestData.AddMembershipAsync(ctx, world.Tenant, user.Id, TenantRoles.Member);
            return email;
        });
    }

    /// <summary>
    /// Adds a member who is denied the RMA engine.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="world">The seeded world.</param>
    /// <returns>The e-mail of the member.</returns>
    public static Task<string> AddEngineDeniedAsync(this ApiFactory factory, ReturnsWorld world)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var email = $"engine-denied-{Guid.NewGuid():N}@api.test";
            var user = await TestData.AddUserAsync(ctx, email, activeTenantId: world.Tenant);
            _ = await TestData.AddMembershipAsync(ctx, world.Tenant, user.Id, TenantRoles.Member, "deny:rma_engine");
            return email;
        });
    }

    /// <summary>
    /// Adds a member granted the approval of the RMA engine by permission, who is neither owner nor administrator.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="world">The seeded world.</param>
    /// <returns>The e-mail of the member.</returns>
    public static Task<string> AddEngineApproverAsync(this ApiFactory factory, ReturnsWorld world)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var email = $"engine-approver-{Guid.NewGuid():N}@api.test";
            var user = await TestData.AddUserAsync(ctx, email, activeTenantId: world.Tenant);
            _ = await TestData.AddMembershipAsync(ctx, world.Tenant, user.Id, TenantRoles.Member, "rma_engine.approve");
            return email;
        });
    }

    /// <summary>
    /// Adds a stock item linked to the product of the world, so lots and serial numbers can refer to it.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="world">The seeded world.</param>
    /// <returns>The stock item.</returns>
    public static Task<Guid> AddEngineStockItemAsync(this ApiFactory factory, ReturnsWorld world)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async ctx =>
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
    }

    /// <summary>
    /// Adds a stock lot of a stock item.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="world">The seeded world.</param>
    /// <param name="stockItem">The stock item.</param>
    /// <param name="lotNumber">The lot number.</param>
    /// <returns>The lot.</returns>
    public static Task<Guid> AddEngineLotAsync(this ApiFactory factory, ReturnsWorld world, Guid stockItem, string lotNumber)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var lot = new StockLot(stockItem, lotNumber);
            lot.AssignTenant(world.Tenant);
            lot.SetOrigin(world.Product, null, StockLot.LevelRawMaterial, null);
            _ = ctx.Set<StockLot>().Add(lot);
            _ = await ctx.SaveChangesAsync();
            return lot.Id;
        });
    }

    /// <summary>
    /// Adds a serial number of a stock item, sold to a customer.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="world">The seeded world.</param>
    /// <param name="stockItem">The stock item.</param>
    /// <param name="serialNumber">The serial number.</param>
    /// <param name="customer">The customer the serial number was sold to.</param>
    /// <param name="warrantyEnd">The last day of the warranty of the serial number.</param>
    /// <param name="invoice">The invoice the serial number was sold with.</param>
    /// <returns>A task that completes when the serial number is stored.</returns>
    public static Task AddEngineSerialAsync(this ApiFactory factory, ReturnsWorld world, Guid stockItem, string serialNumber, Guid? customer, DateOnly? warrantyEnd, Guid? invoice = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var serial = new StockSerialNumber(stockItem, serialNumber);
            serial.AssignTenant(world.Tenant);
            serial.RecordSale(customer, null, null, null, null);
            serial.SetDocuments(null, invoice);
            serial.SetWarranty(null, warrantyEnd);
            _ = ctx.Set<StockSerialNumber>().Add(serial);
            _ = await ctx.SaveChangesAsync();
            return serial.Id;
        });
    }

    /// <summary>
    /// Backdates the request of a return and, when asked, settles it, as the dock and the finance steps (not part of this slice) would.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="rma">The return.</param>
    /// <param name="requestedDaysAgo">How many days ago the return was requested.</param>
    /// <param name="settledRefund">The refund to record when the return is set as settled this month.</param>
    /// <returns>A task that completes when the return is updated.</returns>
    public static Task AgeEngineRmaAsync(this ApiFactory factory, string rma, int requestedDaysAgo, decimal? settledRefund = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(rma);
        var id = Guid.Parse(rma);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var requested = DateTime.UtcNow.AddDays(-requestedDaysAgo);
            _ = await ctx.Set<RmaAuthorization>().IgnoreQueryFilters().Where(r => r.Id == id).ExecuteUpdateAsync(s => s.SetProperty(r => r.RequestedAt, requested));
            if (settledRefund is { } refund)
            {
                var now = DateTime.UtcNow;
                _ = await ctx.Set<RmaAuthorization>().IgnoreQueryFilters().Where(r => r.Id == id).ExecuteUpdateAsync(s => s
                    .SetProperty(r => r.Status, RmaEngineStatuses.Settled)
                    .SetProperty(r => r.SettledAt, now)
                    .SetProperty(r => r.TotalRefundAmount, refund));
            }

            return 0;
        });
    }

    /// <summary>
    /// Requests the return of units of a sale, through the API.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="world">The seeded world.</param>
    /// <param name="sale">The sale.</param>
    /// <param name="quantity">The quantity to return.</param>
    /// <param name="reason">The reason of the line.</param>
    /// <param name="channel">The channel of the request.</param>
    /// <returns>The return.</returns>
    public static Task<JsonElement> RequestEngineRmaAsync(this HttpClient client, ReturnsWorld world, ReturnSale sale, decimal quantity = 1m, string reason = "customer_remorse", string channel = "portal")
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(sale);
        return RequestCoreAsync(client, world, sale, quantity, reason, channel);
    }

    /// <summary>
    /// Posts an action on a return of the engine and returns its data.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="id">The return.</param>
    /// <param name="action">The action.</param>
    /// <param name="body">The body.</param>
    /// <returns>The data of the response.</returns>
    public static Task<JsonElement> DoEngineAsync(this HttpClient client, string id, string action, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return DoCoreAsync(client, id, action, body);
    }

    /// <summary>
    /// Reads the ids of the lines of a return.
    /// </summary>
    /// <param name="rma">The return.</param>
    /// <returns>The ids of the lines, in order.</returns>
    public static string[] EngineLineIds(this JsonElement rma) => [.. rma.GetProperty("lines").EnumerateArray().Select(l => l.Id())];

    private static async Task<JsonElement> RequestCoreAsync(HttpClient client, ReturnsWorld world, ReturnSale sale, decimal quantity, string reason, string channel)
    {
        using var response = await client.PostAsJsonAsync(EngineRmas, new
        {
            customer_id = world.Customer,
            return_channel = channel,
            source_type = "invoice",
            source_id = sale.Invoice,
            lines = new[] { new { source_line_id = sale.Item, requested_qty = quantity, return_reason_code = reason } },
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<JsonElement> DoCoreAsync(HttpClient client, string id, string action, object body)
    {
        using var response = await client.PostAsJsonAsync($"{EngineRmas}/{id}/{action}", body);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
