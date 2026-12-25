// <copyright file="ListBiDatasetsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Lists the datasets of the explorer.</summary>
/// <param name="reader">The dataset reader.</param>
public sealed class ListBiDatasetsQueryHandler(BiDatasetReader reader) : IRequestHandler<ListBiDatasetsQuery, IReadOnlyList<BiDatasetDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<BiDatasetDto>> Handle(ListBiDatasetsQuery request, CancellationToken cancellationToken) =>
        reader.ListAsync(cancellationToken);
}
