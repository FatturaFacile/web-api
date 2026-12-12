// <copyright file="GetPickingLookupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Wms.Lookups;

/// <summary>
/// Handles <see cref="GetPickingLookupsQuery"/> (Laravel "PickingLookupController::index").
/// </summary>
/// <param name="carriers">The shipping carriers.</param>
/// <param name="categories">The stock item categories.</param>
public sealed class GetPickingLookupsQueryHandler(IRepository<ShippingCarrier> carriers, IRepository<StockItemCategory> categories)
    : IRequestHandler<GetPickingLookupsQuery, PickingLookupsDto>
{
    /// <inheritdoc/>
    public Task<PickingLookupsDto> Handle(GetPickingLookupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<PickingLookupsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var carrierRows = await carriers.ListAsync(c => c.IsActive, cancellationToken).ConfigureAwait(false);
        var categoryRows = await categories.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return new PickingLookupsDto(
            [.. carrierRows.OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase).Select(c => new WmsRefDto(c.Id, c.Code, c.Name))],
            [.. categoryRows.OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase).Select(c => new WmsRefDto(c.Id, c.Code, c.Name))]);
    }
}
