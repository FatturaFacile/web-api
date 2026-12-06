// <copyright file="PurchaseOrderJournalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderJournalTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task NextNumber_TakesTheNumberOfTheYearOfTheOrderDate()
    {
        var journal = _harness.Service<PurchaseOrderJournal>();

        var first = await journal.NextNumberAsync(TestDays.Of("2026-12-01"), CancellationToken.None);
        var second = await journal.NextNumberAsync(TestDays.Of("2027-01-02"), CancellationToken.None);

        Assert.Equal("PO-2026-0001", first);
        Assert.Equal("PO-2027-0002", second);
        _harness.Sequence.Verify(s => s.NextAsync(DocumentTypes.PurchaseOrder, 2027, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Record_WritesAnEventOfThePurchaseOrder()
    {
        var journal = _harness.Service<PurchaseOrderJournal>();
        var orderId = Guid.NewGuid();
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["total"] = 12.5m };

        await journal.RecordAsync(orderId, "created", payload, CancellationToken.None);
        await journal.RecordAsync(orderId, "sent", payload: null, CancellationToken.None);

        Assert.Equal(2, _harness.Events.Count);
        Assert.Equal((DocumentTypes.PurchaseOrder, orderId, "created"), (_harness.Events[0].DocumentType, _harness.Events[0].DocumentId, _harness.Events[0].Name));
        Assert.Same(payload, _harness.Events[0].Payload);
        Assert.Null(_harness.Events[1].Payload);
    }
}
