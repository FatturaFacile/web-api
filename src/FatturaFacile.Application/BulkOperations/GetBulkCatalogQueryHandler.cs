// <copyright file="GetBulkCatalogQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="GetBulkCatalogQuery"/>.</summary>
/// <param name="mapper">The mapper.</param>
public sealed class GetBulkCatalogQueryHandler(IMapper mapper) : IRequestHandler<GetBulkCatalogQuery, BulkCatalogDto>
{
    /// <inheritdoc/>
    public Task<BulkCatalogDto> Handle(GetBulkCatalogQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        var entities = mapper.Map<IReadOnlyList<BulkEntityDto>>(BulkEntityRegistry.All);
        var normalizers = BulkQualityCatalog.Normalizers.Select(p => new BulkNormalizerDto(p.Key, [.. p.Value.Select(BulkValueNames.Of)])).ToList();
        return Task.FromResult(new BulkCatalogDto(
            entities,
            BulkValueNames.DedupeStrategies,
            BulkValueNames.UpdateModes,
            BulkFileReader.Delimiters,
            BulkFileReader.Encodings,
            normalizers,
            BulkValueNames.BulkUpdateModes));
    }
}
