// <copyright file="PurchaseOrderHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Purchases.Orders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.Orders;

public sealed class PurchaseOrderHandlersTests
{
    private readonly PurchasesHarness _purchases = new();

    [Fact]
    public async Task Save_Create_NumbersTheOrderStoresItsLinesAndRecordsTheEvent()
    {
        var supplier = _purchases.AddSupplier("Acme");
        var command = new SavePurchaseOrderCommand
        {
            SupplierId = Set<Guid?>(supplier.Id),
            Date = Set<DateOnly?>(new DateOnly(2026, 3, 1)),
            Currency = Set<string?>("CHF"),
            DeliveryDueDate = Set<DateOnly?>(new DateOnly(2026, 4, 1)),
            Notes = Set<string?>("note"),
            Items = Set<IReadOnlyList<PurchaseOrderLineInput>?>([PurchasesHarness.Line(quantity: 2m, unitPrice: 10m, taxRate: 0m)]),
        };

        var dto = await _purchases.SaveHandler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_purchases.Orders.Added);
        Assert.Equal("purchase_order-2026-0001", stored.OrderNumber);
        Assert.Equal(PurchaseOrderStatus.Draft, stored.Status);
        Assert.Equal(("CHF", 20m), (stored.Currency, stored.TotalNet));
        Assert.Equal(("note", new DateOnly(2026, 4, 1)), (stored.Notes, stored.DeliveryDueDate));
        Assert.Equal(stored.Id, dto.Id);
        Assert.Single(dto.Items!);
        Assert.Equal("Acme", dto.Supplier!.Name);
        _purchases.Events.Verify(e => e.RecordAsync(DocumentTypes.PurchaseOrder, stored.Id, "created", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _purchases.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_Update_ChangesTheSuppliedHeaderFieldsAndKeepsTheLines()
    {
        var order = _purchases.AddOrder();
        _ = _purchases.AddItem(order, "Kept");
        var supplier = Guid.NewGuid();
        var command = new SavePurchaseOrderCommand(order.Id)
        {
            SupplierId = Set<Guid?>(supplier),
            Date = Set<DateOnly?>(new DateOnly(2026, 7, 1)),
            Currency = Set<string?>("USD"),
            DeliveryDueDate = Set<DateOnly?>(new DateOnly(2026, 8, 1)),
            Notes = Set<string?>("changed"),
        };

        var dto = await _purchases.SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal((supplier, new DateOnly(2026, 7, 1), "USD", new DateOnly(2026, 8, 1), "changed"), (order.SupplierId, order.Date, order.Currency, order.DeliveryDueDate, order.Notes));
        Assert.Equal(["Kept"], dto.Items!.Select(i => i.Description));
        _purchases.Events.Verify(e => e.RecordAsync(DocumentTypes.PurchaseOrder, order.Id, "updated", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_Update_WithoutFieldsChangesNothing()
    {
        var order = _purchases.AddOrder(status: PurchaseOrderStatus.Sent);

        var dto = await _purchases.SaveHandler().Handle(new SavePurchaseOrderCommand(order.Id), CancellationToken.None);

        Assert.Equal((PurchaseOrderStatus.Sent, "EUR"), (dto.Status, dto.Currency));
    }

    [Fact]
    public async Task Save_Update_WithItemsReplacesTheLinesAndTheTotals()
    {
        var order = _purchases.AddOrder();
        _ = _purchases.AddItem(order, "Stale");
        var command = new SavePurchaseOrderCommand(order.Id) { Items = Set<IReadOnlyList<PurchaseOrderLineInput>?>([PurchasesHarness.Line(3m, 10m, 0m, "Fresh")]) };

        var dto = await _purchases.SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal(["Fresh"], dto.Items!.Select(i => i.Description));
        Assert.Equal(30m, order.TotalNet);
    }

    [Fact]
    public async Task Save_Update_OfALockedOrderIsRefused()
    {
        var order = _purchases.AddOrder(status: PurchaseOrderStatus.Approved);

        await Assert.ThrowsAsync<RequestValidationException>(() => _purchases.SaveHandler().Handle(new SavePurchaseOrderCommand(order.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Save_Update_OfAMissingOrderIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _purchases.SaveHandler().Handle(new SavePurchaseOrderCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Save_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _purchases.SaveHandler().Handle(null!, CancellationToken.None));

    [Theory]
    [InlineData(PurchaseOrderStatus.Draft)]
    [InlineData(PurchaseOrderStatus.Approved)]
    public async Task Confirm_MovesTheOrderToSentAndRecordsTheEvent(string status)
    {
        var order = _purchases.AddOrder(status: status);

        var dto = await _purchases.ConfirmHandler().Handle(new ConfirmPurchaseOrderCommand(order.Id), CancellationToken.None);

        Assert.Equal(PurchaseOrderStatus.Sent, dto.Status);
        _purchases.Events.Verify(e => e.RecordAsync(DocumentTypes.PurchaseOrder, order.Id, "confirmed", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _purchases.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Confirm_ASentOrderIsRefused()
    {
        var order = _purchases.AddOrder(status: PurchaseOrderStatus.Sent);

        await Assert.ThrowsAsync<RequestValidationException>(() => _purchases.ConfirmHandler().Handle(new ConfirmPurchaseOrderCommand(order.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Confirm_MissingOrNullRequest_Fails()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _purchases.ConfirmHandler().Handle(new ConfirmPurchaseOrderCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _purchases.ConfirmHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Get_ReturnsTheOrderWithItsSupplierAndLines()
    {
        var supplier = _purchases.AddSupplier("Acme");
        var order = _purchases.AddOrder(supplier: supplier.Id);
        _ = _purchases.AddItem(order);
        var handler = new GetPurchaseOrderQueryHandler(_purchases.Orders, _purchases.OrderAssembler);

        var dto = await handler.Handle(new GetPurchaseOrderQuery(order.Id), CancellationToken.None);

        Assert.Equal("Acme", dto.Supplier!.Name);
        Assert.Single(dto.Items!);
    }

    [Fact]
    public async Task Get_MissingOrNullRequest_Fails()
    {
        var handler = new GetPurchaseOrderQueryHandler(_purchases.Orders, _purchases.OrderAssembler);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetPurchaseOrderQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void Confirm_TheMachineRejectsAnImpossibleTransition()
    {
        var order = _purchases.AddOrder(status: PurchaseOrderStatus.Cancelled);

        Assert.Throws<BusinessRuleViolationException>(order.Send);
    }

    private static Optional<T> Set<T>(T value) => new(value);
}
