// <copyright file="ProcurementInsightsFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Seeds the documents that the analytics, the document flow, the price checks and the SRM dashboard read.
/// </summary>
public static class ProcurementInsightsFixtures
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A test builder with optional knobs.")]
    public static PurchaseOrder AddCommittedOrder(this ProcurementHarness harness, Guid supplierId, string number, string date, decimal net, string status = PurchaseOrderStatus.Approved, decimal rate = 1m, Guid? costCenter = null, string? due = null)
    {
        ArgumentNullException.ThrowIfNull(harness);
        var order = harness.AddOrder(supplierId, number, date, due);
        order.MirrorPoNumber();
        order.SetTotals(net, 0m, net);
        order.SetExchange(rate, null, null);
        order.SetDimensions(null, null, costCenter, null);
        ProcurementHarness.ForceStatus(order, status);
        return order;
    }

    public static PurchaseOrderLine AddPricedLine(this ProcurementHarness harness, PurchaseOrder order, decimal quantity, decimal unitPrice, decimal? listPrice = null, Guid? catalogId = null, string? description = null)
    {
        ArgumentNullException.ThrowIfNull(harness);
        return harness.AddOrderLine(order, quantity, unitPrice, line =>
        {
            var net = decimal.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero);
            line.ApplyTerms(new PurchaseOrderLineTerms
            {
                Uom = "PCE",
                BaseUom = "PCE",
                UomConversionFactor = 1m,
                QuantityBaseOrdered = quantity,
                UnitPrice = unitPrice,
                ListUnitPrice = listPrice,
                TaxRate = 0m,
                LineNetAmount = net,
                LineTaxAmount = 0m,
                LineTotalAmount = net,
            });
            line.LinkSources(catalogId, null);
            if (description is not null)
            {
                ProcurementHarness.SetProperty(line, nameof(PurchaseOrderLine.Description), description);
            }
        });
    }

    public static PassiveInvoice AddInvoiceDocument(this ProcurementHarness harness, Guid supplierId, string number = "INV-1", string date = "2026-12-01", decimal total = 100m, string? xml = null, Guid? orderId = null)
    {
        ArgumentNullException.ThrowIfNull(harness);
        var invoice = new PassiveInvoice(supplierId, number, TestDays.Of(date));
        invoice.AssignTenant(harness.Tenant);
        invoice.SetKind("TD01", "EUR");
        invoice.SetAmounts(total, total, 0m, 0m, 0m, 0m);
        invoice.SetSource("hash-" + number, "invoice.xml", xml, null);
        if (orderId is { } order)
        {
            invoice.LinkPurchaseOrder(order);
        }

        harness.Repository<PassiveInvoice>().Items.Add(invoice);
        return invoice;
    }

    public static InvoiceMatchingRun AddMatchRun(this ProcurementHarness harness, PassiveInvoice invoice, PurchaseOrder? order, string status = InvoiceMatchStatuses.Matched, bool current = true, decimal variance = 0m, DateTime? at = null)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(invoice);
        var moment = at ?? harness.Now;
        var run = new InvoiceMatchingRun(invoice.Id, InvoiceMatchTypes.ThreeWay, status, moment);
        run.AssignTenant(harness.Tenant);
        run.Describe(order?.Id, invoice.SupplierId, MatchTriggers.Manual, ("none", null), null);
        run.Measure(new InvoiceMatchFigures(0m, 0m, 0m, variance, 0m, 0m, 0m, 1, 0, "EUR"), null, null, moment);
        if (!current)
        {
            run.Supersede();
        }

        harness.Repository<InvoiceMatchingRun>().Items.Add(run);
        return run;
    }

    public static InvoiceMatchLine AddMatchLine(this ProcurementHarness harness, InvoiceMatchingRun run, PurchaseOrderLine line, decimal invoiced)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(line);
        var match = new InvoiceMatchLine(run.Id, 1, InvoiceMatchLineStatuses.Matched);
        match.AssignTenant(harness.Tenant);
        match.Link(null, line.Id, "match");
        match.Record(new InvoiceMatchLineFigures(true, line.QuantityOrdered, 0m, 0m, invoiced, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m), null, null);
        harness.Repository<InvoiceMatchLine>().Items.Add(match);
        return match;
    }

    public static Rfq AddRfqDocument(this ProcurementHarness harness, string number, string status, string deadline = "2026-12-10", Guid? requisitionId = null, Guid? orderId = null)
    {
        ArgumentNullException.ThrowIfNull(harness);
        var rfq = new Rfq(number, "Title " + number);
        rfq.AssignTenant(harness.Tenant);
        rfq.SetOrigin(requisitionId, null);
        ProcurementHarness.SetProperty(rfq, nameof(Rfq.Status), status);
        ProcurementHarness.SetProperty(rfq, nameof(Rfq.ResponseDeadline), TestDays.Of(deadline));
        ProcurementHarness.SetProperty(rfq, nameof(Rfq.PurchaseOrderId), orderId);
        harness.Repository<Rfq>().Items.Add(rfq);
        return rfq;
    }

    public static DocumentFlowScenario AddFlow(this ProcurementHarness harness)
    {
        ArgumentNullException.ThrowIfNull(harness);
        var supplier = harness.AddSupplier("FLOW", "Flow supplier");
        var requisition = harness.AddRequisition(status: RequisitionStatuses.Approved);
        requisition.SetTotal(250m);
        var rfq = harness.AddRfqDocument("RFQ-1", RfqStatuses.Awarded, requisitionId: requisition.Id);
        var contract = harness.AddContract(supplier.Id);
        var order = harness.AddCommittedOrder(supplier.Id, "PO-1", "2026-12-01", 100m);
        order.LinkRfq(rfq.Id);
        order.LinkSources(contract.Id, requisition.Id);
        ProcurementHarness.SetProperty(rfq, nameof(Rfq.PurchaseOrderId), order.Id);
        var line = harness.AddPricedLine(order, 10m, 10m);
        var receipt = harness.AddPurchaseReceipt(order, "RCV-1");
        _ = harness.AddPurchaseReceiptLine(receipt, line, 6m, 6m, 0m);
        var invoice = harness.AddInvoiceDocument(supplier.Id, "INV-1", "2026-12-05", 100m, orderId: order.Id);
        var run = harness.AddMatchRun(invoice, order);
        _ = harness.AddMatchLine(run, line, 4m);
        var purchaseReturn = harness.AddPurchaseReturn(order, line);
        var credit = harness.AddSupplierDocument(supplier.Id, "TD04", "CN-1");
        purchaseReturn.RecordCreditNote(credit.Id, "CN-1");
        return new DocumentFlowScenario(supplier, requisition, rfq, contract, order, line, receipt, invoice, run, purchaseReturn, credit);
    }
}
