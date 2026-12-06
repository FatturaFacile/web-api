// <copyright file="ProcurementGrIrTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds and reads the data of the GR/IR closing tests.
/// </summary>
public static class ProcurementGrIrTestSupport
{
    /// <summary>
    /// The route of the GR/IR closings.
    /// </summary>
    public const string Root = ProcurementTestSupport.Root + "/grir-closings";

    /// <summary>
    /// Gets the period key of the current month.
    /// </summary>
    public static string CurrentPeriod => DateTime.UtcNow.ToString("yyyy-MM", CultureInfo.InvariantCulture);

    /// <summary>
    /// Gets the period key of the previous month.
    /// </summary>
    public static string PreviousPeriod => DateTime.UtcNow.AddMonths(-1).ToString("yyyy-MM", CultureInfo.InvariantCulture);

    /// <summary>
    /// Adds a goods receipt of accepted goods against an order line.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="orderId">The order.</param>
    /// <param name="lineId">The order line.</param>
    /// <param name="date">The day of the receipt.</param>
    /// <param name="accepted">The accepted quantity.</param>
    /// <returns>A task that completes when the receipt is stored.</returns>
    public static Task AddGrIrReceiptAsync(this ApiFactory factory, Guid tenantId, Guid orderId, Guid lineId, DateOnly date, decimal accepted)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var receipt = new PurchaseReceipt(orderId, "GR-" + Guid.NewGuid().ToString("N")[..8], date, Guid.NewGuid());
            receipt.AssignTenant(tenantId);
            _ = ctx.Set<PurchaseReceipt>().Add(receipt);
            var line = new PurchaseReceiptLine(receipt.Id, lineId, accepted, accepted, 0m);
            line.AssignTenant(tenantId);
            _ = ctx.Set<PurchaseReceiptLine>().Add(line);
            await ctx.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>
    /// Adds a purchase return of goods against an order line.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="orderId">The order.</param>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="lineId">The order line.</param>
    /// <param name="date">The day of the return.</param>
    /// <param name="quantity">The quantity sent back.</param>
    /// <returns>A task that completes when the return is stored.</returns>
    public static Task AddGrIrReturnAsync(this ApiFactory factory, Guid tenantId, Guid orderId, Guid supplierId, Guid lineId, DateOnly date, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var purchaseReturn = new PurchaseReturn(orderId, supplierId, "RT-" + Guid.NewGuid().ToString("N")[..8], date, Guid.NewGuid());
            purchaseReturn.AssignTenant(tenantId);
            _ = ctx.Set<PurchaseReturn>().Add(purchaseReturn);
            var line = new PurchaseReturnLine(purchaseReturn.Id, lineId, quantity, 10m, quantity * 10m);
            line.AssignTenant(tenantId);
            _ = ctx.Set<PurchaseReturnLine>().Add(line);
            await ctx.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>
    /// Counts the closings stored for a tenant.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The number of closings.</returns>
    public static Task<int> GrIrRunCountAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<GrIrClosingRun>().IgnoreQueryFilters().CountAsync(r => r.TenantId == tenantId));
    }

    /// <summary>
    /// Closes a period through the API and returns the data of the response.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="period">The period.</param>
    /// <param name="expected">The expected status.</param>
    /// <returns>The data member.</returns>
    public static Task<JsonElement> RunClosingAsync(this HttpClient client, string period, HttpStatusCode expected = HttpStatusCode.Created) =>
        client.PostForDataAsync(Root, new { period }, expected);
}
