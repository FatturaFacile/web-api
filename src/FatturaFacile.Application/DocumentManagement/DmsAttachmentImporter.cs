// <copyright file="DmsAttachmentImporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Attachments;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Reads the files attached to other records so they can be filed as documents: RFQ attachments and scans of portfolio effects.</summary>
/// <param name="rfqAttachments">The RFQ attachments.</param>
/// <param name="rfqStore">The RFQ file store.</param>
/// <param name="effectAttachments">The portfolio effect scans.</param>
/// <param name="scanStore">The portfolio scan store.</param>
public sealed class DmsAttachmentImporter(
    IRepository<RfqAttachment> rfqAttachments,
    IRfqFileStore rfqStore,
    IRepository<PortfolioEffectAttachment> effectAttachments,
    IPortfolioScanStore scanStore)
{
    /// <summary>Finds an attachment and reads its file.</summary>
    /// <param name="attachmentId">The attachment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file, or <see langword="null"/> when no attachment of the company has this identifier or its file is gone.</returns>
    public Task<DmsUpload?> ReadAsync(Guid attachmentId, CancellationToken cancellationToken) => ReadCoreAsync(attachmentId, cancellationToken);

    private async Task<DmsUpload?> ReadCoreAsync(Guid attachmentId, CancellationToken cancellationToken)
    {
        var rfq = await rfqAttachments.GetByIdAsync(attachmentId, cancellationToken).ConfigureAwait(false);
        if (rfq is not null)
        {
            var content = await rfqStore.ReadAsync(rfq.StoragePath, cancellationToken).ConfigureAwait(false);
            return content is null ? null : new DmsUpload(rfq.FileName, content);
        }

        var effect = await effectAttachments.GetByIdAsync(attachmentId, cancellationToken).ConfigureAwait(false);
        if (effect is null)
        {
            return null;
        }

        var scan = await scanStore.ReadAsync(effect.StoragePath, cancellationToken).ConfigureAwait(false);
        return scan is null ? null : new DmsUpload(effect.OriginalName, scan);
    }
}
