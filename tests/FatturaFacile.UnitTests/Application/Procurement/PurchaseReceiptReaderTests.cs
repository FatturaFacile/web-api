// <copyright file="PurchaseReceiptReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseReceiptReaderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task RequireAsync_ReturnsTheReceiptOfTheTenant()
    {
        var order = _harness.AddFulfilmentOrder();
        var receipt = _harness.AddPurchaseReceipt(order);

        var found = await _harness.Service<PurchaseReceiptReader>().RequireAsync(receipt.Id, CancellationToken.None);

        Assert.Same(receipt, found);
    }

    [Fact]
    public async Task RequireAsync_AnUnknownReceiptIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Service<PurchaseReceiptReader>().RequireAsync(Guid.NewGuid(), CancellationToken.None));

        Assert.Equal("purchase_receipt_not_found", error.Code);
    }

    [Fact]
    public async Task PresentAsync_ListsTheLinesOfTheReceiptOnly()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order);
        var receipt = _harness.AddPurchaseReceipt(order);
        var other = _harness.AddPurchaseReceipt(order, "RCV-2");
        var mine = _harness.AddPurchaseReceiptLine(receipt, line);
        _ = _harness.AddPurchaseReceiptLine(other, line);

        var dto = await _harness.Service<PurchaseReceiptReader>().PresentAsync(receipt, CancellationToken.None);

        Assert.Equal(mine.Id, Assert.Single(dto.Lines!).Id);
        Assert.Equal(receipt.ReceiptNumber, dto.ReceiptNumber);
    }

    [Fact]
    public async Task PresentAsync_AReceiptWithoutLinesHasAnEmptyList()
    {
        var receipt = _harness.AddPurchaseReceipt(_harness.AddFulfilmentOrder());

        var dto = await _harness.Service<PurchaseReceiptReader>().PresentAsync(receipt, CancellationToken.None);

        Assert.Empty(dto.Lines!);
    }

    [Fact]
    public async Task LinesOfAsync_GroupsTheLinesByReceipt()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order);
        var first = _harness.AddPurchaseReceipt(order);
        var second = _harness.AddPurchaseReceipt(order, "RCV-2");
        var empty = _harness.AddPurchaseReceipt(order, "RCV-3");
        _ = _harness.AddPurchaseReceiptLine(first, line);
        _ = _harness.AddPurchaseReceiptLine(first, line);
        _ = _harness.AddPurchaseReceiptLine(second, line);

        var groups = await _harness.Service<PurchaseReceiptReader>().LinesOfAsync([first.Id, second.Id, empty.Id], CancellationToken.None);

        Assert.Equal(2, groups[first.Id].Count);
        _ = Assert.Single(groups[second.Id]);
        Assert.False(groups.ContainsKey(empty.Id));
    }

    [Fact]
    public void Ordered_SortsByCreationThenId()
    {
        var receipt = Guid.NewGuid();
        var order = Guid.NewGuid();
        var a = new PurchaseReceiptLine(receipt, order, 1m, 1m, 0m);
        var b = new PurchaseReceiptLine(receipt, order, 1m, 1m, 0m);

        var ordered = PurchaseReceiptReader.Ordered([b, a]);

        Assert.Equal(new[] { a.Id, b.Id }.Order(), ordered.Select(l => l.Id).Order());
        Assert.Equal(2, ordered.Count);
    }

    [Fact]
    public async Task Guards_RefuseMissingArguments()
    {
        var reader = _harness.Service<PurchaseReceiptReader>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => reader.PresentAsync(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => reader.LinesOfAsync(null!, CancellationToken.None));
        _ = Assert.Throws<ArgumentNullException>(() => PurchaseReceiptReader.Ordered(null!));
    }
}
