// <copyright file="StoreRfqAttachmentCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class StoreRfqAttachmentCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_StoresTheFileAndTheAttachmentRow()
    {
        var rfq = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);

        var dto = await _harness.Send(new StoreRfqAttachmentCommand(rfq.Id, new RfqFile("spec sheet.pdf", "application/pdf", new byte[] { 1, 2, 3 })));

        Assert.Equal(("spec_sheet.pdf", "application/pdf", 3L, true), (dto.FileName, dto.MimeType, dto.FileSizeBytes, dto.IsVisibleToSuppliers));
        var row = Assert.Single(_harness.Repository<RfqAttachment>().Items);
        Assert.Equal([1, 2, 3], _harness.Files.Files[row.StoragePath]);
        Assert.Contains(rfq.Id.ToString(), row.StoragePath, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_CanHideTheFileFromTheSuppliers()
    {
        var rfq = await _harness.CreateDraftAsync(_harness.AddOrderableSupplier().Id);

        var dto = await _harness.Send(new StoreRfqAttachmentCommand(rfq.Id, new RfqFile("a.txt", "text/plain", new byte[] { 1 }), IsVisibleToSuppliers: false));

        Assert.False(dto.IsVisibleToSuppliers);
    }

    [Fact]
    public Task Handle_FailsForAnUnknownRfq() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new StoreRfqAttachmentCommand(Guid.NewGuid(), new RfqFile("a.txt", "text/plain", new byte[] { 1 }))));

    [Fact]
    public async Task Handle_RejectsACommandWithoutAFile()
    {
        var handler = _harness.Handler<StoreRfqAttachmentCommand, RfqAttachmentDto>();

        await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(new StoreRfqAttachmentCommand(Guid.NewGuid(), null), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
