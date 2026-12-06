// <copyright file="DeleteRfqAttachmentCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DeleteRfqAttachmentCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_RemovesTheRowAndTheFile()
    {
        var rfq = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);
        var stored = await _harness.Send(new StoreRfqAttachmentCommand(rfq.Id, new RfqFile("a.txt", "text/plain", new byte[] { 1 })));

        var result = await _harness.Send(new DeleteRfqAttachmentCommand(rfq.Id, stored.Id));

        Assert.True(result);
        Assert.Empty(_harness.Repository<RfqAttachment>().Items);
        Assert.Empty(_harness.Files.Files);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownAttachment()
    {
        var rfq = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DeleteRfqAttachmentCommand(rfq.Id, Guid.NewGuid())));
    }

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<DeleteRfqAttachmentCommand, bool>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
