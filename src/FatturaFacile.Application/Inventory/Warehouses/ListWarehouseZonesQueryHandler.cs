// <copyright file="ListWarehouseZonesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Handles <see cref="ListWarehouseZonesQuery"/>.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="reader">The structure reader.</param>
public sealed class ListWarehouseZonesQueryHandler(IRepository<Warehouse> warehouses, WarehouseStructureReader reader)
    : IRequestHandler<ListWarehouseZonesQuery, IReadOnlyList<WarehouseZoneDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<WarehouseZoneDto>> Handle(ListWarehouseZonesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<WarehouseZoneDto>> HandleCoreAsync(ListWarehouseZonesQuery request, CancellationToken cancellationToken)
    {
        _ = await warehouses.GetByIdAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), request.WarehouseId);
        var structure = await reader.ReadAsync([request.WarehouseId], cancellationToken).ConfigureAwait(false);
        return [.. structure.Zones.Select(z => new WarehouseZoneDto(z.Id, z.WarehouseId, z.Code, z.Name, z.ZoneType, structure.BinsOfZone(z.Id).Count))];
    }
}
