// <copyright file="ListLocationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Locations;

/// <summary>Handles <see cref="ListLocationsQuery"/> (Laravel "AssetCatalogController::locations").</summary>
/// <param name="locations">The locations.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListLocationsQueryHandler(IRepository<AssetLocation> locations, IMapper mapper)
    : IRequestHandler<ListLocationsQuery, IReadOnlyList<AssetLocationDto>>
{
    private const int Limit = 1000;

    /// <inheritdoc/>
    public Task<IReadOnlyList<AssetLocationDto>> Handle(ListLocationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<AssetLocationDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var found = await locations.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(l => l.Code, StringComparer.Ordinal).Take(Limit).Select(mapper.Map<AssetLocationDto>)];
    }
}
