// <copyright file="ListLotStockQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Handles <see cref="ListLotStockQuery"/> (the legacy "StockLotController@stock"): the stock records of the lots that have stock,
/// grouped by lot and warehouse.
/// </summary>
/// <param name="quants">The stock records.</param>
/// <param name="lots">The stock lots.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="clock">The clock.</param>
public sealed class ListLotStockQueryHandler(IRepository<StockQuant> quants, IRepository<StockLot> lots, BinLocator locator, IDateTimeProvider clock)
    : IRequestHandler<ListLotStockQuery, IReadOnlyList<LotStockRowDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LotStockRowDto>> Handle(ListLotStockQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<LotStockRowDto>> HandleCoreAsync(ListLotStockQuery request, CancellationToken cancellationToken)
    {
        var filterItem = request.StockItemRequested;
        var itemId = request.StockItemId ?? Guid.Empty;
        var rows = await quants.ListAsync(q => q.LotId != null && q.QuantityOnHand > 0m && (!filterItem || q.StockItemId == itemId), cancellationToken).ConfigureAwait(false);
        if (request.WarehouseRequested)
        {
            var inWarehouse = (await locator.BinIdsOfWarehouseAsync(request.WarehouseId ?? Guid.Empty, cancellationToken).ConfigureAwait(false)).ToHashSet();
            rows = [.. rows.Where(q => inWarehouse.Contains(q.WarehouseBinId))];
        }

        var lotIds = rows.Select(q => q.LotId!.Value).Distinct().ToArray();
        var lotById = lotIds.Length == 0 ? [] : (await lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        if (!string.IsNullOrEmpty(request.CertificationReference))
        {
            var reference = request.CertificationReference;
            rows = [.. rows.Where(q => lotById.TryGetValue(q.LotId!.Value, out var lot) && string.Equals(lot.CertificationReference, reference, StringComparison.Ordinal))];
        }

        var locations = await locator.LocateAsync([.. rows.Select(q => q.WarehouseBinId).Distinct()], cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var groups = new Dictionary<(Guid Lot, Guid? Warehouse), List<StockQuant>>();
        foreach (var quant in rows)
        {
            Guid? warehouse = locations.TryGetValue(quant.WarehouseBinId, out var location) ? location.WarehouseId : null;
            var key = (quant.LotId!.Value, warehouse);
            if (!groups.TryGetValue(key, out var members))
            {
                members = [];
                groups[key] = members;
            }

            members.Add(quant);
        }

        var result = new List<LotStockRowDto>(groups.Count);
        foreach (var ((lotId, warehouseId), members) in groups)
        {
            var lot = lotById.GetValueOrDefault(lotId);
            result.Add(new LotStockRowDto(
                lotId,
                lot?.LotNumber,
                members[0].StockItemId,
                warehouseId,
                lot?.ExpirationDate,
                lot?.EffectiveComplianceStatus(today) ?? StockLot.ComplianceReleased,
                lot?.IsQuarantined ?? false,
                lot?.CertificationScheme,
                lot?.CertificationReference,
                lot?.CertificationDate,
                members.Sum(q => q.QuantityOnHand),
                members.Sum(q => q.QuantityReserved)));
        }

        return result;
    }
}
