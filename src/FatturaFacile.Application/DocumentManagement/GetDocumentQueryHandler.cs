// <copyright file="GetDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="GetDocumentQuery"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="finder">The document finder.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetDocumentQueryHandler(DmsAccess access, DmsDocumentFinder finder, DmsDocumentPresenter presenter) : IRequestHandler<GetDocumentQuery, DmsDocumentDto>
{
    /// <inheritdoc/>
    public Task<DmsDocumentDto> Handle(GetDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsDocumentDto> HandleCoreAsync(GetDocumentQuery request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentOneAsync(document, cancellationToken).ConfigureAwait(false);
    }
}
