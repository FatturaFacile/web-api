// <copyright file="DmsAttachmentImporterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Attachments;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The reading of attachments of other records for the document manager.</summary>
public sealed class DmsAttachmentImporterTests
{
    private readonly Mock<IRepository<RfqAttachment>> _rfqAttachments = new();
    private readonly Mock<IRfqFileStore> _rfqStore = new();
    private readonly Mock<IRepository<PortfolioEffectAttachment>> _effectAttachments = new();
    private readonly Mock<IPortfolioScanStore> _scanStore = new();

    /// <summary>An RFQ attachment is read from the RFQ file store under its own name.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReadAsync_ReadsAnRfqAttachment()
    {
        var attachment = new RfqAttachment(Guid.NewGuid(), "offer.pdf", "application/pdf", 3, "rfq/offer.pdf", "abc");
        _ = _rfqAttachments.Setup(r => r.GetByIdAsync(attachment.Id, It.IsAny<CancellationToken>())).ReturnsAsync(attachment);
        _ = _rfqStore.Setup(s => s.ReadAsync("rfq/offer.pdf", It.IsAny<CancellationToken>())).ReturnsAsync("abc"u8.ToArray());

        var upload = await Importer().ReadAsync(attachment.Id, CancellationToken.None);

        Assert.NotNull(upload);
        Assert.Equal("offer.pdf", upload.FileName);
        Assert.Equal("abc"u8.ToArray(), upload.Content.ToArray());
    }

    /// <summary>An RFQ attachment whose file is gone reads as nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReadAsync_ReturnsNothingForAMissingRfqFile()
    {
        var attachment = new RfqAttachment(Guid.NewGuid(), "gone.pdf", "application/pdf", 3, "rfq/gone.pdf", "abc");
        _ = _rfqAttachments.Setup(r => r.GetByIdAsync(attachment.Id, It.IsAny<CancellationToken>())).ReturnsAsync(attachment);
        _ = _rfqStore.Setup(s => s.ReadAsync("rfq/gone.pdf", It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);

        Assert.Null(await Importer().ReadAsync(attachment.Id, CancellationToken.None));
    }

    /// <summary>A portfolio effect scan is read from the scan store.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReadAsync_ReadsAPortfolioScan()
    {
        var scan = new PortfolioEffectAttachment(Guid.NewGuid(), PortfolioEffectAttachment.Front, "scans/front.png", "front.png", "image/png", 2, "abc");
        _ = _effectAttachments.Setup(r => r.GetByIdAsync(scan.Id, It.IsAny<CancellationToken>())).ReturnsAsync(scan);
        _ = _scanStore.Setup(s => s.ReadAsync("scans/front.png", It.IsAny<CancellationToken>())).ReturnsAsync("\t\t"u8.ToArray());

        var upload = await Importer().ReadAsync(scan.Id, CancellationToken.None);

        Assert.NotNull(upload);
        Assert.Equal("front.png", upload.FileName);
        Assert.Equal(2, upload.Content.Length);
    }

    /// <summary>A scan whose file is gone, and an unknown attachment, read as nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReadAsync_ReturnsNothingWhenNothingIsFound()
    {
        var scan = new PortfolioEffectAttachment(Guid.NewGuid(), PortfolioEffectAttachment.Back, "scans/back.png", "back.png", "image/png", 2, "abc");
        _ = _effectAttachments.Setup(r => r.GetByIdAsync(scan.Id, It.IsAny<CancellationToken>())).ReturnsAsync(scan);
        _ = _scanStore.Setup(s => s.ReadAsync("scans/back.png", It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);

        Assert.Null(await Importer().ReadAsync(scan.Id, CancellationToken.None));
        Assert.Null(await Importer().ReadAsync(Guid.NewGuid(), CancellationToken.None));
    }

    private DmsAttachmentImporter Importer() =>
        new(_rfqAttachments.Object, _rfqStore.Object, _effectAttachments.Object, _scanStore.Object);
}
