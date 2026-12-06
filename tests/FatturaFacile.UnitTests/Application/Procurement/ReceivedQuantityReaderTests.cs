// <copyright file="ReceivedQuantityReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ReceivedQuantityReaderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public ReceivedQuantityReaderTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Read_SumsTheAcceptedQuantityOfEveryReceiptOfTheOrderPerLine()
    {
        var (_, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 10m);
        _ = _data.AddReceipt(order, line, 5.5m);
        var (_, otherOrder, otherLine) = _data.AddOrder();
        _ = _data.AddReceipt(otherOrder, otherLine, 99m);

        var received = await Reader().ReadAsync(order.Id, CancellationToken.None);

        Assert.Equal(15.5m, received[line.Id]);
        Assert.DoesNotContain(otherLine.Id, received.Keys);
    }

    [Fact]
    public async Task Read_SubtractsTheReturnedQuantity()
    {
        var (_, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 10m);
        ProcurementHarness.SetProperty(_harness.Repository<PurchaseReceiptLine>().Items.Single(), nameof(PurchaseReceiptLine.QuantityReturned), 4m);

        var received = await Reader().ReadAsync(order.Id, CancellationToken.None);

        Assert.Equal(6m, received[line.Id]);
    }

    [Fact]
    public async Task Read_NeverGoesBelowZero()
    {
        var (_, order, line) = _data.AddOrder();
        _ = _data.AddReceipt(order, line, 2m);
        ProcurementHarness.SetProperty(_harness.Repository<PurchaseReceiptLine>().Items.Single(), nameof(PurchaseReceiptLine.QuantityReturned), 9m);

        var received = await Reader().ReadAsync(order.Id, CancellationToken.None);

        Assert.Equal(0m, received[line.Id]);
    }

    [Fact]
    public async Task Read_AnOrderWithoutReceiptsHasNoQuantities()
    {
        var (_, order, _) = _data.AddOrder();

        Assert.Empty(await Reader().ReadAsync(order.Id, CancellationToken.None));
    }

    private ReceivedQuantityReader Reader() => _harness.Service<ReceivedQuantityReader>();
}
