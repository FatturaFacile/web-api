// <copyright file="ListLookupWarehousesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// Handles <see cref="ListLookupWarehousesQuery"/> (Laravel "GoodsReceivingLookupService::warehouses").
/// </summary>
/// <param name="warehouses">The warehouses.</param>
public sealed class ListLookupWarehousesQueryHandler(IRepository<Warehouse> warehouses)
    : IRequestHandler<ListLookupWarehousesQuery, IReadOnlyList<WarehouseLookupDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<WarehouseLookupDto>> Handle(ListLookupWarehousesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<WarehouseLookupDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await warehouses.ListAsync(w => w.IsActive, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(w => w.Code, StringComparer.Ordinal).Select(w => new WarehouseLookupDto(w.Id, w.Code, w.Name))];
    }
}
