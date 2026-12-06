// <copyright file="ProcurementLandedCostTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds and reads the receipts and the landed costs of the landed cost tests.
/// </summary>
public static class ProcurementLandedCostTestSupport
{
    public const string LandedCostsRoot = ProcurementTestSupport.Root + "/landed-costs";

    /// <summary>
    /// Builds the body of a valid landed cost of 100.00 for the receipts.
    /// </summary>
    /// <param name="receiptIds">The receipts.</param>
    /// <param name="method">The allocation method.</param>
    /// <returns>The JSON body.</returns>
    public static object CostBody(Guid[] receiptIds, string method = "quantity") => new
    {
        cost_type = "freight",
        allocation_method = method,
        amount = 100m,
        cost_date = ProcurementAgreementsTestSupport.DateText(0),
        description = "Sea freight",
        purchase_receipt_ids = receiptIds,
    };

    public static Task<SeededReceipt> AddReceiptAsync(this ApiFactory factory, Guid tenantId, Guid orderId, decimal accepted = 10m, decimal? unitCost = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var orderLine = await ctx.Set<PurchaseOrderLine>().IgnoreQueryFilters().FirstAsync(l => l.PurchaseOrderId == orderId);
            var receipt = new PurchaseReceipt(orderId, "RCV-" + Guid.NewGuid().ToString("N")[..8], DateOnly.FromDateTime(DateTime.UtcNow), Guid.NewGuid());
            receipt.AssignTenant(tenantId);
            ctx.Set<PurchaseReceipt>().Add(receipt);
            var line = new PurchaseReceiptLine(receipt.Id, orderLine.Id, accepted, accepted, 0m);
            line.AssignTenant(tenantId);
            if (unitCost is { } cost)
            {
                line.Value(cost, inspectionRequired: false);
            }

            ctx.Set<PurchaseReceiptLine>().Add(line);
            await ctx.SaveChangesAsync();
            return new SeededReceipt(receipt.Id, line.Id);
        });
    }

    public static Task<Guid> AddLandedCostAsync(this ApiFactory factory, Guid tenantId, SeededReceipt target, string status = LandedCostStatuses.Draft, decimal amount = 100m)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var cost = new LandedCost("LC-SEED-" + Guid.NewGuid().ToString("N")[..8], "freight", LandedCostTypes.ByQuantity, amount, "EUR", DateOnly.FromDateTime(DateTime.UtcNow));
            cost.AssignTenant(tenantId);
            if (string.Equals(status, LandedCostStatuses.Cancelled, StringComparison.Ordinal))
            {
                cost.Cancel();
            }
            else if (string.Equals(status, LandedCostStatuses.Posted, StringComparison.Ordinal))
            {
                cost.Post(DateTime.UtcNow);
            }

            ctx.Set<LandedCost>().Add(cost);
            var allocation = new LandedCostAllocation(cost.Id, target.Receipt, target.Line, 10m, amount);
            allocation.AssignTenant(tenantId);
            ctx.Set<LandedCostAllocation>().Add(allocation);
            await ctx.SaveChangesAsync();
            return cost.Id;
        });
    }

    public static Task<(string Status, DateTime? PostedAt, int Allocations)> LandedCostStateAsync(this ApiFactory factory, Guid id)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var cost = await ctx.Set<LandedCost>().IgnoreQueryFilters().SingleAsync(c => c.Id == id);
            var count = await ctx.Set<LandedCostAllocation>().IgnoreQueryFilters().CountAsync(a => a.LandedCostId == id);
            return (cost.Status, cost.PostedAt, count);
        });
    }

    public static Task<int> LandedCostCountAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<LandedCost>().IgnoreQueryFilters().CountAsync(c => c.TenantId == tenantId));
    }

    public static Task<(decimal Receipt, decimal Line)> ReceiptLandedCostAsync(this ApiFactory factory, Guid receiptId, Guid lineId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var receipt = await ctx.Set<PurchaseReceipt>().IgnoreQueryFilters().SingleAsync(r => r.Id == receiptId);
            var line = await ctx.Set<PurchaseReceiptLine>().IgnoreQueryFilters().SingleAsync(l => l.Id == lineId);
            return (receipt.LandedCostAmount, line.LandedCostAmount);
        });
    }
}
