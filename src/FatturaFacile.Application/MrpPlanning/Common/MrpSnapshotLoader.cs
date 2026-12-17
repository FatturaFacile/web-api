// <copyright file="MrpSnapshotLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.MrpPlanning.Engine;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Routings;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MrpPlanning.Common;

/// <summary>Builds the input of a run from the manufacturing, inventory, sales and purchasing data.</summary>
/// <param name="items">The items.</param>
/// <param name="parameters">The item parameters.</param>
/// <param name="shutdowns">The closures.</param>
/// <param name="firm">The proposals.</param>
/// <param name="blocks">The schedule blocks.</param>
/// <param name="stock">The stock reader.</param>
/// <param name="orders">The open order reader.</param>
/// <param name="exploder">The bill of materials reader.</param>
/// <param name="boms">The bills of materials.</param>
/// <param name="catalog">The routing catalog.</param>
/// <param name="routingReader">The routing reader.</param>
/// <param name="calendars">The calendar reader.</param>
/// <param name="masterSchedule">The master schedule.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class MrpSnapshotLoader(
    IRepository<ManufacturingItem> items,
    IRepository<MrpItemParameter> parameters,
    IRepository<MrpShutdownPeriod> shutdowns,
    IRepository<MrpActionProposal> firm,
    IRepository<MrpScheduleBlock> blocks,
    MrpStockReader stock,
    MrpOpenOrderReader orders,
    BomExploder exploder,
    IRepository<BillOfMaterials> boms,
    RoutingCatalog catalog,
    RoutingReader routingReader,
    MrpCalendarReader calendars,
    IMrpMasterScheduleSource masterSchedule)
{
    private const int MaxPhantomDepth = 25;

    private const int ScheduleTailDays = 400;

    /// <summary>Loads the snapshot.</summary>
    /// <param name="settings">The run settings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The snapshot.</returns>
    public Task<MrpSnapshot> LoadAsync(RunParameters settings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return LoadCoreAsync(settings, cancellationToken);
    }

    private static IEnumerable<ShutdownRange> Defaults(string country, string key, int firstYear, int lastYear)
    {
        (int FromMonth, int FromDay, int ToMonth, int ToDay)[] ranges = country switch
        {
            "IT" => [(8, 10, 8, 20)],
            "CH" => [(7, 20, 8, 9), (12, 24, 1, 2)],
            _ => [],
        };
        for (var year = firstYear; year <= lastYear; year++)
        {
            foreach (var (fromMonth, fromDay, toMonth, toDay) in ranges)
            {
                var from = new DateOnly(year, fromMonth, fromDay);
                var to = new DateOnly(year, toMonth, toDay);
                yield return new ShutdownRange(key, from, to < from ? to.AddYears(1) : to);
            }
        }
    }

    private static bool IsPhantom(ManufacturingItem item) => string.Equals(item.ItemType, ManufacturingVocabulary.Phantom, StringComparison.Ordinal);

    private async Task<MrpSnapshot> LoadCoreAsync(RunParameters settings, CancellationToken cancellationToken)
    {
        var all = (await items.ListAsync(i => i.IsActive, cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var planned = all.Values.Where(i => !IsPhantom(i)).ToList();
        var extra = (await parameters.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.ItemId);
        var (position, products) = await stock.ReadAsync(planned, cancellationToken).ConfigureAwait(false);

        var data = new Dictionary<Guid, ItemPlanningData>();
        foreach (var item in planned)
        {
            var bom = await exploder.FindEffectiveAsync(item.Id, settings.Today, cancellationToken).ConfigureAwait(false);
            var components = bom is null ? [] : await CollapseAsync(bom, all, settings.Today, (1m, 0m), [item.Id], cancellationToken).ConfigureAwait(false);
            var operations = await OperationsAsync(item.Id, settings.Today, cancellationToken).ConfigureAwait(false);
            var parameter = extra.GetValueOrDefault(item.Id);
            var country = parameter?.SupplierCountry?.ToUpperInvariant();
            var (onHand, allocated) = position.GetValueOrDefault(item.Id);
            var multiple = item.LotSizeMultiple ?? 0m;
            var defaultRule = item.MinLotSize > 1m ? MrpVocabulary.MinimumOrderQuantity : MrpVocabulary.LotForLot;
            data[item.Id] = new ItemPlanningData(
                item.Id,
                item.ItemCode,
                item.EffectiveProcurementType,
                Math.Max(0, item.LeadTimeDays),
                item.SafetyStock,
                onHand,
                allocated,
                parameter?.ScrapPercentage ?? 0m,
                parameter?.LotSizingRule ?? (multiple > 0m ? MrpVocabulary.OrderMultiple : defaultRule),
                item.MinLotSize,
                multiple,
                parameter?.EoqQuantity ?? 0m,
                parameter?.FixedDaysOfSupply ?? 0,
                parameter?.SupplierId?.ToString() ?? (country is null ? null : "country:" + country),
                country,
                parameter?.CustomsClearanceDays,
                bom?.Id,
                components,
                operations);
        }

        var demands = new List<DemandLine>(await orders.SalesAsync(products, settings.HorizonEnd, cancellationToken).ConfigureAwait(false));
        demands.AddRange(await masterSchedule.ListAsync(settings.Today, settings.HorizonEnd, cancellationToken).ConfigureAwait(false));
        var supplies = new List<SupplyLine>(await orders.PurchasesAsync(products, settings.Today, cancellationToken).ConfigureAwait(false));
        supplies.AddRange(await orders.TransfersAsync(planned, settings.Today, cancellationToken).ConfigureAwait(false));
        foreach (var open in await orders.ProductionAsync(cancellationToken).ConfigureAwait(false))
        {
            var (order, remaining, lines) = open;
            if (data.ContainsKey(order.ItemId))
            {
                supplies.Add(new SupplyLine(MrpVocabulary.SupplyProductionOrder, order.Id.ToString(), order.ItemId, order.PlannedEndDate, remaining));
            }

            lines ??= await ExplodeOrderAsync(order, remaining, all, settings.Today, cancellationToken).ConfigureAwait(false);

            demands.AddRange(lines
                .Where(l => data.ContainsKey(l.ItemId) && l.Quantity > 0m)
                .Select(l => new DemandLine(MrpVocabulary.DemandProductionOrder, order.Id.ToString(), l.ItemId, order.PlannedStartDate, l.Quantity)));
        }

        var fixedBlocks = await FirmAsync(data, demands, supplies, cancellationToken).ConfigureAwait(false);
        var centers = data.Values.SelectMany(i => i.Operations).Select(o => o.WorkCenterId).Concat(fixedBlocks.Select(b => b.WorkCenterId));
        var (byCenter, alternatives) = await calendars.ReadAsync(centers, settings.Today, settings.HorizonEnd.AddDays(ScheduleTailDays), cancellationToken).ConfigureAwait(false);
        var closed = await ShutdownsAsync(data.Values, settings, cancellationToken).ConfigureAwait(false);
        return new MrpSnapshot(settings, data, demands, supplies, closed, byCenter, alternatives, fixedBlocks);
    }

    private async Task<IReadOnlyList<RoutingStep>> OperationsAsync(Guid itemId, DateOnly date, CancellationToken cancellationToken)
    {
        if (await catalog.FindEffectiveAsync(itemId, date, cancellationToken).ConfigureAwait(false) is not { } routing)
        {
            return [];
        }

        var operations = await routingReader.ListOperationsAsync(routing.Id, cancellationToken).ConfigureAwait(false);
        return [.. operations.Where(o => !o.IsSubcontracted).Select(o => new RoutingStep(o.Sequence, o.WorkCenterId, o.SetupTimeMinutes + o.TeardownTimeMinutes, o.RunTimeMinutesPerUnit))];
    }

    private async Task<List<MrpBomLine>> CollapseAsync(BillOfMaterials bom, Dictionary<Guid, ManufacturingItem> all, DateOnly date, (decimal Ratio, decimal Scrap) chain, HashSet<Guid> path, CancellationToken cancellationToken)
    {
        var lines = new List<MrpBomLine>();
        var basis = bom.BaseQuantity > 0m ? bom.BaseQuantity : 1m;
        foreach (var component in await exploder.ListLinesAsync(bom.Id, cancellationToken).ConfigureAwait(false))
        {
            if (!all.TryGetValue(component.ComponentItemId, out var child))
            {
                continue;
            }

            var yield = component.YieldPercentage > 0m ? component.YieldPercentage / 100m : 1m;
            var quantity = component.QuantityPer * chain.Ratio / basis / yield;
            var scrap = (((1m + (chain.Scrap / 100m)) * (1m + (component.ScrapPercentage / 100m))) - 1m) * 100m;
            var explode = (component.IsPhantom || IsPhantom(child)) && path.Count < MaxPhantomDepth;
            if (explode
                && !path.Contains(child.Id)
                && await exploder.FindEffectiveAsync(child.Id, date, cancellationToken).ConfigureAwait(false) is { } sub)
            {
                lines.AddRange(await CollapseAsync(sub, all, date, (quantity, scrap), [.. path, child.Id], cancellationToken).ConfigureAwait(false));
                continue;
            }

            lines.Add(new MrpBomLine(child.Id, Math.Round(quantity, 6, MidpointRounding.AwayFromZero), Math.Round(scrap, 4, MidpointRounding.AwayFromZero)));
        }

        return lines;
    }

    private async Task<IReadOnlyList<(Guid ItemId, decimal Quantity)>> ExplodeOrderAsync(ManufacturingProductionOrder order, decimal remaining, Dictionary<Guid, ManufacturingItem> all, DateOnly date, CancellationToken cancellationToken)
    {
        if (await boms.GetByIdAsync(order.BomId, cancellationToken).ConfigureAwait(false) is not { } bom)
        {
            return [];
        }

        var lines = await CollapseAsync(bom, all, date, (1m, 0m), [order.ItemId], cancellationToken).ConfigureAwait(false);
        return [.. lines.Select(l => (l.ChildItemId, LotSizing.Quantity(remaining * l.QuantityPer * (1m + (l.ScrapPercentage / 100m)))))];
    }

    private async Task<IReadOnlyList<ScheduleBlockPlan>> FirmAsync(Dictionary<Guid, ItemPlanningData> data, List<DemandLine> demands, List<SupplyLine> supplies, CancellationToken cancellationToken)
    {
        var committed = (await firm.ListAsync(p => p.Status == MrpVocabulary.Firm, cancellationToken).ConfigureAwait(false))
            .Where(p => MrpVocabulary.NewOrderTypes.Contains(p.ProposalType, StringComparer.Ordinal) && data.ContainsKey(p.ItemId))
            .ToList();
        foreach (var proposal in committed)
        {
            var item = data[proposal.ItemId];
            var type = string.Equals(proposal.ProposalType, MrpVocabulary.PurchaseProposal, StringComparison.Ordinal) ? MrpVocabulary.SupplyPurchaseOrder : MrpVocabulary.SupplyProductionOrder;
            supplies.Add(new SupplyLine(type, proposal.Id.ToString(), item.Id, proposal.NeedByDate, LotSizing.GoodOutput(proposal.SuggestedOrderQty, item.ScrapPercentage)));
            if (string.Equals(item.Procurement, ManufacturingVocabulary.Buy, StringComparison.Ordinal))
            {
                continue;
            }

            demands.AddRange(item.Components.Select(c => new DemandLine(
                MrpVocabulary.DemandProposal,
                proposal.Id.ToString(),
                c.ChildItemId,
                proposal.ReleaseOrderByDate,
                LotSizing.WithScrap(proposal.SuggestedOrderQty * c.QuantityPer, c.ScrapPercentage))));
        }

        var ids = committed.ConvertAll(p => p.Id);
        var fixedBlocks = await blocks.ListAsync(b => ids.Contains(b.ProposalId), cancellationToken).ConfigureAwait(false);
        return [.. fixedBlocks.Select(MrpPlanStore.ToPlan)];
    }

    private async Task<IReadOnlyList<ShutdownRange>> ShutdownsAsync(IEnumerable<ItemPlanningData> data, RunParameters settings, CancellationToken cancellationToken)
    {
        var today = settings.Today;
        var end = settings.HorizonEnd;
        var countries = data
            .Where(i => i.SupplierKey is not null && i.SupplierCountry is not null)
            .Select(i => (Key: i.SupplierKey!, Country: i.SupplierCountry!))
            .Distinct()
            .ToList();
        var ranges = new List<ShutdownRange>();
        foreach (var period in await shutdowns.ListAsync(p => p.EndsOn >= today && p.StartsOn <= end, cancellationToken).ConfigureAwait(false))
        {
            if (period.SupplierId is { } supplier)
            {
                ranges.Add(new ShutdownRange(supplier.ToString(), period.StartsOn, period.EndsOn));
            }
            else if (period.Country is { } country)
            {
                ranges.AddRange(countries.Where(c => string.Equals(c.Country, country, StringComparison.OrdinalIgnoreCase)).Select(c => new ShutdownRange(c.Key, period.StartsOn, period.EndsOn)));
            }
            else
            {
                ranges.Add(new ShutdownRange(SupplierKey: null, period.StartsOn, period.EndsOn));
            }
        }

        ranges.AddRange(countries.SelectMany(c => Defaults(c.Country, c.Key, today.Year - 1, end.Year)));
        return ranges;
    }
}
