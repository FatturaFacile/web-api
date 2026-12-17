// <copyright file="GetWhereUsedImpactQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Items;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.WhereUsed;

/// <summary>Implodes the item and collects the open orders and stock of it and of its parents.</summary>
/// <param name="sender">The sender, for the implosion of manufacturing.</param>
/// <param name="items">The items.</param>
/// <param name="supply">The purchase orders and stock.</param>
/// <param name="production">The production orders.</param>
public sealed class GetWhereUsedImpactQueryHandler(ISender sender, IRepository<ManufacturingItem> items, PlmSupplyReader supply, IPlmOpenProductionOrders production)
    : IRequestHandler<GetWhereUsedImpactQuery, WhereUsedImpactDto>
{
    /// <inheritdoc/>
    public Task<WhereUsedImpactDto> Handle(GetWhereUsedImpactQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WhereUsedImpactDto> HandleCoreAsync(GetWhereUsedImpactQuery request, CancellationToken cancellationToken)
    {
        var implosion = await sender.Send(new GetItemImplosionQuery(request.ItemId, request.Date), cancellationToken).ConfigureAwait(false);
        List<Guid> ids = [.. implosion.Parents.Select(p => p.ParentItemId).Prepend(implosion.ItemId).Distinct()];
        var affected = await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        return new WhereUsedImpactDto
        {
            ItemId = implosion.ItemId,
            ItemCode = implosion.ItemCode,
            ItemName = affected.First(i => i.Id == implosion.ItemId).Name,
            Date = implosion.Date,
            Parents = implosion.Parents,
            TopLevel = implosion.TopLevel,
            OpenPurchaseOrders = await supply.ListOpenPurchaseOrdersAsync(affected, cancellationToken).ConfigureAwait(false),
            OpenProductionOrders = await production.ListAsync(ids, cancellationToken).ConfigureAwait(false),
            WarehouseStockLots = await supply.ListStockAsync(affected, cancellationToken).ConfigureAwait(false),
        };
    }
}
