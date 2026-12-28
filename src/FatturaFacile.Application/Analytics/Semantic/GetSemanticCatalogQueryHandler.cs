// <copyright file="GetSemanticCatalogQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Describes the semantic layer.</summary>
/// <param name="catalog">The datasets.</param>
public sealed class GetSemanticCatalogQueryHandler(SemanticCatalog catalog) : IRequestHandler<GetSemanticCatalogQuery, SemanticCatalogDto>
{
    /// <inheritdoc/>
    public async Task<SemanticCatalogDto> Handle(GetSemanticCatalogQuery request, CancellationToken cancellationToken)
    {
        var datasets = await catalog.ReadableAsync(cancellationToken).ConfigureAwait(false);
        return new SemanticCatalogDto([.. datasets.Select(SemanticDatasetDto.From)]);
    }
}
