// <copyright file="ShipmentWaybillBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.LoadUnits;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Builds the waybill of a shipment.
/// </summary>
/// <param name="lines">The unit content.</param>
/// <param name="items">The stock items.</param>
/// <param name="family">The nested units.</param>
public sealed class ShipmentWaybillBuilder(IRepository<LoadUnitItem> lines, IRepository<StockItem> items, LoadUnitFamily family)
{
    /// <summary>Builds the waybill.</summary>
    /// <param name="shipment">The shipment.</param>
    /// <param name="warehouse">The sending warehouse.</param>
    /// <param name="loads">The units with their gross weight.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The waybill.</returns>
    public Task<ShipmentWaybill> BuildAsync(WmsShipment shipment, Warehouse warehouse, IReadOnlyList<(LoadUnit Unit, decimal WeightKg)> loads, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(shipment);
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(loads);
        return BuildCoreAsync(shipment, warehouse, loads, cancellationToken);
    }

    private async Task<ShipmentWaybill> BuildCoreAsync(WmsShipment shipment, Warehouse warehouse, IReadOnlyList<(LoadUnit Unit, decimal WeightKg)> loads, CancellationToken cancellationToken)
    {
        var goods = new List<ShipmentWaybillGoods>(loads.Count);
        foreach (var (unit, weight) in loads)
        {
            var members = await family.IdsAsync(unit.Id, cancellationToken).ConfigureAwait(false);
            var content = await lines.ListAsync(l => members.Contains(l.LoadUnitId), cancellationToken).ConfigureAwait(false);
            var itemIds = content.Select(l => l.StockItemId).Distinct().ToList();
            var byId = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
            goods.Add(new ShipmentWaybillGoods(
                unit.Sscc,
                unit.Lpn,
                unit.ContainerType,
                weight,
                content.Select(l => new ShipmentWaybillItem(byId.GetValueOrDefault(l.StockItemId)?.Sku, byId.GetValueOrDefault(l.StockItemId)?.Name, l.Quantity)).ToList()));
        }

        var origin = string.IsNullOrWhiteSpace(warehouse.Country) ? null : warehouse.Country.ToUpperInvariant();
        return new ShipmentWaybill(
            new ShipmentWaybillSender(warehouse.Name, warehouse.City, warehouse.PostalCode, origin),
            new ShipmentRecipientDto(shipment.RecipientName, shipment.RecipientAddress, shipment.RecipientPostalCode, shipment.RecipientCity, shipment.RecipientPhone),
            goods,
            shipment.ParcelsCount + shipment.PalletsCount,
            shipment.GrossWeightKg,
            origin is not null && !string.Equals(origin, shipment.DestinationCountry, StringComparison.Ordinal),
            goods.Select(g => g.ContainerType).Distinct(StringComparer.Ordinal).ToList());
    }
}
