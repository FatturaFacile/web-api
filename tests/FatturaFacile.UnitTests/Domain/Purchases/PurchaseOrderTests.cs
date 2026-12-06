// <copyright file="PurchaseOrderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class PurchaseOrderTests
{
    private static readonly DateOnly Day = new(2026, 3, 1);

    [Fact]
    public void New_StartsAsADraftWithTheStoredDefaults()
    {
        var supplier = Guid.NewGuid();

        var order = new PurchaseOrder(supplier, " PO-2026-0001 ", Day, " EUR ");

        Assert.Equal((supplier, "PO-2026-0001", Day, "EUR"), (order.SupplierId, order.OrderNumber, order.Date, order.Currency));
        Assert.Equal((PurchaseOrderStatus.Draft, "standard", 1m), (order.Status, order.OrderType, order.ExchangeRate));
        Assert.Null(order.TenantId);
        Assert.Null(order.PurchaseRequestId);
        Assert.Null(order.DeliveryDueDate);
        Assert.Null(order.Notes);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void New_RequiresANumber(string number) =>
        Assert.Throws<ArgumentException>(() => new PurchaseOrder(Guid.NewGuid(), number, Day, "EUR"));

    [Fact]
    public void New_RejectsANumberThatIsTooLong() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PurchaseOrder(Guid.NewGuid(), new string('x', 256), Day, "EUR"));

    [Theory]
    [InlineData("EU")]
    [InlineData("EURO")]
    public void New_RequiresAThreeCharacterCurrency(string currency) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PurchaseOrder(Guid.NewGuid(), "PO-1", Day, currency));

    [Fact]
    public void New_RejectsABlankCurrency() =>
        Assert.Throws<ArgumentException>(() => new PurchaseOrder(Guid.NewGuid(), "PO-1", Day, " "));

    [Fact]
    public void Header_SettersChangeTheFields()
    {
        var order = NewOrder();
        var supplier = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        order.ChangeSupplier(supplier);
        order.ChangeDate(Day.AddDays(1));
        order.ChangeCurrency("CHF");
        order.SetDeliveryDueDate(Day.AddDays(30));
        order.SetNotes("  note  ");
        order.AssignTenant(tenant);

        Assert.Equal((supplier, Day.AddDays(1), "CHF", Day.AddDays(30), "note", tenant), (order.SupplierId, order.Date, order.Currency, order.DeliveryDueDate, order.Notes, order.TenantId));
        order.SetNotes(" ");
        Assert.Null(order.Notes);
    }

    [Fact]
    public void SetTotals_MirrorsTheThreeLegacyColumns()
    {
        var order = NewOrder();

        order.SetTotals(100m, 22m, 122m);

        Assert.Equal((100m, 22m, 122m), (order.TotalNet, order.TotalTax, order.TotalGross));
        Assert.Equal((100m, 22m, 122m), (order.NetAmount, order.TaxAmount, order.TotalAmount));
    }

    [Fact]
    public void ChangeStatus_FollowsTheMachine()
    {
        var order = NewOrder();

        order.ChangeStatus(PurchaseOrderStatus.Approved);

        Assert.Equal(PurchaseOrderStatus.Approved, order.Status);
        var failure = Assert.Throws<BusinessRuleViolationException>(() => order.ChangeStatus(PurchaseOrderStatus.Draft));
        Assert.Equal(PurchaseOrder.InvalidStatusTransitionCode, failure.Code);
        Assert.Throws<ArgumentNullException>(() => order.ChangeStatus(null!));
    }

    [Fact]
    public void Send_MovesADraftToSent()
    {
        var order = NewOrder();

        order.Send();

        Assert.Equal(PurchaseOrderStatus.Sent, order.Status);
        var cancelled = NewOrder();
        cancelled.ChangeStatus(PurchaseOrderStatus.Cancelled);
        Assert.Throws<BusinessRuleViolationException>(cancelled.Send);
    }

    [Fact]
    public void RecordReceipt_AFullyReceivedOrderBecomesReceived()
    {
        var order = NewOrder();
        order.Send();
        var line = Line(order, 2m);
        line.Receive(2m);

        order.RecordReceipt([line]);

        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
    }

    [Fact]
    public void RecordReceipt_AnOpenQuantityLeavesItPartiallyReceived()
    {
        var order = NewOrder();
        order.Send();
        var line = Line(order, 2m);
        line.Receive(1m);

        order.RecordReceipt([line]);

        Assert.Equal(PurchaseOrderStatus.PartiallyReceived, order.Status);
        Assert.Throws<ArgumentNullException>(() => order.RecordReceipt(null!));
    }

    private static PurchaseOrderItem Line(PurchaseOrder order, decimal quantity) => new(order.Id, "Goods", quantity, 10m, 22m);

    private static PurchaseOrder NewOrder() => new(Guid.NewGuid(), "PO-1", Day, "EUR");
}
