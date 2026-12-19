// <copyright file="ListDocumentLinksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="ListDocumentLinksQuery"/>.</summary>
/// <param name="links">The links.</param>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The document finder.</param>
/// <param name="targets">The records a document can be linked to.</param>
public sealed class ListDocumentLinksQueryHandler(IRepository<DmsDocumentLink> links, DmsAccess access, DmsDocumentFinder finder, DmsLinkTargets targets)
    : IRequestHandler<ListDocumentLinksQuery, IReadOnlyList<DmsLinkDetailDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DmsLinkDetailDto>> Handle(ListDocumentLinksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<DmsLinkDetailDto>> HandleCoreAsync(ListDocumentLinksQuery request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var rows = await links.ListAsync(l => l.DocumentId == document.Id, cancellationToken).ConfigureAwait(false);
        var result = new List<DmsLinkDetailDto>(rows.Count);
        foreach (var link in rows.OrderBy(l => l.CreatedAt))
        {
            var label = await targets.FindLabelAsync(link.LinkableType, link.LinkableId, cancellationToken).ConfigureAwait(false);
            result.Add(new DmsLinkDetailDto(link.Id, link.LinkableType, link.LinkableId, label, label is not null, link.CreatedAt));
        }

        return result;
    }
}
