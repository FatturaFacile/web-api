// <copyright file="InvoiceLinesAndPaymentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class InvoiceLinesAndPaymentsTests
{
    [Fact]
    public void Line_StartsWithDefaults()
    {
        var line = Line();

        Assert.Equal(("Widget", 2m, 10m, 22m, "EA", 0m), (line.Description, line.Quantity, line.UnitPrice, line.TaxRate, line.Uom, line.DiscountPercentage));
    }

    [Fact]
    public void Line_AllowsANegativeUnitPrice() =>
        Assert.Equal(-5m, new InvoiceItem(Guid.CreateVersion7(), "Deduction", 1m, -5m, 22m).UnitPrice);

    [Theory]
    [InlineData(0, 22)]
    [InlineData(1, -1)]
    [InlineData(1, 101)]
    public void Line_WithInvalidAmounts_Throws(int quantity, int taxRate) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new InvoiceItem(Guid.CreateVersion7(), "x", quantity, 1m, taxRate));

    [Fact]
    public void Line_WithoutDescription_Throws() =>
        Assert.ThrowsAny<ArgumentException>(() => new InvoiceItem(Guid.CreateVersion7(), " ", 1m, 1m, 1m));

    [Fact]
    public void Line_Setters_StoreTheirValues()
    {
        var line = Line();
        var tenant = Guid.CreateVersion7();
        var product = Guid.CreateVersion7();
        var ids = new[] { Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7() };

        line.AssignTenant(tenant);
        line.SetPosition(3);
        line.SetProduct(product);
        line.SetAmounts(10m, 18m);
        line.SetSources(ids[0], ids[1], ids[2]);
        line.SetUom(" PCE ");
        line.SetCustoms("12345678", "ch", InvoiceItem.OriginPreferential, "Made in CH");
        line.SetCompetencePeriod(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

        Assert.Equal((tenant, 3, product, 10m, 18m), (line.TenantId, line.Position, line.ProductId, line.DiscountPercentage, line.LineTotal));
        Assert.Equal((ids[0], ids[1], ids[2], "PCE"), (line.SalesOrderItemId, line.DeliveryNoteItemId, line.DeductedInvoiceItemId, line.Uom));
        Assert.Equal(("12345678", "CH", "preferential", "Made in CH"), (line.TaricCode, line.CountryOfOrigin, line.OriginType, line.MadeInLabel));
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)), (line.CompetenceStartDate, line.CompetenceEndDate));
    }

    [Fact]
    public void Line_UomFallsBackToTheDefaultAndPeriodCanBeCleared()
    {
        var line = Line();
        line.SetUom(" ");
        line.SetCompetencePeriod(null, null);

        Assert.Equal(("EA", null, null), (line.Uom, line.CompetenceStartDate, line.CompetenceEndDate));
    }

    [Fact]
    public void Line_Setters_RejectInvalidValues()
    {
        var line = Line();

        Assert.Throws<ArgumentOutOfRangeException>(() => line.SetPosition(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.SetAmounts(101m, 0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.SetAmounts(-1m, 0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.SetCustoms(null, null, "x", null));
        Assert.Throws<ArgumentException>(() => line.SetCompetencePeriod(new DateOnly(2026, 1, 1), null));
        Assert.Throws<ArgumentException>(() => line.SetCompetencePeriod(new DateOnly(2026, 2, 1), new DateOnly(2026, 1, 1)));
    }

    [Fact]
    public void Payment_StoresItsDetails()
    {
        var invoice = Guid.CreateVersion7();
        var tenant = Guid.CreateVersion7();
        var payment = new InvoicePayment(invoice, 50m, new DateOnly(2026, 3, 10));

        payment.AssignTenant(tenant);
        payment.SetDetails("MP05", "TRX", "notes");

        Assert.Equal((invoice, 50m, new DateOnly(2026, 3, 10), "payment", tenant), (payment.InvoiceId, payment.Amount, payment.PaidAt, payment.Type, payment.TenantId));
        Assert.Equal(("MP05", "TRX", "notes"), (payment.PaymentMethod, payment.Reference, payment.Notes));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Payment_WithANonPositiveAmount_Throws(int amount) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new InvoicePayment(Guid.CreateVersion7(), amount, new DateOnly(2026, 1, 1)));

    [Theory]
    [InlineData(InvoiceTypes.Proforma, "proforma")]
    [InlineData(InvoiceTypes.CreditNote, "credit_note")]
    [InlineData(InvoiceTypes.Standard, "invoice")]
    [InlineData(InvoiceTypes.SdiElectronic, "invoice")]
    [InlineData(InvoiceTypes.ChQrBill, "invoice")]
    public void Types_MapToTheirNumberingSeries(string type, string expected) =>
        Assert.Equal(expected, InvoiceTypes.SeriesOf(type));

    [Fact]
    public void Types_ListsTheFiveTypes() => Assert.Equal(5, InvoiceTypes.All.Count);

    [Theory]
    [InlineData(InvoiceStatuses.Draft, InvoiceStatuses.Approved, true)]
    [InlineData(InvoiceStatuses.Draft, InvoiceStatuses.Posted, true)]
    [InlineData(InvoiceStatuses.Approved, InvoiceStatuses.Posted, true)]
    [InlineData(InvoiceStatuses.Approved, InvoiceStatuses.Draft, false)]
    [InlineData(InvoiceStatuses.Posted, InvoiceStatuses.Draft, false)]
    public void Statuses_MachineAllowsOnlyForwardMoves(string from, string to, bool allowed) =>
        Assert.Equal(allowed, InvoiceStatuses.Machine.Allows(from, to));

    [Fact]
    public void SalesOrder_RecordBilling_FollowsTheInvoicedQuantities()
    {
        var order = new SalesOrder(Guid.CreateVersion7(), "SO-1", new DateOnly(2026, 1, 1), "EUR");
        var open = new SalesOrderItem(order.Id, "A", 2m, 1m, 22m);
        var partial = new SalesOrderItem(order.Id, "B", 2m, 1m, 22m);
        partial.SetFulfillment(0m, 0m, 1m);
        var done = new SalesOrderItem(order.Id, "C", 2m, 1m, 22m);
        done.SetFulfillment(0m, 0m, 2m);

        order.RecordBilling([open]);
        var unbilled = order.BillingStatus;
        order.RecordBilling([open, partial]);
        var partially = order.BillingStatus;
        order.RecordBilling([done]);
        var billed = order.BillingStatus;
        order.RecordBilling([]);

        Assert.Equal((SalesOrder.BillingUnbilled, SalesOrder.BillingPartiallyBilled, SalesOrder.BillingBilled), (unbilled, partially, billed));
        Assert.Equal(SalesOrder.BillingUnbilled, order.BillingStatus);
        Assert.Throws<ArgumentNullException>(() => order.RecordBilling(null!));
    }

    private static InvoiceItem Line() => new(Guid.CreateVersion7(), "Widget", 2m, 10m, 22m);
}
