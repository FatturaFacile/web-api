// <copyright file="ListLookupLocationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// Handles <see cref="ListLookupLocationsQuery"/> (Laravel "GoodsReceivingLookupService::locations").
/// </summary>
/// <param name="locations">The storage bins.</param>
public sealed class ListLookupLocationsQueryHandler(WarehouseLocations locations)
    : IRequestHandler<ListLookupLocationsQuery, IReadOnlyList<LocationLookupDto>>
{
    /// <summary>The most bins an answer carries.</summary>
    public const int Limit = 1000;

    /// <inheritdoc/>
    public Task<IReadOnlyList<LocationLookupDto>> Handle(ListLookupLocationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<LocationLookupDto>> HandleCoreAsync(ListLookupLocationsQuery request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            return [];
        }

        var rows = await locations.ListAsync(warehouseId, Limit, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(l => new LocationLookupDto(l.Id, l.Code, l.Path, l.ZoneType, string.Equals(l.ZoneType, "quarantine", StringComparison.Ordinal)))];
    }
}
