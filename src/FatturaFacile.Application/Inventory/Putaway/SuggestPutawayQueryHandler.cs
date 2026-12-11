// <copyright file="SuggestPutawayQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// Handles <see cref="SuggestPutawayQuery"/> (the legacy "PutawayController::suggest").
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="items">The stock items.</param>
/// <param name="suggester">The putaway suggester.</param>
public sealed class SuggestPutawayQueryHandler(IRepository<Warehouse> warehouses, IRepository<StockItem> items, PutawaySuggester suggester)
    : IRequestHandler<SuggestPutawayQuery, IReadOnlyList<PutawaySuggestionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PutawaySuggestionDto>> Handle(SuggestPutawayQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PutawaySuggestionDto>> HandleCoreAsync(SuggestPutawayQuery request, CancellationToken cancellationToken)
    {
        var warehouseId = request.WarehouseId.Value!.Value;
        var itemId = request.StockItemId.Value!.Value;
        var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), warehouseId);
        var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), itemId);
        var context = new PutawayContext(request.LotId.Value, request.TemperatureControl.Value, request.PackagingUnit.Value, request.AbcClass.Value);
        return await suggester
            .SuggestAsync(warehouse, item, InventoryMath.Quantity(request.Quantity.Value!.Value), request.Limit.Value ?? SuggestPutawayQuery.DefaultLimit, context, cancellationToken)
            .ConfigureAwait(false);
    }
}
