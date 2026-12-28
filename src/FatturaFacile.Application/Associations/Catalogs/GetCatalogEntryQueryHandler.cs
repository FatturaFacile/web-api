// <copyright file="GetCatalogEntryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>Handles <see cref="GetCatalogEntryQuery"/>.</summary>
/// <param name="opener">The catalog opener.</param>
public sealed class GetCatalogEntryQueryHandler(CatalogOpener opener) : IRequestHandler<GetCatalogEntryQuery, IReadOnlyDictionary<string, object?>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> Handle(GetCatalogEntryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, object?>> HandleCoreAsync(GetCatalogEntryQuery request, CancellationToken cancellationToken)
    {
        var catalog = await opener.OpenAsync(request.Catalog, cancellationToken).ConfigureAwait(false);
        return await catalog.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
    }
}
