// <copyright file="DmsDocumentWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Creates documents with their first file; shared by the upload, the capture and the attachment import.</summary>
/// <param name="documents">The documents.</param>
/// <param name="access">The access rules.</param>
/// <param name="finder">The document finder.</param>
/// <param name="library">The library of files.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="tagLinker">The tag checks.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one writer, injected.")]
public sealed class DmsDocumentWriter(
    IRepository<DmsDocument> documents,
    DmsAccess access,
    DmsDocumentFinder finder,
    DmsLibrary library,
    DmsDocumentPresenter presenter,
    DmsTagLinker tagLinker,
    DmsAudit audit,
    IUnitOfWork unitOfWork)
{
    /// <summary>Creates a document.</summary>
    /// <param name="request">What to create.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new document.</returns>
    public Task<DmsDocumentDto> CreateAsync(DmsNewDocument request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CreateCoreAsync(request, cancellationToken);
    }

    private async Task<DmsDocumentDto> CreateCoreAsync(DmsNewDocument request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        if (request.IsConfidential is not null)
        {
            DmsDocumentFinder.RequireClassifier(viewer);
        }

        await finder.RequireFolderAsync(request.FolderId, viewer, cancellationToken).ConfigureAwait(false);
        var tagIds = await tagLinker.RequireAsync(request.TagIds, cancellationToken).ConfigureAwait(false);
        var sha256 = DmsLibrary.Hash(request.Upload);
        if (!request.AllowDuplicate)
        {
            await library.EnsureNotDuplicateAsync(sha256, viewer, cancellationToken).ConfigureAwait(false);
        }

        var document = new DmsDocument
        {
            Title = request.Title.Trim(),
            DocumentType = request.DocumentType,
            FolderId = request.FolderId,
            IsConfidential = request.IsConfidential == true,
            Source = request.Info.Source,
        };
        try
        {
            await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
            var version = await library.AddVersionAsync(document, request.Upload, request.ContentType, request.Info, cancellationToken).ConfigureAwait(false);
            await tagLinker.AttachAsync(document.Id, tagIds, cancellationToken).ConfigureAwait(false);
            await audit.AppendAsync(
                request.Action,
                document,
                before: null,
                new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["title"] = document.Title,
                    ["source"] = document.Source,
                    ["version"] = version.VersionNumber,
                    ["sha256"] = version.Sha256,
                    ["size_bytes"] = version.SizeBytes,
                },
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            await library.DiscardAsync().ConfigureAwait(false);
            throw;
        }

        return await presenter.PresentOneAsync(document, cancellationToken).ConfigureAwait(false);
    }
}
