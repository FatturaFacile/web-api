// <copyright file="DmsDocumentFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Finds the documents the viewer may see.</summary>
/// <param name="documents">The documents.</param>
/// <param name="folders">The folders.</param>
/// <param name="access">The access rules.</param>
public sealed class DmsDocumentFinder(IRepository<DmsDocument> documents, IRepository<DmsFolder> folders, DmsAccess access)
{
    /// <summary>Requires a role that may mark documents as confidential.</summary>
    /// <param name="viewer">Who asks.</param>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The role cannot classify documents.</exception>
    public static void RequireClassifier(DmsViewer viewer)
    {
        ArgumentNullException.ThrowIfNull(viewer);
        if (!viewer.CanSeeConfidential)
        {
            throw DmsDocumentErrors.CannotClassify();
        }
    }

    /// <summary>Finds a document the viewer may see.</summary>
    /// <param name="id">The document.</param>
    /// <param name="viewer">Who asks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The visible document.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The document does not exist or is not visible.</exception>
    public Task<DmsDocument> RequireVisibleAsync(Guid id, DmsViewer viewer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(viewer);
        return RequireVisibleCoreAsync(id, viewer, cancellationToken);
    }

    /// <summary>Requires a folder the viewer may put documents in.</summary>
    /// <param name="folderId">The folder.</param>
    /// <param name="viewer">Who asks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The folder does not exist or is closed to the viewer.</exception>
    public Task RequireFolderAsync(Guid? folderId, DmsViewer viewer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(viewer);
        return RequireFolderCoreAsync(folderId, viewer, cancellationToken);
    }

    private async Task RequireFolderCoreAsync(Guid? folderId, DmsViewer viewer, CancellationToken cancellationToken)
    {
        if (folderId is not { } id)
        {
            return;
        }

        if (!await folders.AnyAsync(f => f.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw DmsDocumentErrors.FolderInvalid();
        }

        if (!viewer.IsManager && (await access.DeniedFolderIdsAsync(viewer.Role, cancellationToken).ConfigureAwait(false)).Contains(id))
        {
            throw DmsDocumentErrors.FolderInvalid();
        }
    }

    private async Task<DmsDocument> RequireVisibleCoreAsync(Guid id, DmsViewer viewer, CancellationToken cancellationToken)
    {
        var document = await documents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DmsErrors.DocumentNotFound();
        return await access.CanSeeDocumentAsync(id, viewer, cancellationToken).ConfigureAwait(false) ? document : throw DmsErrors.DocumentNotFound();
    }
}
