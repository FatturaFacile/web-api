// <copyright file="OcrInboundDocumentWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Files an attachment of an inbound e-mail in the document manager. No user acts, so no folder or confidentiality rule applies and the audit trail names the system.</summary>
/// <param name="documents">The documents.</param>
/// <param name="library">The library of files.</param>
/// <param name="audit">The audit writer of the document manager.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OcrInboundDocumentWriter(IRepository<DmsDocument> documents, DmsLibrary library, DmsAudit audit, IUnitOfWork unitOfWork)
{
    /// <summary>Creates a document with the attachment as its first version and saves it.</summary>
    /// <param name="upload">The attachment.</param>
    /// <param name="contentType">The content type of the attachment.</param>
    /// <param name="comment">What tells where the attachment came from.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document.</returns>
    public Task<DmsDocument> CreateAsync(DmsUpload upload, string contentType, string comment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(upload);
        return CreateCoreAsync(upload, contentType, comment, cancellationToken);
    }

    private async Task<DmsDocument> CreateCoreAsync(DmsUpload upload, string contentType, string comment, CancellationToken cancellationToken)
    {
        var document = new DmsDocument
        {
            Title = Path.GetFileNameWithoutExtension(DmsFileRules.NameOf(upload.FileName)),
            Source = DmsSources.Attachment,
        };
        try
        {
            await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
            var version = await library.AddVersionAsync(document, upload, contentType, new DmsVersionInfo(comment, DmsSources.Attachment), cancellationToken).ConfigureAwait(false);
            await audit.AppendAsync(
                DmsAudit.Imported,
                document,
                before: null,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["title"] = document.Title, ["source"] = document.Source, ["sha256"] = version.Sha256 },
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            await library.DiscardAsync().ConfigureAwait(false);
            throw;
        }

        return document;
    }
}
