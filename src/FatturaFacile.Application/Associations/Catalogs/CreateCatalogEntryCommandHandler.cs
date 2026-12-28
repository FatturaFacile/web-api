// <copyright file="CreateCatalogEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>Handles <see cref="CreateCatalogEntryCommand"/>.</summary>
/// <param name="opener">The catalog opener.</param>
public sealed class CreateCatalogEntryCommandHandler(CatalogOpener opener) : IRequestHandler<CreateCatalogEntryCommand, IReadOnlyDictionary<string, object?>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> Handle(CreateCatalogEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, object?>> HandleCoreAsync(CreateCatalogEntryCommand request, CancellationToken cancellationToken)
    {
        var catalog = await opener.OpenAsync(request.Catalog, cancellationToken).ConfigureAwait(false);
        return await catalog.CreateAsync(request.Payload, cancellationToken).ConfigureAwait(false);
    }
}
