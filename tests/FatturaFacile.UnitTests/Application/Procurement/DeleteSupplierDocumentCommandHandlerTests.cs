// <copyright file="DeleteSupplierDocumentCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DeleteSupplierDocumentCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_RemovesTheDocumentAndSaves()
    {
        var supplier = _harness.AddSupplier();
        var document = _harness.AddDocument(supplier.Id, "DURC", "2026-12-31");
        var keep = _harness.AddDocument(supplier.Id, "ISO", "2027-12-31");

        var deleted = await _harness.Send(new DeleteSupplierDocumentCommand(document.Id));

        Assert.True(deleted);
        Assert.Equal([keep], _harness.Repository<SupplierDocument>().Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public Task Handle_AnUnknownDocumentIsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DeleteSupplierDocumentCommand(Guid.NewGuid())));

    [Fact]
    public Task Handle_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<DeleteSupplierDocumentCommand, bool>().Handle(null!, CancellationToken.None));
}
