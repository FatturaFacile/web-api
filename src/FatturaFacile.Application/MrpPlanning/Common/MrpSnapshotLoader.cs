// <copyright file="MrpSnapshotLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.MrpPlanning.Engine;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Routings;
using FatturaFacile.Application.ProductionPlanning;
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
/// <param name="exploder">The bill of materials reader.</param>
/// <param name="catalog">The routing catalog.</param>
/// <param name="routingReader">The routing reader.</param>
/// <param name="calendars">The calendar reader.</param>
/// <param name="masterSchedule">The master schedule.</param>
/// <param name="demandReader">The demand, supply, stock and explosion reader shared with the manufacturing MRP.</param>
/// <param name="transit">The transfer reader.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class MrpSnapshotLoader(
    IRepository<ManufacturingItem> items,
    IRepository<MrpItemParameter> parameters,
    IRepository<MrpShutdownPeriod> shutdowns,
    IRepository<MrpActionProposal> firm,
    IRepository<MrpScheduleBlock> blocks,
    BomExploder exploder,
    RoutingCatalog catalog,
    RoutingReader routingReader,
    MrpCalendarReader calendars,
    IMrpMasterScheduleSource masterSchedule,
    MrpDemandReader demandReader,
    MrpTransitReader transit)
{
    private const int ScheduleTailDays = 400;

    private const decimal ProbeQuantity = 10000m;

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

    private static decimal OnHand(ManufacturingItem item, MrpInputs inputs, Dictionary<Guid, DateOnly> covered) =>
        covered.ContainsKey(item.Id) ? item.SafetyStock : Free(item.Id, inputs);

    private static decimal Free(Guid itemId, MrpInputs inputs) => inputs.OnHand.TryGetValue(itemId, out var onHand) ? onHand : 0m;

    private static bool IsReplaced(DemandLine demand, Dictionary<Guid, DateOnly> covered) =>
        (string.Equals(demand.SourceType, MrpVocabulary.DemandSalesOrderLine, StringComparison.Ordinal) || string.Equals(demand.SourceType, "forecast", StringComparison.Ordinal))
        && covered.TryGetValue(demand.ItemId, out var last) && demand.Date <= last;

    private static bool IsPhantom(ManufacturingItem item) => string.Equals(item.ItemType, ManufacturingVocabulary.Phantom, StringComparison.Ordinal);

    private async Task<MrpSnapshot> LoadCoreAsync(RunParameters settings, CancellationToken cancellationToken)
    {
        var all = (await items.ListAsync(i => i.IsActive, cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var planned = all.Values.Where(i => !IsPhantom(i)).ToList();
        var extra = (await parameters.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.ItemId);
        var inputs = new MrpInputs(planned.ToDictionary(x => x.Id), settings.Today, settings.HorizonEnd);
        await demandReader.ReadAsync(inputs, cancellationToken).ConfigureAwait(false);

        // The released schedule replaces orders and forecasts up to its last receipt; it is already net of the opening stock,
        // so only the safety stock is left to net against it.
        var scheduled = await masterSchedule.ListAsync(settings.Today, settings.HorizonEnd, cancellationToken).ConfigureAwait(false);
        var covered = scheduled.GroupBy(d => d.ItemId).ToDictionary(g => g.Key, g => g.Max(d => d.Date));

        var data = new Dictionary<Guid, ItemPlanningData>();
        foreach (var item in planned)
        {
            var bom = await exploder.FindEffectiveAsync(item.Id, settings.Today, cancellationToken).ConfigureAwait(false);
            var components = bom is null ? [] : await ComponentsAsync(bom, settings.Today, cancellationToken).ConfigureAwait(false);
            var operations = await OperationsAsync(item.Id, settings.Today, cancellationToken).ConfigureAwait(false);
            var parameter = extra.GetValueOrDefault(item.Id);
            var country = parameter?.SupplierCountry?.ToUpperInvariant();
            var multiple = item.LotSizeMultiple ?? 0m;
            var defaultRule = item.MinLotSize > 1m ? MrpVocabulary.MinimumOrderQuantity : MrpVocabulary.LotForLot;
            data[item.Id] = new ItemPlanningData(
                item.Id,
                item.ItemCode,
                item.EffectiveProcurementType,
                Math.Max(0, item.LeadTimeDays),
                item.SafetyStock,
                OnHand(item, inputs, covered),
                Allocated: 0m,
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

        var demands = inputs.Demand
            .SelectMany(p => p.Value.Select(r => new DemandLine(r.Type, r.ReferenceId?.ToString() ?? string.Empty, p.Key, r.Date, r.Quantity)))
            .Where(d => !IsReplaced(d, covered))
            .ToList();
        demands.AddRange(scheduled);
        var supplies = inputs.Receipts
            .SelectMany(p => p.Value.Select(r => new SupplyLine(r.Type ?? MrpVocabulary.SupplyProductionOrder, r.ReferenceId?.ToString() ?? string.Empty, p.Key, r.Date, r.Quantity)))
            .ToList();
        supplies.AddRange(await transit.ReadAsync(planned, settings.Today, cancellationToken).ConfigureAwait(false));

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

    private async Task<IReadOnlyList<MrpBomLine>> ComponentsAsync(BillOfMaterials bom, DateOnly date, CancellationToken cancellationToken)
    {
        // The shared explosion is linear (per unit plus fixed scrap): two sizes give both terms.
        var one = await ExplodedAsync(bom, 1m, date, cancellationToken).ConfigureAwait(false);
        var many = await ExplodedAsync(bom, ProbeQuantity + 1m, date, cancellationToken).ConfigureAwait(false);
        var lines = new List<MrpBomLine>();
        foreach (var (component, quantity) in one)
        {
            var perUnit = (many[component] - quantity) / ProbeQuantity;
            lines.Add(new MrpBomLine(component, perUnit, Math.Max(0m, quantity - perUnit)));
        }

        return lines;
    }

    private async Task<Dictionary<Guid, decimal>> ExplodedAsync(BillOfMaterials bom, decimal quantity, DateOnly date, CancellationToken cancellationToken)
    {
        var rows = await demandReader.ComponentsAsync(bom, quantity, date, cancellationToken).ConfigureAwait(false);
        return rows.GroupBy(r => r.ItemId).ToDictionary(g => g.Key, g => g.Sum(r => r.Quantity));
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
                c.RequiredFor(proposal.SuggestedOrderQty))));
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
