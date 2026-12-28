// <copyright file="UpdateCatalogEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>Handles <see cref="UpdateCatalogEntryCommand"/>.</summary>
/// <param name="opener">The catalog opener.</param>
public sealed class UpdateCatalogEntryCommandHandler(CatalogOpener opener) : IRequestHandler<UpdateCatalogEntryCommand, IReadOnlyDictionary<string, object?>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> Handle(UpdateCatalogEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, object?>> HandleCoreAsync(UpdateCatalogEntryCommand request, CancellationToken cancellationToken)
    {
        var catalog = await opener.OpenAsync(request.Catalog, cancellationToken).ConfigureAwait(false);
        return await catalog.UpdateAsync(request.Id, request.Payload, cancellationToken).ConfigureAwait(false);
    }
}
