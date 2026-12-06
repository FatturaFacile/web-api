// <copyright file="DownloadRfqAttachmentQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DownloadRfqAttachmentQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ReturnsTheStoredFile()
    {
        var rfq = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);
        var stored = await _harness.Send(new StoreRfqAttachmentCommand(rfq.Id, new RfqFile("a.txt", "text/plain", new byte[] { 4, 5 }), IsVisibleToSuppliers: false));

        var file = await _harness.Send(new DownloadRfqAttachmentQuery(rfq.Id, stored.Id));

        Assert.Equal(("a.txt", "text/plain"), (file.FileName, file.ContentType));
        Assert.Equal([4, 5], file.Content.ToArray());
    }

    [Fact]
    public async Task Handle_FailsWhenTheFileIsMissingFromTheStore()
    {
        var rfq = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);
        var stored = await _harness.Send(new StoreRfqAttachmentCommand(rfq.Id, new RfqFile("a.txt", "text/plain", new byte[] { 4 })));
        _harness.Files.Files.Clear();

        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DownloadRfqAttachmentQuery(rfq.Id, stored.Id)));
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownAttachment()
    {
        var rfq = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DownloadRfqAttachmentQuery(rfq.Id, Guid.NewGuid())));
    }

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<DownloadRfqAttachmentQuery, RfqFile>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
