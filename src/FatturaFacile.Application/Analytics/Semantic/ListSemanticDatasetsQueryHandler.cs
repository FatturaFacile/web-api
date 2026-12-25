// <copyright file="ListSemanticDatasetsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Describes the semantic layer.</summary>
/// <param name="catalog">The datasets.</param>
public sealed class ListSemanticDatasetsQueryHandler(SemanticCatalog catalog) : IRequestHandler<ListSemanticDatasetsQuery, IReadOnlyList<SemanticDatasetDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<SemanticDatasetDto>> Handle(ListSemanticDatasetsQuery request, CancellationToken cancellationToken)
    {
        var datasets = await catalog.ReadableAsync(cancellationToken).ConfigureAwait(false);
        return [.. datasets.Select(SemanticDatasetDto.From)];
    }
}
