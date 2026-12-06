// <copyright file="DownloadRfqAttachmentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="DownloadRfqAttachmentQuery"/>.
/// </summary>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="finder">The attachment finder.</param>
/// <param name="storage">The file storage.</param>
public sealed class DownloadRfqAttachmentQueryHandler(RfqWorkspace workspace, RfqAttachmentFinder finder, RfqFileStorage storage)
    : IRequestHandler<DownloadRfqAttachmentQuery, RfqFile>
{
    /// <inheritdoc/>
    public Task<RfqFile> Handle(DownloadRfqAttachmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqFile> HandleCoreAsync(DownloadRfqAttachmentQuery request, CancellationToken cancellationToken)
    {
        var rfq = await workspace.RequireAsync(request.RfqId, cancellationToken).ConfigureAwait(false);
        var attachment = await finder.RequireAsync(rfq.Id, request.AttachmentId, supplierVisibleOnly: false, cancellationToken).ConfigureAwait(false);
        return await storage.LoadAsync(attachment.StoragePath, attachment.FileName, attachment.MimeType, cancellationToken).ConfigureAwait(false);
    }
}
