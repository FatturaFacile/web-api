// <copyright file="ListDocumentVersionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="ListDocumentVersionsQuery"/>.</summary>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The document finder.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListDocumentVersionsQueryHandler(DmsAccess access, DmsDocumentFinder finder, DmsDocumentPresenter presenter)
    : IRequestHandler<ListDocumentVersionsQuery, IReadOnlyList<DmsDocumentVersionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DmsDocumentVersionDto>> Handle(ListDocumentVersionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<DmsDocumentVersionDto>> HandleCoreAsync(ListDocumentVersionsQuery request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var presented = await presenter.PresentOneAsync(document, cancellationToken).ConfigureAwait(false);
        return presented.Versions ?? [];
    }
}
