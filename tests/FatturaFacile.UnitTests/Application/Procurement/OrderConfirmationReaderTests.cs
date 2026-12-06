// <copyright file="OrderConfirmationReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class OrderConfirmationReaderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task PresentAsync_IsEmptyWithoutConfirmations()
    {
        var rows = await _harness.Service<OrderConfirmationReader>().PresentAsync([], CancellationToken.None);

        Assert.Empty(rows);
    }

    [Fact]
    public async Task PresentAsync_AttachesTheLinesOfEachConfirmation()
    {
        var order = _harness.AddFulfilmentOrder();
        var first = _harness.AddFulfilmentLine(order);
        var second = _harness.AddFulfilmentLine(order);
        var one = _harness.AddConfirmation(order, "C-1", lines: [(first, 10m, 5m, null), (second, 8m, 5m, null)]);
        var two = _harness.AddConfirmation(order, "C-2", lines: [(first, 9m, 5m, "2026-12-20")]);
        var empty = _harness.AddConfirmation(order, "C-3");

        var rows = await _harness.Service<OrderConfirmationReader>().PresentAsync([two, one, empty], CancellationToken.None);

        Assert.Equal(["C-2", "C-1", "C-3"], rows.Select(r => r.ConfirmationNumber));
        Assert.Equal([1, 2, 0], rows.Select(r => r.Lines.Count));
        Assert.Equal(new[] { first.Id, second.Id }.Order(), rows[1].Lines.Select(l => l.PurchaseOrderLineId).Order());
        Assert.Equal(first.Id, Assert.Single(rows[0].Lines).PurchaseOrderLineId);
    }

    [Fact]
    public Task PresentAsync_RejectsAMissingList() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<OrderConfirmationReader>().PresentAsync(null!, CancellationToken.None));
}
