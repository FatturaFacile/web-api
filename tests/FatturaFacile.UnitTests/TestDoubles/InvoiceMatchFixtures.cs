// <copyright file="InvoiceMatchFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Seeds the orders, receipts and supplier invoices of the invoice matching tests into a <see cref="ProcurementHarness"/>.
/// </summary>
/// <param name="harness">The harness.</param>
public sealed class InvoiceMatchFixtures(ProcurementHarness harness)
{
    /// <summary>
    /// Adds a supplier with a sent order of one line.
    /// </summary>
    /// <param name="quantity">The ordered quantity.</param>
    /// <param name="unitPrice">The unit price.</param>
    /// <returns>The supplier, the order and its line.</returns>
    public (Guid Supplier, PurchaseOrder Order, PurchaseOrderLine Line) AddOrder(decimal quantity = 10m, decimal unitPrice = 5m)
    {
        var supplier = harness.AddSupplier("SUP-" + Guid.NewGuid().ToString("N")[..6]);
        var order = harness.AddOrder(supplier.Id, "PO-" + Guid.NewGuid().ToString("N")[..6], "2026-12-01", "2026-12-10", PurchaseOrderStatus.Sent);
        var line = harness.AddOrderLine(order, quantity, unitPrice);
        order.SetTotals(quantity * unitPrice, 0m, quantity * unitPrice);
        return (supplier.Id, order, line);
    }

    /// <summary>
    /// Adds a goods receipt of accepted goods against an order line.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="line">The order line.</param>
    /// <param name="accepted">The accepted quantity.</param>
    /// <returns>The receipt.</returns>
    public PurchaseReceipt AddReceipt(PurchaseOrder order, PurchaseOrderLine line, decimal accepted)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(line);
        var receipt = new PurchaseReceipt(order.Id, "GR-" + Guid.NewGuid().ToString("N")[..6], new DateOnly(2026, 12, 2), harness.ActingUser);
        receipt.AssignTenant(harness.Tenant);
        harness.Repository<PurchaseReceipt>().Items.Add(receipt);
        var receiptLine = new PurchaseReceiptLine(receipt.Id, line.Id, accepted, accepted, 0m);
        receiptLine.AssignTenant(harness.Tenant);
        harness.Repository<PurchaseReceiptLine>().Items.Add(receiptLine);
        return receipt;
    }

    /// <summary>
    /// Adds a supplier invoice of one line.
    /// </summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="quantity">The invoiced quantity.</param>
    /// <param name="unitPrice">The unit price.</param>
    /// <param name="documentType">The document type ("TD01" for an invoice, "TD04" for a credit note).</param>
    /// <returns>The invoice and its line.</returns>
    public (PassiveInvoice Invoice, PassiveInvoiceLine Line) AddInvoice(Guid supplierId, decimal quantity = 10m, decimal unitPrice = 5m, string documentType = "TD01")
    {
        var net = quantity * unitPrice;
        var invoice = new PassiveInvoice(supplierId, "INV-" + Guid.NewGuid().ToString("N")[..6], new DateOnly(2026, 12, 3));
        invoice.AssignTenant(harness.Tenant);
        invoice.SetKind(documentType, "EUR");
        invoice.SetAmounts(net * 1.22m, net, net * 0.22m, 0m, 0m, 0m);
        harness.Repository<PassiveInvoice>().Items.Add(invoice);
        var line = new PassiveInvoiceLine(invoice.Id, 1, "Line 1", unitPrice, net, 22m);
        line.AssignTenant(harness.Tenant);
        line.SetDetails(quantity, "pz", null);
        harness.Repository<PassiveInvoiceLine>().Items.Add(line);
        return (invoice, line);
    }
}
