// <copyright file="InventoryReservationSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding and reading helpers of the stock reservation, sales order reservation and serial number HTTP tests.
/// </summary>
public static class InventoryReservationSupport
{
    /// <summary>
    /// Adds a lot of an item.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="itemId">The item.</param>
    /// <param name="lotNumber">The lot number.</param>
    /// <returns>The lot.</returns>
    public static Task<Guid> AddEmptyLotAsync(this ApiFactory factory, Guid tenantId, Guid itemId, string lotNumber)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var lot = new StockLot(itemId, lotNumber);
            lot.AssignTenant(tenantId);
            _ = ctx.StockLots.Add(lot);
            _ = await ctx.SaveChangesAsync();
            return lot.Id;
        });
    }

    /// <summary>
    /// Links a stock item to a catalogue product.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="itemId">The stock item.</param>
    /// <param name="productId">The product.</param>
    /// <returns>A task that completes when the item is stored.</returns>
    public static Task LinkItemToProductAsync(this ApiFactory factory, Guid itemId, Guid productId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var item = await ctx.StockItems.IgnoreQueryFilters().FirstAsync(i => i.Id == itemId);
            item.Link(item.CompanyId, productId);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Adds a sales order whose lines are products with a quantity (a line without product is a free-text line).
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="customerId">The customer.</param>
    /// <param name="lines">The product (or <see langword="null"/>) and the quantity of each line.</param>
    /// <returns>The order and its lines, in line order.</returns>
    public static Task<(Guid Order, IReadOnlyList<Guid> Lines)> AddOrderWithLinesAsync(this ApiFactory factory, Guid tenantId, Guid customerId, params (Guid? Product, decimal Quantity)[] lines)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(lines);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var order = new SalesOrder(customerId, "SO-" + Guid.NewGuid().ToString("N")[..8], new DateOnly(2026, 6, 15), "EUR");
            order.AssignTenant(tenantId);
            _ = ctx.SalesOrders.Add(order);
            var ids = new List<Guid>();
            var position = 1;
            foreach (var (product, quantity) in lines)
            {
                var line = new SalesOrderItem(order.Id, "Line " + position.ToString(System.Globalization.CultureInfo.InvariantCulture), quantity, 10m, 22m);
                line.AssignTenant(tenantId);
                line.SetPosition(position++);
                line.SetProduct(product);
                line.SetAmounts(0m, quantity * 10m);
                _ = ctx.SalesOrderItems.Add(line);
                ids.Add(line.Id);
            }

            _ = await ctx.SaveChangesAsync();
            return (order.Id, (IReadOnlyList<Guid>)ids);
        });
    }

    /// <summary>
    /// Gets the quantity reserved on the stock records of an item in a bin.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="binId">The bin.</param>
    /// <param name="itemId">The item.</param>
    /// <returns>The reserved quantity.</returns>
    public static Task<decimal> BinReservedAsync(this ApiFactory factory, Guid binId, Guid itemId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.StockQuants.IgnoreQueryFilters().Where(q => q.WarehouseBinId == binId && q.StockItemId == itemId).ToListAsync()).Sum(q => q.QuantityReserved));
    }

    /// <summary>
    /// Gets the quantity reserved on a sales order line.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="lineId">The line.</param>
    /// <returns>The reserved quantity.</returns>
    public static Task<decimal> LineReservedAsync(this ApiFactory factory, Guid lineId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.SalesOrderItems.IgnoreQueryFilters().FirstAsync(l => l.Id == lineId)).QuantityReserved);
    }

    /// <summary>
    /// Adds a plain member that may write the inventory module and holds the permission to block serial numbers by a wildcard.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="permissions">The permissions of the member.</param>
    /// <returns>The e-mail of the member.</returns>
    public static Task<string> AddMemberWithPermissionsAsync(this ApiFactory factory, Guid tenantId, params string[] permissions)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var member = await TestData.AddUserAsync(ctx, $"serial-member-{Guid.NewGuid():N}@api.test", activeTenantId: tenantId);
            _ = await TestData.AddMembershipAsync(ctx, tenantId, member.Id, TenantRoles.Member, permissions);
            _ = await ctx.SaveChangesAsync();
            return member.Email!;
        });
    }

    /// <summary>
    /// Gets the compliance status and the notes of a serial number as stored.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="serialId">The serial number record.</param>
    /// <returns>The compliance status and the notes.</returns>
    public static Task<(string? Compliance, string? Notes)> SerialStateAsync(this ApiFactory factory, Guid serialId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var serial = await ctx.StockSerialNumbers.IgnoreQueryFilters().FirstAsync(s => s.Id == serialId);
            return (serial.ComplianceStatus, serial.Notes);
        });
    }
}
