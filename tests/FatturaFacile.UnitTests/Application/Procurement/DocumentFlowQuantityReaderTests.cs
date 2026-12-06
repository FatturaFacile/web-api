// <copyright file="DocumentFlowQuantityReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.DocumentFlow;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DocumentFlowQuantityReaderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Read_TakesTheQuantitiesFromTheDocumentRows()
    {
        var flow = _harness.AddFlow();

        var (total, orders) = await _harness.Service<DocumentFlowQuantityReader>().ReadAsync([flow.Order], CancellationToken.None);

        Assert.Equal(new DocumentFlowQuantitiesDto("10.0000", "6.0000", "4.0000", "0.0000", "4.0000"), total);
        var order = Assert.Single(orders);
        Assert.Equal(new DocumentFlowOrderDto(flow.Order.Id, "PO-1", "10.0000", "6.0000", "4.0000", "0.0000", "4.0000"), order);
    }

    [Fact]
    public async Task Read_TheCountersOfTheLineCoverLegacyDataAndTheLargerValueWins()
    {
        var flow = _harness.AddFlow();
        flow.Line.RecordReceived(8m, 8m, closed: false);
        var receiptLine = _harness.Repository<PurchaseReceiptLine>().Items.Single();
        receiptLine.RecordReturned(1m);
        var superseded = _harness.AddMatchRun(flow.Invoice, flow.Order, current: false);
        _ = _harness.AddMatchLine(superseded, flow.Line, 9m);

        var (total, _) = await _harness.Service<DocumentFlowQuantityReader>().ReadAsync([flow.Order], CancellationToken.None);

        Assert.Equal(new DocumentFlowQuantitiesDto("10.0000", "8.0000", "4.0000", "1.0000", "2.0000"), total);
    }

    [Fact]
    public async Task Read_AnOrderWithoutDocumentsHasOnlyItsOrderedQuantity()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddCommittedOrder(supplier.Id, "PO-7", "2026-12-02", 10m);
        _ = _harness.AddPricedLine(order, 3m, 1m);

        var (total, orders) = await _harness.Service<DocumentFlowQuantityReader>().ReadAsync([order], CancellationToken.None);

        Assert.Equal(new DocumentFlowQuantitiesDto("3.0000", "0.0000", "0.0000", "0.0000", "3.0000"), total);
        Assert.Equal("3.0000", Assert.Single(orders).Remaining);
    }

    [Fact]
    public async Task Read_AnOrderWithoutLinesIsAllZero()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddCommittedOrder(supplier.Id, "PO-8", "2026-12-02", 10m);

        var (total, orders) = await _harness.Service<DocumentFlowQuantityReader>().ReadAsync([order], CancellationToken.None);

        Assert.Equal("0.0000", total.Ordered);
        Assert.Equal("0.0000", Assert.Single(orders).Ordered);
    }

    [Fact]
    public async Task Read_NoOrdersAreAllZero()
    {
        var (total, orders) = await _harness.Service<DocumentFlowQuantityReader>().ReadAsync([], CancellationToken.None);

        Assert.Equal(new DocumentFlowQuantitiesDto("0.0000", "0.0000", "0.0000", "0.0000", "0.0000"), total);
        Assert.Empty(orders);
    }

    [Fact]
    public async Task Read_RejectsAMissingList() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<DocumentFlowQuantityReader>().ReadAsync(null!, CancellationToken.None));
}
