// <copyright file="ImportAttachmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="ImportAttachmentCommand"/>.</summary>
/// <param name="importer">The attachment importer.</param>
/// <param name="writer">The document writer.</param>
public sealed class ImportAttachmentCommandHandler(DmsAttachmentImporter importer, DmsDocumentWriter writer) : IRequestHandler<ImportAttachmentCommand, DmsDocumentDto>
{
    /// <inheritdoc/>
    public Task<DmsDocumentDto> Handle(ImportAttachmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsDocumentDto> HandleCoreAsync(ImportAttachmentCommand request, CancellationToken cancellationToken)
    {
        var attachmentId = request.AttachmentId!.Value;
        var upload = await importer.ReadAsync(attachmentId, cancellationToken).ConfigureAwait(false) ?? throw DmsDocumentErrors.AttachmentNotFound();
        if (upload.Content.Length > DmsFileRules.MaxKilobytes * 1024L || DmsFileRules.ContentTypeOf(upload, DmsFileRules.Library) is not { } contentType)
        {
            throw DmsDocumentErrors.FileRejected("attachment_id");
        }

        var title = Path.GetFileNameWithoutExtension(DmsFileRules.NameOf(upload.FileName));
        return await writer.CreateAsync(
            new DmsNewDocument(
                string.IsNullOrWhiteSpace(title) ? upload.FileName : title,
                DocumentType: null,
                request.FolderId,
                IsConfidential: null,
                AllowDuplicate: false,
                upload,
                contentType,
                new DmsVersionInfo(Comment: null, DmsSources.Attachment, attachmentId),
                DmsAudit.Imported),
            cancellationToken).ConfigureAwait(false);
    }
}
