// <copyright file="ProcurementReceiptsReturnsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds and reads the goods receipts and the returns of the receipt and return endpoint tests.
/// </summary>
public static class ProcurementReceiptsReturnsTestSupport
{
    public const string GoodsReceiptsRoot = ProcurementTestSupport.Root + "/goods-receipts";

    public const string ReturnsRoot = ProcurementTestSupport.Root + "/returns";

    /// <summary>
    /// Seeds a receipt with one line per accepted quantity; a receipt that requires an inspection has pending lines.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="orderId">The order of the receipt.</param>
    /// <param name="inspectionRequired">Whether the goods wait for an inspection.</param>
    /// <param name="daysAgo">How many days ago the goods arrived.</param>
    /// <param name="accepted">The accepted quantity of each line (one line of ten by default).</param>
    /// <returns>The receipt and its lines.</returns>
    public static Task<SeededInspection> AddInspectionReceiptAsync(this ApiFactory factory, Guid tenantId, Guid orderId, bool inspectionRequired = true, int daysAgo = 0, params decimal[] accepted)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var quantities = accepted.Length == 0 ? [10m] : accepted;
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var orderLine = await ctx.Set<PurchaseOrderLine>().IgnoreQueryFilters().FirstAsync(l => l.PurchaseOrderId == orderId);
            var receipt = new PurchaseReceipt(orderId, "RCV-" + Guid.NewGuid().ToString("N")[..8], DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-daysAgo), Guid.NewGuid());
            receipt.AssignTenant(tenantId);
            receipt.Describe("DN-" + Guid.NewGuid().ToString("N")[..4], null, inspectionRequired, null, null);
            ctx.Set<PurchaseReceipt>().Add(receipt);
            var ids = new List<Guid>();
            foreach (var quantity in quantities)
            {
                var line = new PurchaseReceiptLine(receipt.Id, orderLine.Id, quantity, quantity, 0m);
                line.AssignTenant(tenantId);
                line.Value(5m, inspectionRequired);
                ctx.Set<PurchaseReceiptLine>().Add(line);
                ids.Add(line.Id);
            }

            await ctx.SaveChangesAsync();
            return new SeededInspection(receipt.Id, [.. ids]);
        });
    }

    /// <summary>
    /// Seeds a return with one line for the order of the supplier.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="orderId">The order of the return.</param>
    /// <param name="credit"><see langword="true"/> for a return that waits for a credit note, <see langword="false"/> for a replacement.</param>
    /// <param name="daysAgo">How many days ago the goods went back.</param>
    /// <returns>The return.</returns>
    public static Task<Guid> AddReturnAsync(this ApiFactory factory, Guid tenantId, Guid orderId, bool credit = true, int daysAgo = 0)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var order = await ctx.Set<PurchaseOrder>().IgnoreQueryFilters().SingleAsync(o => o.Id == orderId);
            var orderLine = await ctx.Set<PurchaseOrderLine>().IgnoreQueryFilters().FirstAsync(l => l.PurchaseOrderId == orderId);
            var purchaseReturn = new PurchaseReturn(orderId, order.SupplierId, "RTV-" + Guid.NewGuid().ToString("N")[..8], DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-daysAgo), Guid.NewGuid());
            purchaseReturn.AssignTenant(tenantId);
            purchaseReturn.Open(credit, null, "Damaged", null, DateTime.UtcNow);
            purchaseReturn.SetTotal(20m);
            ctx.Set<PurchaseReturn>().Add(purchaseReturn);
            var line = new PurchaseReturnLine(purchaseReturn.Id, orderLine.Id, 2m, 10m, 20m);
            line.AssignTenant(tenantId);
            line.Describe(null, "Cracked");
            ctx.Set<PurchaseReturnLine>().Add(line);
            await ctx.SaveChangesAsync();
            return purchaseReturn.Id;
        });
    }

    /// <summary>
    /// Reads the supplier of an order.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="orderId">The order.</param>
    /// <returns>The supplier.</returns>
    public static Task<Guid> OrderSupplierAsync(this ApiFactory factory, Guid orderId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.Set<PurchaseOrder>().IgnoreQueryFilters().SingleAsync(o => o.Id == orderId)).SupplierId);
    }

    /// <summary>
    /// Reads the inspection state of a receipt and of its lines.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="receiptId">The receipt.</param>
    /// <returns>The receipt status, the inspection moment and the line statuses and released quantities.</returns>
    public static Task<(string? Status, DateTime? InspectedAt, Guid? InspectedBy, (string Status, decimal Released)[] Lines)> InspectionStateAsync(this ApiFactory factory, Guid receiptId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var receipt = await ctx.Set<PurchaseReceipt>().IgnoreQueryFilters().SingleAsync(r => r.Id == receiptId);
            var lines = await ctx.Set<PurchaseReceiptLine>().IgnoreQueryFilters().Where(l => l.PurchaseReceiptId == receiptId).OrderBy(l => l.Id).ToListAsync();
            return (receipt.InspectionStatus, receipt.InspectedAt, receipt.InspectedBy, lines.Select(l => (l.InspectionStatus, l.QuantityReleased)).ToArray());
        });
    }

    /// <summary>
    /// Reads the credit note state of a return.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="returnId">The return.</param>
    /// <returns>The status, the linked document and the reference.</returns>
    public static Task<(string Status, Guid? Document, string? Reference)> ReturnStateAsync(this ApiFactory factory, Guid returnId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var purchaseReturn = await ctx.Set<PurchaseReturn>().IgnoreQueryFilters().SingleAsync(r => r.Id == returnId);
            return (purchaseReturn.Status, purchaseReturn.CreditNotePassiveInvoiceId, purchaseReturn.CreditNoteReference);
        });
    }
}
