// <copyright file="GetSemanticDatasetQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Describes one dataset.</summary>
/// <param name="catalog">The datasets.</param>
public sealed class GetSemanticDatasetQueryHandler(SemanticCatalog catalog) : IRequestHandler<GetSemanticDatasetQuery, SemanticDatasetDto>
{
    /// <inheritdoc/>
    public Task<SemanticDatasetDto> Handle(GetSemanticDatasetQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Dataset, cancellationToken);
    }

    private async Task<SemanticDatasetDto> HandleCoreAsync(string key, CancellationToken cancellationToken)
    {
        var (_, dataset) = await catalog.ReadableAsync(key, cancellationToken).ConfigureAwait(false);
        return SemanticDatasetDto.From(await catalog.LocalizeAsync(dataset, locale: null, cancellationToken).ConfigureAwait(false));
    }
}
