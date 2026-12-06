// <copyright file="UpdateRfqAttachmentCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class UpdateRfqAttachmentCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_TogglesTheVisibility()
    {
        var rfq = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);
        var stored = await _harness.Send(new StoreRfqAttachmentCommand(rfq.Id, new RfqFile("a.txt", "text/plain", new byte[] { 1 })));

        var hidden = await _harness.Send(new UpdateRfqAttachmentCommand(rfq.Id, stored.Id, IsVisibleToSuppliers: false));
        var kept = await _harness.Send(new UpdateRfqAttachmentCommand(rfq.Id, stored.Id, IsVisibleToSuppliers: null));

        Assert.False(hidden.IsVisibleToSuppliers);
        Assert.False(kept.IsVisibleToSuppliers);
    }

    [Fact]
    public async Task Handle_FailsForAnAttachmentOfAnotherRfq()
    {
        var supplier = _harness.AddOrderableSupplier();
        var first = await _harness.CreateDraftAsync("First", supplier.Id);
        var second = await _harness.CreateDraftAsync("Second", supplier.Id);
        var stored = await _harness.Send(new StoreRfqAttachmentCommand(first.Id, new RfqFile("a.txt", "text/plain", new byte[] { 1 })));

        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new UpdateRfqAttachmentCommand(second.Id, stored.Id, IsVisibleToSuppliers: true)));
    }

    [Fact]
    public Task Handle_FailsForAnUnknownRfq() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new UpdateRfqAttachmentCommand(Guid.NewGuid(), Guid.NewGuid(), IsVisibleToSuppliers: true)));

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<UpdateRfqAttachmentCommand, RfqAttachmentDto>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
