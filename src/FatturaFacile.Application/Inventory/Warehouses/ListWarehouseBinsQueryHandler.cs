// <copyright file="ListWarehouseBinsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Bins;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Handles <see cref="ListWarehouseBinsQuery"/>.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="reader">The structure reader.</param>
/// <param name="capacity">The capacity service.</param>
public sealed class ListWarehouseBinsQueryHandler(IRepository<Warehouse> warehouses, WarehouseStructureReader reader, WarehouseCapacityService capacity)
    : IRequestHandler<ListWarehouseBinsQuery, IReadOnlyList<BinDescriptionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<BinDescriptionDto>> Handle(ListWarehouseBinsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<BinDescriptionDto>> HandleCoreAsync(ListWarehouseBinsQuery request, CancellationToken cancellationToken)
    {
        _ = await warehouses.GetByIdAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), request.WarehouseId);
        var structure = await reader.ReadAsync([request.WarehouseId], cancellationToken).ConfigureAwait(false);
        IEnumerable<WarehouseBin> bins = structure.Bins;
        if (request.ZoneFilterRequested)
        {
            var zone = request.ZoneId ?? Guid.Empty;
            bins = structure.BinsOfZone(zone);
        }

        if (request.BinType is { } type)
        {
            bins = bins.Where(b => string.Equals(b.BinType, type, StringComparison.Ordinal));
        }

        return await capacity.DescribeAsync([.. bins.OrderBy(b => b.Code, StringComparer.Ordinal)], cancellationToken).ConfigureAwait(false);
    }
}
