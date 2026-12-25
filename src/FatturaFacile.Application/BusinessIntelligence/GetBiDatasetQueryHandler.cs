// <copyright file="GetBiDatasetQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Describes one dataset.</summary>
/// <param name="reader">The dataset reader.</param>
public sealed class GetBiDatasetQueryHandler(BiDatasetReader reader) : IRequestHandler<GetBiDatasetQuery, BiDatasetDto>
{
    /// <inheritdoc />
    public Task<BiDatasetDto> Handle(GetBiDatasetQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reader.GetAsync(request.Key, cancellationToken);
    }
}
