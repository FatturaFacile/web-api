// <copyright file="GrIrOpenItemReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GrIrOpenItemReaderTests : IDisposable
{
    private static readonly DateOnly End = new(2026, 11, 30);

    private readonly ProcurementHarness _harness = new();
    private readonly GrIrTestData _data;

    public GrIrOpenItemReaderTests()
    {
        _data = new GrIrTestData(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task ReadAsync_SumsTheAcceptedQuantityOfTheReceiptsUpToTheDate()
    {
        var (order, line) = _data.AddLine(quantity: 10m, unitPrice: 12m, rate: 0.9m, currency: "usd");
        _data.Receive(order, line, new DateOnly(2026, 11, 3), 3m);
        _data.Receive(order, line, End, 2m);
        _data.Receive(order, line, new DateOnly(2026, 12, 1), 4m);

        var item = Assert.Single(await Reader().ReadAsync(_data.TenantId, End, CancellationToken.None));

        Assert.Equal((order.Id, line.Id, order.SupplierId, "USD", 0.9m), (item.PurchaseOrderId, item.PurchaseOrderLineId, item.SupplierId, item.Currency, item.ExchangeRate));
        Assert.Equal((10m, 5m, 0m, 0m, 12m), (item.OrderedQuantity, item.ReceivedQuantity, item.ReturnedQuantity, item.InvoicedQuantity, item.UnitPrice));
    }

    [Fact]
    public async Task ReadAsync_NothingReceivedYieldsNoItems()
    {
        var (order, line) = _data.AddLine();
        _data.Receive(order, line, new DateOnly(2026, 12, 15), 5m);

        Assert.Empty(await Reader().ReadAsync(_data.TenantId, End, CancellationToken.None));
    }

    [Fact]
    public async Task ReadAsync_CountsTheReturnsButNotTheCancelledOnesOrTheLateOnes()
    {
        var (order, line) = _data.AddLine();
        _data.Receive(order, line, new DateOnly(2026, 11, 3), 8m);
        _ = _data.Return(order, line, new DateOnly(2026, 11, 10), 2m);
        _ = _data.Return(order, line, new DateOnly(2026, 11, 11), 1m, "cancelled");
        _ = _data.Return(order, line, new DateOnly(2026, 12, 2), 4m);

        var item = Assert.Single(await Reader().ReadAsync(_data.TenantId, End, CancellationToken.None));

        Assert.Equal((8m, 2m), (item.ReceivedQuantity, item.ReturnedQuantity));
    }

    [Fact]
    public async Task ReadAsync_TakesTheInvoicedQuantityFromTheInvoiceReader()
    {
        var (order, line) = _data.AddLine();
        _data.Receive(order, line, new DateOnly(2026, 11, 3), 8m);
        var invoiced = new Mock<IGrIrInvoicedQuantityReader>();
        invoiced.Setup(r => r.ReadAsync(_data.TenantId, End, It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<Guid, decimal> { [line.Id] = 3m });

        var item = Assert.Single(await Reader(invoiced.Object).ReadAsync(_data.TenantId, End, CancellationToken.None));

        Assert.Equal(3m, item.InvoicedQuantity);
    }

    [Fact]
    public async Task ReadAsync_OrdersTheItemsByOrderThenLineNumberAndSkipsOtherTenants()
    {
        var (order, first) = _data.AddLine();
        var (_, second) = _data.AddLine(order: order.Id);
        var (foreignOrder, foreignLine) = _data.AddLine(tenant: Guid.NewGuid());
        _data.Receive(order, second, new DateOnly(2026, 11, 3), 1m);
        _data.Receive(order, first, new DateOnly(2026, 11, 3), 1m);
        _data.Receive(foreignOrder, foreignLine, new DateOnly(2026, 11, 3), 9m, tenant: foreignOrder.TenantId);

        var items = await Reader().ReadAsync(_data.TenantId, End, CancellationToken.None);

        Assert.Equal([first.Id, second.Id], items.Select(i => i.PurchaseOrderLineId));
    }

    private GrIrOpenItemReader Reader(IGrIrInvoicedQuantityReader? invoiced = null)
    {
        var executor = new FakeQueryExecutor();
        var movements = new GrIrMovementReader(
            _harness.Repository<PurchaseReceipt>(),
            _harness.Repository<PurchaseReceiptLine>(),
            _harness.Repository<PurchaseReturn>(),
            _harness.Repository<PurchaseReturnLine>(),
            executor);
        return new GrIrOpenItemReader(_harness.Repository<PurchaseOrderLine>(), _harness.Repository<PurchaseOrder>(), movements, invoiced ?? new NoGrIrInvoicedQuantities(), executor);
    }
}
