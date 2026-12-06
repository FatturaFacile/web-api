// <copyright file="GrIrTestData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Adds the orders, receipts, returns and closings of the GR/IR tests to the in-memory repositories of a harness, always for
/// the tenant the harness currently resolves.
/// </summary>
/// <param name="harness">The harness.</param>
public sealed class GrIrTestData(ProcurementHarness harness)
{
    public Guid TenantId => harness.TenantProvider.Object.TenantId!.Value;

    public (PurchaseOrder Order, PurchaseOrderLine Line) AddLine(decimal quantity = 10m, decimal unitPrice = 10m, decimal rate = 1m, string currency = "EUR", Guid? tenant = null, Guid? order = null)
    {
        var owner = tenant ?? TenantId;
        PurchaseOrder purchaseOrder;
        if (order is { } existing)
        {
            purchaseOrder = harness.Repository<PurchaseOrder>().Items.Single(o => o.Id == existing);
        }
        else
        {
            purchaseOrder = new PurchaseOrder(Guid.NewGuid(), "PO-" + Guid.NewGuid().ToString("N")[..6], new DateOnly(2026, 11, 1), currency);
            purchaseOrder.AssignTenant(owner);
            purchaseOrder.SetExchange(rate, null, null);
            harness.Repository<PurchaseOrder>().Items.Add(purchaseOrder);
        }

        var number = harness.Repository<PurchaseOrderLine>().Items.Count(l => l.PurchaseOrderId == purchaseOrder.Id) + 1;
        var line = new PurchaseOrderLine(purchaseOrder.Id, number, "Line " + number.ToString(System.Globalization.CultureInfo.InvariantCulture), quantity);
        line.AssignTenant(owner);
        line.ApplyTerms(new PurchaseOrderLineTerms { Uom = "PCE", BaseUom = "PCE", UomConversionFactor = 1m, QuantityBaseOrdered = quantity, UnitPrice = unitPrice, TaxRate = 0m, LineNetAmount = quantity * unitPrice, LineTaxAmount = 0m, LineTotalAmount = quantity * unitPrice });
        harness.Repository<PurchaseOrderLine>().Items.Add(line);
        return (purchaseOrder, line);
    }

    public void Receive(PurchaseOrder order, PurchaseOrderLine line, DateOnly date, decimal accepted, Guid? tenant = null)
    {
        var owner = tenant ?? TenantId;
        var receipt = new PurchaseReceipt(order.Id, "GR-" + Guid.NewGuid().ToString("N")[..6], date, Guid.NewGuid());
        receipt.AssignTenant(owner);
        harness.Repository<PurchaseReceipt>().Items.Add(receipt);
        var receiptLine = new PurchaseReceiptLine(receipt.Id, line.Id, accepted, accepted, 0m);
        receiptLine.AssignTenant(owner);
        harness.Repository<PurchaseReceiptLine>().Items.Add(receiptLine);
    }

    public PurchaseReturn Return(PurchaseOrder order, PurchaseOrderLine line, DateOnly date, decimal quantity, string? status = null)
    {
        var purchaseReturn = new PurchaseReturn(order.Id, order.SupplierId, "RT-" + Guid.NewGuid().ToString("N")[..6], date, Guid.NewGuid());
        purchaseReturn.AssignTenant(TenantId);
        if (status is not null)
        {
            ProcurementHarness.SetProperty(purchaseReturn, nameof(PurchaseReturn.Status), status);
        }

        harness.Repository<PurchaseReturn>().Items.Add(purchaseReturn);
        var returnLine = new PurchaseReturnLine(purchaseReturn.Id, line.Id, quantity, line.UnitPrice, quantity * line.UnitPrice);
        returnLine.AssignTenant(TenantId);
        harness.Repository<PurchaseReturnLine>().Items.Add(returnLine);
        return purchaseReturn;
    }

    public GrIrClosingRun AddRun(string period, decimal total, DateOnly end, Guid? tenant = null)
    {
        var run = new GrIrClosingRun(period, end, "EUR");
        run.AssignTenant(tenant ?? TenantId);
        run.Close(("oic", "2010", "2020"), total, total > 0m ? 1 : 0, harness.Now, null);
        harness.Repository<GrIrClosingRun>().Items.Add(run);
        return run;
    }

    public GrIrClosingLine AddRunLine(GrIrClosingRun run, PurchaseOrderLine line, decimal open)
    {
        var closingLine = new GrIrClosingLine(run.Id, line.PurchaseOrderId, line.Id);
        closingLine.AssignTenant(run.TenantId);
        closingLine.Record(null, "EUR", 1m, (10m, open, 0m, 0m, open, 0m), line.UnitPrice, open * line.UnitPrice, open * line.UnitPrice);
        harness.Repository<GrIrClosingLine>().Items.Add(closingLine);
        return closingLine;
    }
}
