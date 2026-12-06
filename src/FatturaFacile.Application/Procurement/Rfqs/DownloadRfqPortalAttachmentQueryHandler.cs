// <copyright file="DownloadRfqPortalAttachmentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="DownloadRfqPortalAttachmentQuery"/>.
/// </summary>
/// <param name="access">The portal access rule.</param>
/// <param name="finder">The attachment finder.</param>
/// <param name="storage">The file storage.</param>
public sealed class DownloadRfqPortalAttachmentQueryHandler(RfqPortalAccess access, RfqAttachmentFinder finder, RfqFileStorage storage)
    : IRequestHandler<DownloadRfqPortalAttachmentQuery, RfqFile>
{
    /// <inheritdoc/>
    public Task<RfqFile> Handle(DownloadRfqPortalAttachmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqFile> HandleCoreAsync(DownloadRfqPortalAttachmentQuery request, CancellationToken cancellationToken)
    {
        var session = await access.OpenAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var attachment = await finder.RequireAsync(session.Rfq.Id, request.AttachmentId, supplierVisibleOnly: true, cancellationToken).ConfigureAwait(false);
        return await storage.LoadAsync(attachment.StoragePath, attachment.FileName, attachment.MimeType, cancellationToken).ConfigureAwait(false);
    }
}
