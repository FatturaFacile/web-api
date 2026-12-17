// <copyright file="ItemCostRollup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.ProductionMasterData.Routings;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>
/// Multi-level standard cost rollup. A purchased item (or one without an effective bill) costs its standard cost; a made
/// item costs its components at their rolled up cost plus labor, overhead and subcontracting of its effective routing.
/// Every made level is stored on its item. Phantom components are replaced by their own components.
/// </summary>
/// <param name="items">The items.</param>
/// <param name="centers">The work centers.</param>
/// <param name="exploder">The bill reader.</param>
/// <param name="catalog">The routing finder.</param>
/// <param name="reader">The routing reader.</param>
/// <param name="clock">The clock.</param>
public sealed class ItemCostRollup(
    IRepository<ManufacturingItem> items,
    IRepository<ManufacturingWorkCenter> centers,
    BomExploder exploder,
    RoutingCatalog catalog,
    RoutingReader reader,
    IDateTimeProvider clock)
{
    private const int MaxDepth = 25;

    /// <summary>Rolls up the item; the caller saves the changes.</summary>
    /// <param name="item">The item.</param>
    /// <param name="date">The date of the effective bills and routings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cost.</returns>
    public Task<ItemCostDto> RollUpAsync(ManufacturingItem item, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return RollUpAsyncCoreAsync(item, date, [], [], cancellationToken);
    }

    private async Task<ItemCostDto> RollUpAsyncCoreAsync(
        ManufacturingItem item,
        DateOnly date,
        HashSet<Guid> path,
        Dictionary<Guid, ItemCostDto> done,
        CancellationToken cancellationToken)
    {
        if (done.TryGetValue(item.Id, out var known))
        {
            return known;
        }

        if (!path.Add(item.Id))
        {
            throw MasterDataErrors.BomCircular([item.ItemCode, item.ItemCode]);
        }

        if (path.Count > MaxDepth)
        {
            throw MasterDataErrors.BomTooDeep(MaxDepth);
        }

        var bom = string.Equals(item.EffectiveProcurementType, ManufacturingVocabulary.Buy, StringComparison.Ordinal)
            ? null
            : await exploder.FindEffectiveAsync(item.Id, date, cancellationToken).ConfigureAwait(false);
        ItemCostDto result;
        if (bom is null)
        {
            var unit = MasterDataRules.Round(item.StandardCost);
            result = new ItemCostDto(item.Id, unit, 0m, 0m, 0m, unit, []);
        }
        else
        {
            result = await MadeAsync(item, bom, date, path, done, cancellationToken).ConfigureAwait(false);
        }

        _ = path.Remove(item.Id);
        done[item.Id] = result;
        return result;
    }

    private async Task<ItemCostDto> MadeAsync(
        ManufacturingItem item,
        BillOfMaterials bom,
        DateOnly date,
        HashSet<Guid> path,
        Dictionary<Guid, ItemCostDto> done,
        CancellationToken cancellationToken)
    {
        var baseQuantity = bom.BaseQuantity > 0m ? bom.BaseQuantity : 1m;
        var requirements = new List<(ManufacturingItem Item, decimal Quantity)>();
        await RequireAsync(bom, baseQuantity, date, 1, requirements, cancellationToken).ConfigureAwait(false);
        var material = 0m;
        var components = new List<ItemCostComponentDto>(requirements.Count);
        foreach (var (component, quantity) in requirements)
        {
            var cost = (await RollUpAsyncCoreAsync(component, date, path, done, cancellationToken).ConfigureAwait(false)).Total;
            material += quantity * cost;
            components.Add(new ItemCostComponentDto(component.Id, MasterDataRules.Round(quantity / baseQuantity), cost, MasterDataRules.Round(quantity * cost / baseQuantity)));
        }

        var (labor, overhead, subcontract) = await ConversionAsync(item.Id, baseQuantity, date, cancellationToken).ConfigureAwait(false);
        var materialUnit = MasterDataRules.Round(material / baseQuantity);
        var laborUnit = MasterDataRules.Round(labor / baseQuantity);
        var overheadUnit = MasterDataRules.Round(overhead / baseQuantity);
        var subcontractUnit = MasterDataRules.Round(subcontract / baseQuantity);
        var total = materialUnit + laborUnit + overheadUnit + subcontractUnit;

        item.StandardMaterialCost = materialUnit;
        item.StandardLaborCost = laborUnit;
        item.StandardOverheadCost = overheadUnit;
        item.StandardSubcontractCost = subcontractUnit;
        item.StandardCost = total;
        item.StandardCostRolledUpAt = clock.UtcNow;
        items.Update(item);
        return new ItemCostDto(item.Id, materialUnit, laborUnit, overheadUnit, subcontractUnit, total, components);
    }

    private async Task RequireAsync(
        BillOfMaterials bom,
        decimal quantity,
        DateOnly date,
        int level,
        List<(ManufacturingItem Item, decimal Quantity)> requirements,
        CancellationToken cancellationToken)
    {
        if (level > MaxDepth)
        {
            throw MasterDataErrors.BomTooDeep(MaxDepth);
        }

        var ratio = quantity / (bom.BaseQuantity > 0m ? bom.BaseQuantity : 1m);
        foreach (var line in await exploder.ListLinesAsync(bom.Id, cancellationToken).ConfigureAwait(false))
        {
            if (await items.GetByIdAsync(line.ComponentItemId, cancellationToken).ConfigureAwait(false) is not { } component)
            {
                continue;
            }

            var gross = line.GrossQuantity(ratio);
            var phantom = line.IsPhantom || string.Equals(component.ItemType, ManufacturingVocabulary.Phantom, StringComparison.Ordinal);
            var child = phantom ? await exploder.FindEffectiveAsync(component.Id, date, cancellationToken).ConfigureAwait(false) : null;
            if (child is null)
            {
                requirements.Add((component, gross));
            }
            else
            {
                await RequireAsync(child, gross, date, level + 1, requirements, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private async Task<(decimal Labor, decimal Overhead, decimal Subcontract)> ConversionAsync(Guid itemId, decimal quantity, DateOnly date, CancellationToken cancellationToken)
    {
        if (await catalog.FindEffectiveAsync(itemId, date, cancellationToken).ConfigureAwait(false) is not { } routing)
        {
            return (0m, 0m, 0m);
        }

        var labor = 0m;
        var overhead = 0m;
        var subcontract = 0m;
        foreach (var operation in await reader.ListOperationsAsync(routing.Id, cancellationToken).ConfigureAwait(false))
        {
            if (operation.IsSubcontracted)
            {
                subcontract += operation.SubcontractUnitCost * quantity;
                continue;
            }

            var center = await centers.GetByIdAsync(operation.WorkCenterId, cancellationToken).ConfigureAwait(false);
            labor += operation.LaborMinutesFor(quantity) / 60m * (center?.HourlyCostRate ?? 0m);
            overhead += operation.MachineMinutesFor(quantity) / 60m * (center?.HourlyOverheadRate ?? 0m);
        }

        return (labor, overhead, subcontract);
    }
}
