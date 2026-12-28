// <copyright file="DeleteCatalogEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>Handles <see cref="DeleteCatalogEntryCommand"/>.</summary>
/// <param name="opener">The catalog opener.</param>
public sealed class DeleteCatalogEntryCommandHandler(CatalogOpener opener) : IRequestHandler<DeleteCatalogEntryCommand>
{
    /// <inheritdoc/>
    public Task Handle(DeleteCatalogEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(DeleteCatalogEntryCommand request, CancellationToken cancellationToken)
    {
        var catalog = await opener.OpenAsync(request.Catalog, cancellationToken).ConfigureAwait(false);
        await catalog.DeleteAsync(request.Id, cancellationToken).ConfigureAwait(false);
    }
}
