// <copyright file="InvoiceBillingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceBillingTests
{
    private readonly InvoiceHarness _invoices = new();

    private SalesOrderHarness Sales => _invoices.Sales;

    [Fact]
    public void OpenOrderLines_KeepsTheOpenQuantityOfEveryLineNotFullyInvoiced()
    {
        var order = Sales.AddOrder();
        var partial = Sales.AddItem(order, "Partial", 0, quantity: 5m, unitPrice: 10m, taxRate: 8.1m, invoiced: 2m);
        partial.SetAmounts(10m, 45m);
        _ = Sales.AddItem(order, "Done", 1, quantity: 3m, invoiced: 3m);

        var drafts = InvoiceBilling.OpenOrderLines([partial, .. Sales.Items.Items.Where(i => string.Equals(i.Description, "Done", StringComparison.Ordinal))]);

        var draft = Assert.Single(drafts);
        Assert.Equal(("Partial", 3m, 10m, 8.1m, 10m), (draft.Description, draft.Quantity, draft.UnitPrice, draft.TaxRate, draft.DiscountPercentage));
        Assert.Equal(partial.Id, draft.SalesOrderItemId);
    }

    [Fact]
    public void OpenOrderLines_NullLines_Throws() =>
        Assert.Throws<ArgumentNullException>(() => InvoiceBilling.OpenOrderLines(null!));

    [Fact]
    public void DeliveryNoteLines_TakesTheOrderDiscountOnlyWhenPriceAndRateAreUnchanged()
    {
        var order = Sales.AddOrder();
        var same = Sales.AddItem(order, "Same", 0, unitPrice: 100m, taxRate: 22m);
        same.SetAmounts(10m, 90m);
        var repriced = Sales.AddItem(order, "Repriced", 1, unitPrice: 100m, taxRate: 22m);
        repriced.SetAmounts(10m, 90m);
        var note = _invoices.Delivery.AddNote(order: order.Id);
        var a = _invoices.Delivery.AddNoteItem(note, "A", 0, quantity: 2m, unitPrice: 100m, taxRate: 22m, orderItem: same.Id);
        var b = _invoices.Delivery.AddNoteItem(note, "B", 1, unitPrice: 90m, taxRate: 22m, orderItem: repriced.Id);
        var c = _invoices.Delivery.AddNoteItem(note, "C", 2);
        var d = _invoices.Delivery.AddNoteItem(note, "D", 3, orderItem: Guid.NewGuid());

        var drafts = InvoiceBilling.DeliveryNoteLines([a, b, c, d], [same, repriced]);

        Assert.Equal([10m, 0m, 0m, 0m], drafts.Select(x => x.DiscountPercentage));
        Assert.Equal([a.Id, b.Id, c.Id, d.Id], drafts.Select(x => x.DeliveryNoteItemId!.Value));
        Assert.Equal(same.Id, drafts[0].SalesOrderItemId);
        Assert.Null(drafts[2].SalesOrderItemId);
    }

    [Fact]
    public void DeliveryNoteLines_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => InvoiceBilling.DeliveryNoteLines(null!, []));
        Assert.Throws<ArgumentNullException>(() => InvoiceBilling.DeliveryNoteLines([], null!));
    }

    [Theory]
    [InlineData(30, "30")]
    [InlineData(12.5, "12.5")]
    [InlineData(12.345, "12.35")]
    [InlineData(100, "100")]
    [InlineData(0.5, "0.5")]
    public void PercentageLabel_PrintsTwoDecimalsWithoutTrailingZeros(double value, string expected) =>
        Assert.Equal(expected, InvoiceBilling.PercentageLabel(Math.Round((decimal)value, 8, MidpointRounding.ToEven)));

    [Fact]
    public async Task DownPaymentDeductions_ListsWhatIsLeftOfEveryIssuedDepositLineOldestFirst()
    {
        var order = Sales.AddOrder();
        var later = Deposit(order.Id, "INV-2", new DateOnly(2026, 5, 1));
        var earlier = Deposit(order.Id, "INV-1", new DateOnly(2026, 4, 1));
        var laterLine = _invoices.AddInvoiceItem(later, "Later", 0, unitPrice: 50m, taxRate: 22m);
        var partial = _invoices.AddInvoiceItem(earlier, "Partial", 0, unitPrice: 100m, taxRate: 22m);
        var consumed = _invoices.AddInvoiceItem(earlier, "Consumed", 1, unitPrice: 40m, taxRate: 8.1m);
        Deduct(partial, -30m);
        Deduct(consumed, -40m);
        var draftDeposit = _invoices.AddInvoice("INV-3", posted: false);
        draftDeposit.MarkDeposit();
        draftDeposit.SetSources(null, order.Id, null, null, null);
        _ = _invoices.AddInvoiceItem(draftDeposit, "Ignored", 0);
        var other = Deposit(Guid.NewGuid(), "INV-4", new DateOnly(2026, 3, 1));
        _ = _invoices.AddInvoiceItem(other, "Other order", 0);

        var drafts = await _invoices.Billing.DownPaymentDeductionsAsync(order.Id, CancellationToken.None);

        Assert.Equal([-70m, -50m], drafts.Select(d => d.UnitPrice));
        Assert.Equal([partial.Id, laterLine.Id], drafts.Select(d => d.DeductedInvoiceItemId!.Value));
        Assert.Equal(["Less: deposit invoice INV-1", "Less: deposit invoice INV-2"], drafts.Select(d => d.Description));
        Assert.All(drafts, d => Assert.Equal(1m, d.Quantity));
        Assert.Equal(22m, drafts[0].TaxRate);
    }

    [Fact]
    public async Task DownPaymentDeductions_WithoutDepositsIsEmpty() =>
        Assert.Empty(await _invoices.Billing.DownPaymentDeductionsAsync(Guid.NewGuid(), CancellationToken.None));

    [Fact]
    public async Task DeliveryNoteBilled_IsTrueForAnInvoiceOfTheNoteOrABilledLine()
    {
        var note = _invoices.Delivery.AddNote();
        var line = _invoices.Delivery.AddNoteItem(note);
        Assert.False(await _invoices.Billing.DeliveryNoteBilledAsync(note, [line], CancellationToken.None));
        Assert.False(await _invoices.Billing.DeliveryNoteBilledAsync(note, [], CancellationToken.None));

        var byLine = _invoices.AddInvoiceItem(_invoices.AddInvoice(), "Billed");
        byLine.SetSources(null, line.Id, null);
        Assert.True(await _invoices.Billing.DeliveryNoteBilledAsync(note, [line], CancellationToken.None));
        Assert.False(await _invoices.Billing.DeliveryNoteBilledAsync(note, [], CancellationToken.None));

        var other = _invoices.Delivery.AddNote("DDT-2");
        _invoices.AddInvoice("INV-X").SetSources(null, null, other.Id, null, null);
        Assert.True(await _invoices.Billing.DeliveryNoteBilledAsync(other, [], CancellationToken.None));
    }

    [Fact]
    public async Task DeliveryNoteBilled_NullArguments_Throw()
    {
        var note = _invoices.Delivery.AddNote();

        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Billing.DeliveryNoteBilledAsync(null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Billing.DeliveryNoteBilledAsync(note, null!, CancellationToken.None));
    }

    [Fact]
    public async Task RecordBilled_AddsTheQuantitiesAndMarksTheOrderBilledWhenEveryLineIsInvoiced()
    {
        var order = Sales.AddOrder();
        var first = Sales.AddItem(order, "A", 0, quantity: 4m, invoiced: 1m);
        var second = Sales.AddItem(order, "B", 1, quantity: 2m);

        await _invoices.Billing.RecordBilledAsync(
            [
                new InvoiceLineDraft("A", 2m, 1m, 22m) { SalesOrderItemId = first.Id },
                new InvoiceLineDraft("A", 1m, 1m, 22m) { SalesOrderItemId = first.Id },
                new InvoiceLineDraft("B", 2m, 1m, 22m) { SalesOrderItemId = second.Id },
                new InvoiceLineDraft("Free", 1m, 1m, 22m),
            ],
            CancellationToken.None);

        Assert.Equal((4m, 2m), (first.QuantityInvoiced, second.QuantityInvoiced));
        Assert.Equal(SalesOrder.BillingBilled, order.BillingStatus);
    }

    [Fact]
    public async Task RecordBilled_APartialBillingLeavesTheOrderPartiallyBilled()
    {
        var order = Sales.AddOrder();
        var line = Sales.AddItem(order, "A", 0, quantity: 4m);

        await _invoices.Billing.RecordBilledAsync([new InvoiceLineDraft("A", 1.00004m, 1m, 22m) { SalesOrderItemId = line.Id }], CancellationToken.None);

        Assert.Equal(1m, line.QuantityInvoiced);
        Assert.Equal(SalesOrder.BillingPartiallyBilled, order.BillingStatus);
    }

    [Fact]
    public async Task RecordBilled_WithoutOrderLinesChangesNothing()
    {
        var order = Sales.AddOrder();
        var line = Sales.AddItem(order, "A", 0);

        await _invoices.Billing.RecordBilledAsync([new InvoiceLineDraft("Free", 1m, 1m, 22m)], CancellationToken.None);

        Assert.Equal(0m, line.QuantityInvoiced);
        Assert.Equal(SalesOrder.BillingUnbilled, order.BillingStatus);
    }

    [Fact]
    public async Task RecordBilled_SkipsALineWhoseOrderIsGone()
    {
        var order = Sales.AddOrder();
        var line = Sales.AddItem(order, "A", 0, quantity: 1m);
        _ = Sales.Orders.Items.Remove(order);

        await _invoices.Billing.RecordBilledAsync([new InvoiceLineDraft("A", 1m, 1m, 22m) { SalesOrderItemId = line.Id }], CancellationToken.None);

        Assert.Equal(1m, line.QuantityInvoiced);
    }

    [Fact]
    public async Task RecordBilled_NullBilled_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Billing.RecordBilledAsync(null!, CancellationToken.None));

    private void Deduct(InvoiceItem depositLine, decimal amount)
    {
        var deduction = new InvoiceItem(Guid.NewGuid(), "Deduction", 1m, amount, depositLine.TaxRate);
        deduction.SetSources(null, null, depositLine.Id);
        deduction.SetAmounts(0m, amount);
        _invoices.InvoiceItems.Items.Add(deduction);
    }

    private Invoice Deposit(Guid orderId, string number, DateOnly date)
    {
        var deposit = _invoices.AddInvoice(number, posted: true, date: date);
        deposit.MarkDeposit();
        deposit.SetSources(null, orderId, null, null, null);
        return deposit;
    }
}
