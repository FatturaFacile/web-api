// <copyright file="ReceiveGoodsCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Purchases.GoodsReceipts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.GoodsReceipts;

public sealed class ReceiveGoodsCommandHandlerTests
{
    private readonly PurchasesHarness _purchases = new();

    [Fact]
    public async Task Receive_WithoutLines_ReceivesEveryOpenQuantity()
    {
        var order = _purchases.AddOrder(status: PurchaseOrderStatus.Sent);
        var first = _purchases.AddItem(order, "First", 0, quantity: 5m, unitPrice: 2m);
        var second = _purchases.AddItem(order, "Second", 1, quantity: 3m, unitPrice: 4m, received: 1m);

        var dto = await _purchases.ReceiveHandler().Handle(new ReceiveGoodsCommand(order.Id, Lines: null, Date: null, Notes: " box "), CancellationToken.None);

        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
        _purchases.Academy.Verify(a => a.PublishAsync(AcademyErpEvents.GoodsReceived, It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        Assert.Equal((5m, 3m), (first.QuantityReceived, second.QuantityReceived));
        var receipt = Assert.Single(_purchases.Receipts.Added);
        Assert.Equal(("goods_receipt-2026-0001", order.Id, "box", SalesFixtures.Today), (receipt.ReceiptNumber, receipt.PurchaseOrderId, receipt.Notes, receipt.Date));
        Assert.Equal(order.SupplierId, receipt.SupplierId);
        var byQuantity = dto.Items!.OrderBy(i => i.Quantity).ToList();
        Assert.Equal([2m, 5m], byQuantity.Select(i => i.Quantity));
        Assert.Equal([4m, 2m], byQuantity.Select(i => i.UnitCost));
        Assert.Equal([first.Id, second.Id], _purchases.ReceiptItems.Added.Select(i => i.PurchaseOrderItemId));
        Assert.All(_purchases.ReceiptItems.Added, i => Assert.Equal(_purchases.TenantId, i.TenantId));
        _purchases.Events.Verify(e => e.RecordAsync(DocumentTypes.PurchaseOrder, order.Id, "goods_received", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _purchases.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Receive_EmptyLines_AlsoReceivesEveryOpenQuantity()
    {
        var order = _purchases.AddOrder(status: PurchaseOrderStatus.Approved);
        _ = _purchases.AddItem(order, quantity: 2m);

        _ = await _purchases.ReceiveHandler().Handle(new ReceiveGoodsCommand(order.Id, new Dictionary<string, decimal>(StringComparer.Ordinal), Date: null, Notes: null), CancellationToken.None);

        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
    }

    [Fact]
    public async Task Receive_PartialQuantities_LeaveTheOrderPartiallyReceivedAndTheDateIsKept()
    {
        var order = _purchases.AddOrder(status: PurchaseOrderStatus.Confirmed);
        var first = _purchases.AddItem(order, "First", 0, quantity: 5m);
        var second = _purchases.AddItem(order, "Second", 1, quantity: 3m);
        var lines = new Dictionary<string, decimal>(StringComparer.Ordinal) { [first.Id.ToString()] = 2.5m };
        var date = new DateOnly(2026, 6, 1);

        var dto = await _purchases.ReceiveHandler().Handle(new ReceiveGoodsCommand(order.Id, lines, date, Notes: null), CancellationToken.None);

        Assert.Equal(PurchaseOrderStatus.PartiallyReceived, order.Status);
        Assert.Equal((2.5m, 0m), (first.QuantityReceived, second.QuantityReceived));
        Assert.Equal(date, dto.Date);
        Assert.Single(dto.Items!);
    }

    [Fact]
    public async Task Receive_ASecondReceiptCompletesAPartiallyReceivedOrder()
    {
        var order = _purchases.AddOrder(status: PurchaseOrderStatus.PartiallyReceived);
        _ = _purchases.AddItem(order, quantity: 4m, received: 1m);

        _ = await _purchases.ReceiveHandler().Handle(new ReceiveGoodsCommand(order.Id, Lines: null, Date: null, Notes: null), CancellationToken.None);

        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
    }

    [Fact]
    public async Task Receive_AQuantityAboveTheOpenOneIsRefused()
    {
        var order = _purchases.AddOrder(status: PurchaseOrderStatus.Sent);
        var item = _purchases.AddItem(order, "Paper", quantity: 2m);
        var lines = new Dictionary<string, decimal>(StringComparer.Ordinal) { [item.Id.ToString()] = 3m };

        var failure = await Assert.ThrowsAsync<RequestValidationException>(() => _purchases.ReceiveHandler().Handle(new ReceiveGoodsCommand(order.Id, lines, Date: null, Notes: null), CancellationToken.None));

        Assert.Contains("lines", failure.Errors.Keys);
        Assert.Contains("Paper", failure.Errors["lines"][0], StringComparison.Ordinal);
        Assert.Empty(_purchases.Receipts.Added);
    }

    [Fact]
    public async Task Receive_LinesThatMatchNothingAreRefused()
    {
        var order = _purchases.AddOrder(status: PurchaseOrderStatus.Sent);
        var item = _purchases.AddItem(order, quantity: 2m);
        var lines = new Dictionary<string, decimal>(StringComparer.Ordinal)
        {
            ["not-a-guid"] = 1m,
            [Guid.NewGuid().ToString()] = 1m,
            [item.Id.ToString()] = 0m,
        };

        var failure = await Assert.ThrowsAsync<RequestValidationException>(() => _purchases.ReceiveHandler().Handle(new ReceiveGoodsCommand(order.Id, lines, Date: null, Notes: null), CancellationToken.None));

        Assert.Equal("There is nothing left to receive.", failure.Errors["lines"][0]);
    }

    [Fact]
    public async Task Receive_AFullyReceivedOrderHasNothingLeft()
    {
        var order = _purchases.AddOrder(status: PurchaseOrderStatus.PartiallyReceived);
        _ = _purchases.AddItem(order, quantity: 2m, received: 2m);

        await Assert.ThrowsAsync<RequestValidationException>(() => _purchases.ReceiveHandler().Handle(new ReceiveGoodsCommand(order.Id, Lines: null, Date: null, Notes: null), CancellationToken.None));
    }

    [Fact]
    public async Task Receive_ADraftOrderIsRefused()
    {
        var order = _purchases.AddOrder();

        await Assert.ThrowsAsync<RequestValidationException>(() => _purchases.ReceiveHandler().Handle(new ReceiveGoodsCommand(order.Id, Lines: null, Date: null, Notes: null), CancellationToken.None));
    }

    [Fact]
    public async Task Receive_MissingOrNullRequest_Fails()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _purchases.ReceiveHandler().Handle(new ReceiveGoodsCommand(Guid.NewGuid(), Lines: null, Date: null, Notes: null), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _purchases.ReceiveHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Receive_UsesTheTenantOfTheProviderWhenTheOrderHasNone()
    {
        var order = new PurchaseOrder(Guid.NewGuid(), "PO-1", SalesFixtures.Today, "EUR");
        order.ChangeStatus(PurchaseOrderStatus.Sent);
        _purchases.Orders.Items.Add(order);
        var item = new PurchaseOrderItem(order.Id, "Line", 1m, 1m, 0m);
        _purchases.OrderItems.Items.Add(item);

        _ = await _purchases.ReceiveHandler().Handle(new ReceiveGoodsCommand(order.Id, Lines: null, Date: null, Notes: null), CancellationToken.None);

        Assert.Equal(_purchases.TenantId, Assert.Single(_purchases.ReceiptItems.Added).TenantId);
        Assert.Equal(1m, item.QuantityReceived);
    }
}
