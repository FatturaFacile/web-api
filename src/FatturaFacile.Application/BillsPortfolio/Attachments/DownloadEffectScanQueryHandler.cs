// <copyright file="DownloadEffectScanQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Attachments;

/// <summary>Handles <see cref="DownloadEffectScanQuery"/>.</summary>
/// <param name="attachments">The scans.</param>
/// <param name="store">The file store.</param>
public sealed class DownloadEffectScanQueryHandler(IRepository<PortfolioEffectAttachment> attachments, IPortfolioScanStore store)
    : IRequestHandler<DownloadEffectScanQuery, ScanFile>
{
    /// <inheritdoc/>
    public Task<ScanFile> Handle(DownloadEffectScanQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScanFile> HandleCoreAsync(DownloadEffectScanQuery request, CancellationToken cancellationToken)
    {
        var scan = await attachments.GetByIdAsync(request.ScanId, cancellationToken).ConfigureAwait(false);
        if (scan is null || scan.PortfolioEffectId != request.EffectId)
        {
            throw BillsPortfolioErrors.AttachmentNotFound();
        }

        var content = await store.ReadAsync(scan.StoragePath, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.AttachmentNotFound();
        return new ScanFile(scan.OriginalName, scan.MimeType, content);
    }
}
