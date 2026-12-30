// <copyright file="SalesOrdersWorkspaceTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the sales orders workspace HTTP tests ("/api/v1/sales-orders").
/// </summary>
public static class SalesOrdersWorkspaceTestSupport
{
    public const string Root = "/api/v1/sales-orders";

    /// <summary>
    /// Seeds an order blocked by credit: a draft order put on credit hold with one active credit-limit hold (and optionally a
    /// released one).
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="owner">A client that can create orders.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="customerId">The customer.</param>
    /// <param name="activeHolds">The number of active credit-limit holds.</param>
    /// <returns>The order identifier.</returns>
    public static Task<Guid> SeedBlockedOrderAsync(this ApiFactory factory, HttpClient owner, Guid tenantId, Guid customerId, int activeHolds = 1)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedBlockedOrderCoreAsync(factory, owner, tenantId, customerId, activeHolds);
    }

    private static async Task<Guid> SeedBlockedOrderCoreAsync(ApiFactory factory, HttpClient owner, Guid tenantId, Guid customerId, int activeHolds)
    {
        var order = await owner.CreateOrderAsync(customerId);
        var orderId = Guid.Parse(order.Id());
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var entity = await ctx.SalesOrders.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == orderId);
            entity!.PlaceOnCreditHold("Over the credit limit");
            for (var index = 0; index < activeHolds; index++)
            {
                var hold = new SalesOrderHold(orderId, CreditStatuses.HoldTypeCreditLimit, "Over the credit limit", DateTime.UtcNow);
                hold.AssignTenant(tenantId);
                _ = ctx.SalesOrderHolds.Add(hold);
            }

            return await ctx.SaveChangesAsync();
        });
        return orderId;
    }
}
