// <copyright file="ProductionReleaser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.ProductionMasterData.Routings;
using FatturaFacile.Application.ProductionMasterData.WorkCenters;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>Releases an order: components, reservations, operations and the frozen standard cost.</summary>
/// <param name="items">The items.</param>
/// <param name="boms">The boms.</param>
/// <param name="centers">The work centers.</param>
/// <param name="lines">The order lines.</param>
/// <param name="operations">The order operations.</param>
/// <param name="exploder">The BOM reader.</param>
/// <param name="routings">The routing reader.</param>
/// <param name="capacity">The work center calendars.</param>
/// <param name="issuer">The stock reservations.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class ProductionReleaser(
    IRepository<ManufacturingItem> items,
    IRepository<BillOfMaterials> boms,
    IRepository<ManufacturingWorkCenter> centers,
    IRepository<ProductionOrderLine> lines,
    IRepository<ProductionOrderOperation> operations,
    BomExploder exploder,
    RoutingReader routings,
    WorkCenterCapacityPlanner capacity,
    ProductionStockIssuer issuer)
{
    private const int MaxDepth = 25;

    private const int ScheduleDays = 365;

    /// <summary>Writes the lines and operations of the order and freezes its standard cost.</summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReleaseAsync(ManufacturingProductionOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return ReleaseCoreAsync(order, cancellationToken);
    }

    private static ProductionOrderLine Line(ManufacturingProductionOrder order, BillOfMaterialsComponent component, ManufacturingItem item, decimal gross) => new()
    {
        ProductionOrderId = order.Id,
        ItemId = item.Id,
        BomComponentId = component.Id,
        IssueMethod = component.IssueMethod,
        OperationSequence = component.OperationSequence,
        QuantityPerUnit = ProductionAmounts.UnitCost(gross / order.TargetQuantity),
        RequiredQuantity = gross,
        Uom = component.Uom,
        UnitCost = Math.Round(item.StandardUnitCost, 4, MidpointRounding.AwayFromZero),
        TotalCost = Math.Round(gross * item.StandardUnitCost, 4, MidpointRounding.AwayFromZero),
    };

    private static ProductionOrderOperation Operation(ManufacturingProductionOrder order, ManufacturingOperation step, ManufacturingWorkCenter center) => new()
    {
        ProductionOrderId = order.Id,
        OperationId = step.Id,
        Sequence = step.Sequence,
        OperationCode = step.OperationCode,
        Name = step.Name,
        WorkCenterId = center.Id,
        PlannedSetupMinutes = step.IsSubcontracted ? 0m : ProductionAmounts.Money(step.SetupTimeMinutes),
        PlannedRunMinutes = step.IsSubcontracted ? 0m : ProductionAmounts.Money(step.RunTimeMinutesPerUnit * order.TargetQuantity),
        PlannedLaborMinutes = ProductionAmounts.Money(step.LaborMinutesFor(order.TargetQuantity)),
        LaborRate = center.HourlyCostRate,
        OverheadRate = center.HourlyOverheadRate,
        IsSubcontracted = step.IsSubcontracted,
        SubcontractUnitCost = step.SubcontractUnitCost,
    };

    private async Task ReleaseCoreAsync(ManufacturingProductionOrder order, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(order.ItemId, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        var bom = await boms.GetByIdAsync(order.BomId, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        var warehouse = await issuer.RequireWarehouseAsync(order.WarehouseId, item, cancellationToken).ConfigureAwait(false);
        order.WarehouseId = warehouse.Id;
        order.ReceiptWarehouseId ??= warehouse.Id;

        var requirements = new List<(ProductionOrderLine Line, ManufacturingItem Component)>();
        await ExplodeAsync(order, bom, order.TargetQuantity, (1, [item.Id]), requirements, cancellationToken).ConfigureAwait(false);
        var material = 0m;
        foreach (var (line, component) in requirements)
        {
            var stockItem = await issuer.RequireStockItemAsync(component, cancellationToken).ConfigureAwait(false);
            line.WarehouseId = warehouse.Id;
            (line.ReservationId, line.AllocatedQuantity) = await issuer.ReserveAsync(stockItem, warehouse, line.RequiredQuantity, line.Id, cancellationToken).ConfigureAwait(false);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            material += line.RequiredQuantity * component.StandardUnitCost;
        }

        var (labor, overhead, subcontract) = await CopyOperationsAsync(order, cancellationToken).ConfigureAwait(false);
        var rolled = item.StandardCostRolledUpAt is not null;
        var quantity = order.TargetQuantity;
        order.StdUnitMaterialCost = ProductionAmounts.UnitCost(rolled ? item.StandardMaterialCost : material / quantity);
        order.StdUnitLaborCost = ProductionAmounts.UnitCost(rolled ? item.StandardLaborCost : labor / quantity);
        order.StdUnitOverheadCost = ProductionAmounts.UnitCost(rolled ? item.StandardOverheadCost : overhead / quantity);
        order.StdUnitSubcontractCost = ProductionAmounts.UnitCost(rolled ? item.StandardSubcontractCost : subcontract / quantity);
        order.StandardCostTotal = Math.Round(order.StandardUnitCost * quantity, 4, MidpointRounding.AwayFromZero);
    }

    private async Task ExplodeAsync(ManufacturingProductionOrder order, BillOfMaterials bom, decimal quantity, (int Level, HashSet<Guid> Path) walk, List<(ProductionOrderLine Line, ManufacturingItem Component)> rows, CancellationToken cancellationToken)
    {
        if (walk.Level > MaxDepth)
        {
            throw MasterDataErrors.BomTooDeep(MaxDepth);
        }

        var ratio = quantity / (bom.BaseQuantity > 0m ? bom.BaseQuantity : 1m);
        foreach (var component in await exploder.ListLinesAsync(bom.Id, cancellationToken).ConfigureAwait(false))
        {
            if (await items.GetByIdAsync(component.ComponentItemId, cancellationToken).ConfigureAwait(false) is not { } item)
            {
                continue;
            }

            if (!walk.Path.Add(item.Id))
            {
                throw MasterDataErrors.BomCircular([item.ItemCode, item.ItemCode]);
            }

            var gross = ProductionAmounts.Quantity(component.GrossQuantity(ratio));
            var phantom = component.IsPhantom || string.Equals(item.ItemType, ManufacturingVocabulary.Phantom, StringComparison.Ordinal);
            var child = phantom ? await exploder.FindEffectiveAsync(item.Id, order.PlannedStartDate, cancellationToken).ConfigureAwait(false) : null;
            if (child is not null)
            {
                await ExplodeAsync(order, child, gross, (walk.Level + 1, walk.Path), rows, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                rows.Add((Line(order, component, item, gross), item));
            }

            _ = walk.Path.Remove(item.Id);
        }
    }

    private async Task<(decimal Labor, decimal Overhead, decimal Subcontract)> CopyOperationsAsync(ManufacturingProductionOrder order, CancellationToken cancellationToken)
    {
        (decimal Labor, decimal Overhead, decimal Subcontract) totals = (0m, 0m, 0m);
        if (order.RoutingId is not { } routingId)
        {
            return totals;
        }

        var cursor = order.PlannedStartDate;
        var quantity = order.TargetQuantity;
        foreach (var step in await routings.ListOperationsAsync(routingId, cancellationToken).ConfigureAwait(false))
        {
            if (await centers.GetByIdAsync(step.WorkCenterId, cancellationToken).ConfigureAwait(false) is not { } center)
            {
                continue;
            }

            var operation = Operation(order, step, center);
            var (start, next) = await ScheduleAsync(center, cursor, operation.PlannedSetupMinutes + operation.PlannedRunMinutes, cancellationToken).ConfigureAwait(false);
            operation.ScheduledDate = start;
            await operations.AddAsync(operation, cancellationToken).ConfigureAwait(false);
            cursor = step.IsSubcontracted ? cursor : next;

            totals.Labor += operation.PlannedLaborMinutes / 60m * center.HourlyCostRate;
            totals.Overhead += step.MachineMinutesFor(quantity) / 60m * center.HourlyOverheadRate;
            totals.Subcontract += step.IsSubcontracted ? step.SubcontractUnitCost * quantity : 0m;
        }

        return totals;
    }

    private async Task<(DateOnly Start, DateOnly Next)> ScheduleAsync(ManufacturingWorkCenter center, DateOnly from, decimal minutes, CancellationToken cancellationToken)
    {
        var days = await capacity.ListAsync(center, from, from.AddDays(ScheduleDays - 1), cancellationToken).ConfigureAwait(false);
        DateOnly? start = null;
        var remaining = minutes;
        foreach (var day in days.Where(d => d.AvailableHours > 0m))
        {
            start ??= day.Date;
            remaining -= day.AvailableHours * 60m;
            if (remaining <= 0m)
            {
                return (start.Value, day.Date.AddDays(1));
            }
        }

        return (start ?? from, from.AddDays(ScheduleDays));
    }
}
