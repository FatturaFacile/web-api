// <copyright file="DownloadAttachmentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Handles <see cref="DownloadAttachmentQuery"/>.</summary>
/// <param name="attachments">The attachments.</param>
/// <param name="files">The envelope store.</param>
public sealed class DownloadAttachmentQueryHandler(IRepository<CertifiedMessageAttachment> attachments, ICertifiedMailFileStore files)
    : IRequestHandler<DownloadAttachmentQuery, CertifiedMailFile>
{
    /// <inheritdoc/>
    public Task<CertifiedMailFile> Handle(DownloadAttachmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CertifiedMailFile> HandleCoreAsync(DownloadAttachmentQuery request, CancellationToken cancellationToken)
    {
        var attachment = await attachments.GetByIdAsync(request.AttachmentId, cancellationToken).ConfigureAwait(false);
        if (attachment is null || attachment.MessageId != request.Id)
        {
            throw CertifiedMailErrors.FileNotFound();
        }

        var content = await files.ReadAsync(attachment.StoragePath, cancellationToken).ConfigureAwait(false);
        var type = string.IsNullOrEmpty(attachment.MimeType) ? "application/octet-stream" : attachment.MimeType;
        return content is null ? throw CertifiedMailErrors.FileNotFound() : new CertifiedMailFile(content, type, attachment.FileName);
    }
}
