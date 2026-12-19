// <copyright file="DmsDossierFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Finds the dossier of a record: the documents linked to it that the viewer may see.</summary>
/// <param name="targets">The records a document can be linked to.</param>
/// <param name="links">The links.</param>
/// <param name="access">The access rules.</param>
public sealed class DmsDossierFinder(DmsLinkTargets targets, IRepository<DmsDocumentLink> links, DmsAccess access)
{
    /// <summary>Requires a type of record that has dossiers and a record of that type.</summary>
    /// <param name="type">The type of the record.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the record is called.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The type is unknown or the record does not exist.</exception>
    public Task<string> RequireAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(type);
        return RequireCoreAsync(type, id, cancellationToken);
    }

    /// <summary>Builds the query of the documents of a dossier the viewer may see.</summary>
    /// <param name="viewer">Who asks.</param>
    /// <param name="type">The type of the record.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public Task<IQueryable<DmsDocument>> DocumentsAsync(DmsViewer viewer, string type, Guid id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(viewer);
        ArgumentNullException.ThrowIfNull(type);
        return DocumentsCoreAsync(viewer, type, id, cancellationToken);
    }

    private async Task<string> RequireCoreAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        var label = targets.Supports(type) ? await targets.FindLabelAsync(type, id, cancellationToken).ConfigureAwait(false) : null;
        return label ?? throw DmsDocumentErrors.DossierNotFound();
    }

    private async Task<IQueryable<DmsDocument>> DocumentsCoreAsync(DmsViewer viewer, string type, Guid id, CancellationToken cancellationToken)
    {
        var visible = await access.VisibleDocumentsAsync(viewer, cancellationToken).ConfigureAwait(false);
        var linked = links.Query().Where(l => l.LinkableType == type && l.LinkableId == id);
        return visible.Where(d => linked.Any(l => l.DocumentId == d.Id));
    }
}
