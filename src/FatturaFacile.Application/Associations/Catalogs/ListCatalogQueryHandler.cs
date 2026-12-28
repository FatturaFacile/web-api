// <copyright file="ListCatalogQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>Handles <see cref="ListCatalogQuery"/>.</summary>
/// <param name="opener">The catalog opener.</param>
public sealed class ListCatalogQueryHandler(CatalogOpener opener) : IRequestHandler<ListCatalogQuery, GridResult<IReadOnlyDictionary<string, object?>>>
{
    /// <inheritdoc/>
    public Task<GridResult<IReadOnlyDictionary<string, object?>>> Handle(ListCatalogQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<IReadOnlyDictionary<string, object?>>> HandleCoreAsync(ListCatalogQuery request, CancellationToken cancellationToken)
    {
        var catalog = await opener.OpenAsync(request.Catalog, cancellationToken).ConfigureAwait(false);
        return await catalog.ListAsync(request.Grid, cancellationToken).ConfigureAwait(false);
    }
}
