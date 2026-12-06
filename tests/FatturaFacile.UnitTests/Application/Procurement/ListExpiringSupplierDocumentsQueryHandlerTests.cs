// <copyright file="ListExpiringSupplierDocumentsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListExpiringSupplierDocumentsQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsExpiredAndExpiringDocumentsByExpiryWithTheDefaultHorizonOf30Days()
    {
        var supplier = _harness.AddSupplier();
        var expired = _harness.AddDocument(supplier.Id, "DURC", "2026-11-01");
        var soon = _harness.AddDocument(supplier.Id, "ISO", "2026-12-31");
        _ = _harness.AddDocument(supplier.Id, "LATER", "2027-02-01");
        _ = _harness.AddDocument(supplier.Id, "NODATE");

        var documents = await _harness.Send(new ListExpiringSupplierDocumentsQuery(null));

        Assert.Equal([expired.Id, soon.Id], documents.Select(d => d.Id));
        Assert.True(documents[0].IsExpired);
        Assert.False(documents[1].IsExpired);
    }

    [Fact]
    public async Task Handle_HonoursTheRequestedHorizon()
    {
        var supplier = _harness.AddSupplier();
        _ = _harness.AddDocument(supplier.Id, "SOON", "2026-12-05");
        var later = _harness.AddDocument(supplier.Id, "LATER", "2027-02-01");

        var narrow = await _harness.Send(new ListExpiringSupplierDocumentsQuery("0"));
        var wide = await _harness.Send(new ListExpiringSupplierDocumentsQuery("365"));

        Assert.Empty(narrow);
        Assert.Contains(wide, d => d.Id == later.Id);
        Assert.Equal(2, wide.Count);
    }

    [Fact]
    public Task Handle_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<ListExpiringSupplierDocumentsQuery, IReadOnlyList<SupplierDocumentDto>>().Handle(null!, CancellationToken.None));
}
