// <copyright file="ProductionCostingReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Orders;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionOrders.Costing;

/// <summary>Presents production orders the way manufacturing costing reads them.</summary>
/// <param name="items">The items.</param>
/// <param name="boms">The revisions.</param>
/// <param name="coProducts">The secondary outputs.</param>
/// <param name="lines">The order components.</param>
/// <param name="operations">The order operations.</param>
/// <param name="exploder">The revision lines.</param>
public sealed class ProductionCostingReader(
    IRepository<ManufacturingItem> items,
    IRepository<BillOfMaterials> boms,
    IRepository<ManufacturingBomCoProduct> coProducts,
    IRepository<ProductionOrderLine> lines,
    IRepository<ProductionOrderOperation> operations,
    BomExploder exploder)
{
    /// <summary>Describes the orders.</summary>
    /// <param name="orders">The orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The descriptions.</returns>
    public Task<IReadOnlyList<CostingOrder>> DescribeAsync(IReadOnlyList<ManufacturingProductionOrder> orders, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(orders);
        return DescribeCoreAsync(orders, cancellationToken);
    }

    private static CostingOrderLine Line(ProductionOrderLine l) =>
        new(l.Id, l.ItemId, l.RequiredQuantity, l.QuantityPerUnit, l.UnitCost, l.ConsumedQuantity, l.IssuedCost, ScrappedQuantity: 0m);

    private static CostingOrderOperation Operation(ProductionOrderOperation o) =>
        new(o.Id, o.Sequence, o.OperationCode, o.Name, o.WorkCenterId, o.LaborRate, o.PlannedLaborMinutes, o.PlannedSetupMinutes, o.PlannedRunMinutes, o.ActualLaborMinutes, o.ActualLaborCost, o.ActualSetupMinutes, o.ActualRunMinutes);

    private async Task<IReadOnlyList<CostingOrder>> DescribeCoreAsync(IReadOnlyList<ManufacturingProductionOrder> orders, CancellationToken cancellationToken)
    {
        var ids = orders.Select(o => o.Id).ToList();
        var itemIds = orders.Select(o => o.ItemId).Distinct().ToList();
        var found = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var components = (await lines.ListAsync(l => ids.Contains(l.ProductionOrderId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.ProductionOrderId);
        var steps = (await operations.ListAsync(o => ids.Contains(o.ProductionOrderId), cancellationToken).ConfigureAwait(false)).ToLookup(o => o.ProductionOrderId);
        var structures = new Dictionary<Guid, CostingBom?>();
        var result = new List<CostingOrder>();
        foreach (var order in orders)
        {
            if (!structures.TryGetValue(order.BomId, out var bom))
            {
                bom = await StructureAsync(order.BomId, cancellationToken).ConfigureAwait(false);
                structures[order.BomId] = bom;
            }

            var item = found.GetValueOrDefault(order.ItemId);
            result.Add(new CostingOrder
            {
                Id = order.Id,
                Number = order.OrderNumber,
                Status = order.Status,
                ItemId = order.ItemId,
                ItemCode = item?.ItemCode ?? string.Empty,
                ItemName = item?.Name ?? string.Empty,
                UnitOfMeasure = order.Uom,
                Bom = bom,
                PlannedStartDate = order.PlannedStartDate,
                TargetQuantity = order.TargetQuantity,
                CompletedQuantity = order.CompletedQuantity,
                ScrappedQuantity = order.ScrappedQuantity,
                StandardUnitMaterialCost = order.StdUnitMaterialCost,
                StandardUnitLaborCost = order.StdUnitLaborCost,
                StandardUnitOverheadCost = order.StdUnitOverheadCost,
                StandardUnitSubcontractCost = order.StdUnitSubcontractCost,
                ActualMaterialCost = order.ActualMaterialCost,
                ActualLaborCost = order.ActualLaborCost,
                ActualOverheadCost = order.ActualOverheadCost,
                ActualSubcontractCost = order.ActualSubcontractCost,
                ReceivedValue = order.ReceivedValue,
                Lines = [.. components[order.Id].OrderBy(l => l.Id).Select(Line)],
                Operations = [.. steps[order.Id].OrderBy(o => o.Sequence).Select(Operation)],
            });
        }

        return result;
    }

    private async Task<CostingBom?> StructureAsync(Guid bomId, CancellationToken cancellationToken)
    {
        if (await boms.GetByIdAsync(bomId, cancellationToken).ConfigureAwait(false) is not { } bom)
        {
            return null;
        }

        var components = await exploder.ListLinesAsync(bomId, cancellationToken).ConfigureAwait(false);
        var outputs = await coProducts.ListAsync(c => c.BomId == bomId, cancellationToken).ConfigureAwait(false);
        return new CostingBom(
            bom.Id,
            bom.BaseQuantity,
            [.. components.Select(l => new CostingBomComponent(l.ComponentItemId, l.GrossQuantity(1m), l.ScrapPercentage))],
            [.. outputs.OrderBy(c => c.Id).Select(c => new CostingBomOutput(c.ProductItemId, c.ProductType, c.OutputRatioQty, c.CostAllocationPercentage))]);
    }
}
