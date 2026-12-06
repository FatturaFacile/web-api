// <copyright file="PurchaseReturnReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseReturnReaderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task RequireAsync_ReturnsTheReturnOfTheTenant()
    {
        var (order, line) = Goods();
        var purchaseReturn = _harness.AddPurchaseReturn(order, line);

        var found = await _harness.Service<PurchaseReturnReader>().RequireAsync(purchaseReturn.Id, CancellationToken.None);

        Assert.Same(purchaseReturn, found);
    }

    [Fact]
    public async Task RequireAsync_AnUnknownReturnIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Service<PurchaseReturnReader>().RequireAsync(Guid.NewGuid(), CancellationToken.None));

        Assert.Equal("purchase_return_not_found", error.Code);
    }

    [Fact]
    public async Task PresentAsync_ListsTheLinesOfTheReturnOnly()
    {
        var (order, line) = Goods();
        var first = _harness.AddPurchaseReturn(order, line, number: "RTV-1");
        _ = _harness.AddPurchaseReturn(order, line, number: "RTV-2");

        var dto = await _harness.Service<PurchaseReturnReader>().PresentAsync(first, CancellationToken.None);

        var shown = Assert.Single(dto.Lines!);
        Assert.Equal((first.Id, "RTV-1", "2.0000", "5.0000", "10.00"), (shown.PurchaseReturnId, dto.ReturnNumber, shown.QuantityReturned, shown.UnitPrice, shown.LineTotal));
    }

    [Fact]
    public async Task LinesOfAsync_GroupsTheLinesByReturn()
    {
        var (order, line) = Goods();
        var first = _harness.AddPurchaseReturn(order, line, number: "RTV-1");
        var second = _harness.AddPurchaseReturn(order, line, number: "RTV-2");

        var groups = await _harness.Service<PurchaseReturnReader>().LinesOfAsync([first.Id, second.Id, Guid.NewGuid()], CancellationToken.None);

        Assert.Equal(2, groups.Count);
        _ = Assert.Single(groups[first.Id]);
        _ = Assert.Single(groups[second.Id]);
    }

    [Fact]
    public void Ordered_KeepsEveryLine()
    {
        var purchaseReturn = Guid.NewGuid();
        var order = Guid.NewGuid();
        var a = new PurchaseReturnLine(purchaseReturn, order, 1m, 1m, 1m);
        var b = new PurchaseReturnLine(purchaseReturn, order, 2m, 1m, 2m);

        var ordered = PurchaseReturnReader.Ordered([b, a]);

        Assert.Equal(new[] { a.Id, b.Id }.Order(), ordered.Select(l => l.Id).Order());
    }

    [Fact]
    public async Task Guards_RefuseMissingArguments()
    {
        var reader = _harness.Service<PurchaseReturnReader>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => reader.PresentAsync(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => reader.LinesOfAsync(null!, CancellationToken.None));
        _ = Assert.Throws<ArgumentNullException>(() => PurchaseReturnReader.Ordered(null!));
    }

    private (PurchaseOrder Order, PurchaseOrderLine Line) Goods()
    {
        var order = _harness.AddFulfilmentOrder();
        return (order, _harness.AddFulfilmentLine(order));
    }
}
