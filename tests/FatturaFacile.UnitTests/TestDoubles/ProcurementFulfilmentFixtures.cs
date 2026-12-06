// <copyright file="ProcurementFulfilmentFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Builders shared by the fulfilment tests: orders in a status with their lines, and confirmations.
/// </summary>
public static class ProcurementFulfilmentFixtures
{
    public static PurchaseOrder AddFulfilmentOrder(this ProcurementHarness harness, string status = PurchaseOrderStatus.Approved, string? due = "2026-12-20", Guid? creator = null, Action<Supplier>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(harness);
        var supplier = harness.AddSupplier("SUP-" + (harness.Repository<Supplier>().Items.Count + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), configure: configure);
        var order = harness.AddOrder(supplier.Id, "PO-" + (harness.Repository<PurchaseOrder>().Items.Count + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), "2026-12-01", due);
        order.MirrorPoNumber();
        ProcurementHarness.ForceStatus(order, status);
        if (creator is { } user)
        {
            order.StampCreated(harness.Now, user);
        }

        return order;
    }

    public static PurchaseOrderLine AddFulfilmentLine(this ProcurementHarness harness, PurchaseOrder order, decimal quantity = 10m, decimal unitPrice = 5m, string? expected = "2026-12-10")
    {
        ArgumentNullException.ThrowIfNull(harness);
        return harness.AddOrderLine(order, quantity, unitPrice, l => l.SetExpectedDelivery(expected is null ? null : TestDays.Of(expected)));
    }

    public static PurchaseOrderConfirmation AddConfirmation(this ProcurementHarness harness, PurchaseOrder order, string number = "C-1", string reviewStatus = ConfirmationReviewStatuses.Pending, params (PurchaseOrderLine Line, decimal Quantity, decimal Price, string? Day)[] lines)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(order);
        var confirmation = new PurchaseOrderConfirmation(order.Id, number, TestDays.Of("2026-12-02"));
        confirmation.AssignTenant(harness.Tenant);
        if (string.Equals(reviewStatus, ConfirmationReviewStatuses.Pending, StringComparison.Ordinal))
        {
            confirmation.Assess(hasVariance: true, requiresReview: true, 0m, 0m, null);
        }
        else if (string.Equals(reviewStatus, ConfirmationReviewStatuses.Rejected, StringComparison.Ordinal))
        {
            confirmation.Reject(null, harness.Now, "No");
        }

        harness.Repository<PurchaseOrderConfirmation>().Items.Add(confirmation);
        foreach (var (line, quantity, price, day) in lines)
        {
            var row = new PurchaseOrderConfirmationLine(confirmation.Id, line.Id, line.QuantityOrdered, quantity, line.UnitPrice, price);
            row.AssignTenant(harness.Tenant);
            row.ApplyVariance(new ConfirmationLineVariance(null, day is null ? null : TestDays.Of(day), quantity - line.QuantityOrdered, quantity - line.QuantityOrdered, price - line.UnitPrice, 0m, 0m, 0, null));
            harness.Repository<PurchaseOrderConfirmationLine>().Items.Add(row);
        }

        return confirmation;
    }

    public static PurchaseReceipt AddPurchaseReceipt(this ProcurementHarness harness, PurchaseOrder order, string number = "RCV-1", string day = "2026-12-02")
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(order);
        var receipt = new PurchaseReceipt(order.Id, number, TestDays.Of(day), harness.ActingUser);
        receipt.AssignTenant(harness.Tenant);
        harness.Repository<PurchaseReceipt>().Items.Add(receipt);
        return receipt;
    }

    public static PurchaseReceiptLine AddPurchaseReceiptLine(this ProcurementHarness harness, PurchaseReceipt receipt, PurchaseOrderLine line, decimal received = 10m, decimal accepted = 10m, decimal rejected = 0m)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(line);
        var row = new PurchaseReceiptLine(receipt.Id, line.Id, received, accepted, rejected);
        row.AssignTenant(harness.Tenant);
        harness.Repository<PurchaseReceiptLine>().Items.Add(row);
        return row;
    }

    public static PurchaseOrderReminder AddReminder(this ProcurementHarness harness, PurchaseOrder order, int level = 1, string sentAt = "2026-12-01")
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(order);
        var reminder = new PurchaseOrderReminder(order.Id, level, "email", PurchaseOrderReminder.AutoTrigger, 3, "[]", "REM-" + level.ToString(System.Globalization.CultureInfo.InvariantCulture));
        reminder.AssignTenant(harness.Tenant);
        reminder.Record(TestDays.Of(sentAt).ToDateTime(new TimeOnly(9, 0), DateTimeKind.Utc), null);
        harness.Repository<PurchaseOrderReminder>().Items.Add(reminder);
        return reminder;
    }

    public static PurchaseOrderDispatch AddDispatch(this ProcurementHarness harness, PurchaseOrder order, string channel = "email", string sentAt = "2026-12-01")
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(order);
        var dispatch = new PurchaseOrderDispatch(order.Id, channel, "REF-" + channel, TestDays.Of(sentAt).ToDateTime(new TimeOnly(9, 0), DateTimeKind.Utc));
        dispatch.AssignTenant(harness.Tenant);
        harness.Repository<PurchaseOrderDispatch>().Items.Add(dispatch);
        return dispatch;
    }

    public static (PurchaseReceipt Receipt, IReadOnlyList<PurchaseReceiptLine> Lines) AddInspectionReceipt(this ProcurementHarness harness, PurchaseOrder order, PurchaseOrderLine line, string number = "RCV-INS", params decimal[] accepted)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(line);
        var receipt = harness.AddPurchaseReceipt(order, number);
        receipt.Describe(null, null, inspectionRequired: true, null, null);
        var quantities = accepted.Length == 0 ? [10m] : accepted;
        var rows = new List<PurchaseReceiptLine>();
        foreach (var quantity in quantities)
        {
            var row = harness.AddPurchaseReceiptLine(receipt, line, quantity, quantity, 0m);
            row.Value(5m, inspectionRequired: true);
            rows.Add(row);
        }

        return (receipt, rows);
    }

    public static PurchaseReturn AddPurchaseReturn(this ProcurementHarness harness, PurchaseOrder order, PurchaseOrderLine line, bool credit = true, string number = "RTV-1")
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(line);
        var purchaseReturn = new PurchaseReturn(order.Id, order.SupplierId, number, TestDays.Of("2026-12-03"), harness.ActingUser);
        purchaseReturn.AssignTenant(harness.Tenant);
        purchaseReturn.Open(credit, null, "Damaged", null, harness.Now);
        purchaseReturn.SetTotal(10m);
        harness.Repository<PurchaseReturn>().Items.Add(purchaseReturn);
        var row = new PurchaseReturnLine(purchaseReturn.Id, line.Id, 2m, 5m, 10m);
        row.AssignTenant(harness.Tenant);
        harness.Repository<PurchaseReturnLine>().Items.Add(row);
        return purchaseReturn;
    }

    public static PassiveInvoice AddSupplierDocument(this ProcurementHarness harness, Guid supplierId, string documentType = "TD04", string number = "CN-100")
    {
        ArgumentNullException.ThrowIfNull(harness);
        var invoice = new PassiveInvoice(supplierId, number, TestDays.Of("2026-12-04"));
        invoice.AssignTenant(harness.Tenant);
        invoice.SetKind(documentType, "EUR");
        harness.Repository<PassiveInvoice>().Items.Add(invoice);
        return invoice;
    }
}
