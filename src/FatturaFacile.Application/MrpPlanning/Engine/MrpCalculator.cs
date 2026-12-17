// <copyright file="MrpCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.MrpPlanning;

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>
/// Time-phased netting in low-level-code order: projected = previous + receipts - gross, starting at on hand minus
/// allocated; the safety stock is a floor of the projection. Shortfalls become lot-sized planned orders that explode into
/// dependent demand; open receipts get expedite, defer and cancel advice; production orders are then scheduled.
/// </summary>
public static class MrpCalculator
{
    private const int DefaultCustomsDays = 2;

    /// <summary>Calculates the plan.</summary>
    /// <param name="snapshot">The input.</param>
    /// <returns>The proposals and blocks.</returns>
    /// <exception cref="BomCycleException">The bills contain a cycle.</exception>
    public static MrpResult Calculate(MrpSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var parameters = snapshot.Parameters;
        var calendar = new PlanningCalendar(snapshot.Shutdowns, parameters.ApplyShutdowns);
        var levels = LowLevelCodes.Compute(snapshot.Items);
        var demands = new Dictionary<Guid, List<DemandLine>>();
        foreach (var demand in snapshot.Demands.Where(d => snapshot.Items.ContainsKey(d.ItemId) && d.Date <= parameters.HorizonEnd && d.Quantity > 0m))
        {
            Add(demands, demand with { Date = Later(parameters.Today, demand.Date) });
        }

        var supplies = snapshot.Supplies.Where(s => s.Quantity > 0m).ToLookup(s => s.ItemId);
        var proposals = new List<PlannedProposal>();
        foreach (var item in snapshot.Items.Values.OrderBy(i => levels[i.Id]).ThenBy(i => i.Code, StringComparer.Ordinal))
        {
            var lines = demands.TryGetValue(item.Id, out var found) ? found.OrderBy(l => l.Date).ToList() : [];
            var receipts = supplies[item.Id].ToList();
            foreach (var proposal in Net(item, lines, receipts, parameters, calendar))
            {
                proposal.LowLevelCode = levels[item.Id];
                proposals.Add(proposal);
                if (string.Equals(item.Procurement, ManufacturingVocabulary.Buy, StringComparison.Ordinal))
                {
                    continue;
                }

                foreach (var component in item.Components)
                {
                    var quantity = LotSizing.WithScrap(proposal.SuggestedQty * component.QuantityPer, component.ScrapPercentage);
                    if (quantity > 0m)
                    {
                        Add(demands, new DemandLine(MrpVocabulary.DemandProposal, proposal.Id.ToString(), component.ChildItemId, Later(parameters.Today, proposal.ReleaseBy), quantity));
                    }
                }
            }

            foreach (var advice in Advise(item, lines, receipts, parameters.Today))
            {
                advice.LowLevelCode = levels[item.Id];
                proposals.Add(advice);
            }
        }

        var blocks = Schedule(proposals, snapshot);
        return new MrpResult(proposals, blocks, levels.Count == 0 ? 0 : levels.Values.Max());
    }

    private static void Add(Dictionary<Guid, List<DemandLine>> demands, DemandLine line)
    {
        if (!demands.TryGetValue(line.ItemId, out var list))
        {
            demands[line.ItemId] = list = [];
        }

        list.Add(line);
    }

    private static DateOnly Later(DateOnly first, DateOnly second) => first > second ? first : second;

    private static SortedDictionary<DateOnly, decimal> Totals(IEnumerable<(DateOnly Date, decimal Quantity)> rows)
    {
        var totals = new SortedDictionary<DateOnly, decimal>();
        foreach (var (date, quantity) in rows)
        {
            totals[date] = totals.GetValueOrDefault(date) + quantity;
        }

        return totals;
    }

    private static IEnumerable<PlannedProposal> Net(ItemPlanningData item, List<DemandLine> lines, List<SupplyLine> supplies, RunParameters parameters, PlanningCalendar calendar)
    {
        var gross = Totals(lines.Select(l => (l.Date, l.Quantity)));
        var receipts = Totals(supplies.Select(s => (Later(parameters.Today, s.Date), s.Quantity)));
        var projected = item.OnHand - item.Allocated;
        foreach (var date in gross.Keys.Concat(receipts.Keys).Append(parameters.Today).Distinct().Order())
        {
            var dayGross = gross.GetValueOrDefault(date);
            projected += receipts.GetValueOrDefault(date) - dayGross;
            if (projected >= item.SafetyStock)
            {
                continue;
            }

            var shortfall = item.SafetyStock - projected;
            var window = string.Equals(item.LotRule, MrpVocabulary.FixedDaysOfSupply, StringComparison.Ordinal)
                ? WindowShortfall(item, date, projected, gross, receipts)
                : 0m;
            var quantity = LotSizing.OrderQuantity(item, shortfall, window);
            var proposal = Build(item, date, parameters, calendar, projected);
            proposal.GrossQty = dayGross;
            proposal.ProjectedOnHandQty = projected;
            proposal.NetQty = proposal.RequiredQty = shortfall;
            proposal.SuggestedQty = quantity;
            proposal.Pegging = Peg(lines.Where(l => l.Date == date), shortfall, item);

            // Rounding of the good output must not open a phantom shortfall.
            projected = Math.Max(projected + LotSizing.GoodOutput(quantity, item.ScrapPercentage), item.SafetyStock);
            yield return proposal;
        }
    }

    private static decimal WindowShortfall(ItemPlanningData item, DateOnly date, decimal projected, SortedDictionary<DateOnly, decimal> gross, SortedDictionary<DateOnly, decimal> receipts)
    {
        if (item.FixedDays <= 1)
        {
            return 0m;
        }

        var end = date.AddDays(item.FixedDays - 1);
        var running = projected
            - gross.Where(p => p.Key > date && p.Key <= end).Sum(p => p.Value)
            + receipts.Where(p => p.Key > date && p.Key <= end).Sum(p => p.Value);
        return Math.Max(0m, item.SafetyStock - running);
    }

    private static PlannedProposal Build(ItemPlanningData item, DateOnly needBy, RunParameters parameters, PlanningCalendar calendar, decimal projectedBefore)
    {
        var customs = CustomsDays(item, parameters);
        var proposal = new PlannedProposal
        {
            ItemId = item.Id,
            BomId = item.BomId,
            NeedBy = needBy,
            Type = item.Procurement switch
            {
                ManufacturingVocabulary.Buy => MrpVocabulary.PurchaseProposal,
                ManufacturingVocabulary.Make => MrpVocabulary.ProductionProposal,
                _ => MrpVocabulary.SubcontractProposal,
            },
        };
        bool shifted;
        if (parameters.Backward)
        {
            // Customs clearance sits between shipment and receipt: it comes off the need date before the supplier lead time.
            (var release, shifted) = calendar.Subtract(needBy.AddDays(-customs), item.LeadTimeDays, item.SupplierKey);
            proposal.ReleaseBy = proposal.PlannedStart = release;
            proposal.PlannedEnd = needBy;
            if (release < parameters.Today)
            {
                proposal.AddException(MrpVocabulary.PastDueRelease);
            }
        }
        else
        {
            var release = calendar.NextWorkingDay(parameters.Today, item.SupplierKey);
            var (end, moved) = calendar.Add(release, item.LeadTimeDays, item.SupplierKey);
            shifted = moved || release != parameters.Today;
            proposal.ReleaseBy = proposal.PlannedStart = release;
            proposal.PlannedEnd = end.AddDays(customs);
            if (proposal.PlannedEnd > needBy)
            {
                proposal.AddException(MrpVocabulary.LateDelivery);
            }
        }

        if (shifted)
        {
            proposal.AddException(MrpVocabulary.HolidayShiftApplied);
        }

        if (customs > 0)
        {
            proposal.AddException(MrpVocabulary.CustomsLeadTimeApplied);
        }

        if (item.SafetyStock > 0m && projectedBefore >= 0m)
        {
            proposal.AddException(MrpVocabulary.BelowSafetyStock);
        }

        return proposal;
    }

    private static List<MrpPeg> Peg(IEnumerable<DemandLine> lines, decimal shortfall, ItemPlanningData item)
    {
        var remaining = shortfall;
        var pegs = new List<MrpPeg>();
        foreach (var line in lines.TakeWhile(_ => remaining > 0m))
        {
            var take = Math.Min(remaining, line.Quantity);
            pegs.Add(new MrpPeg(line.SourceType, line.SourceId, take));
            remaining -= take;
        }

        if (remaining > 0m && item.SafetyStock > 0m)
        {
            var take = Math.Min(remaining, item.SafetyStock);
            pegs.Add(new MrpPeg(MrpVocabulary.DemandSafetyStock, item.Id.ToString(), take));
            remaining -= take;
        }

        if (remaining > 0m)
        {
            pegs.Add(new MrpPeg(MrpVocabulary.DemandAllocation, item.Id.ToString(), remaining));
        }

        return pegs;
    }

    private static int CustomsDays(ItemPlanningData item, RunParameters parameters)
    {
        if (!parameters.IncludeCustoms || string.Equals(item.Procurement, ManufacturingVocabulary.Make, StringComparison.Ordinal) || item.SupplierCountry is null)
        {
            return 0;
        }

        var supplierSwiss = string.Equals(item.SupplierCountry, "CH", StringComparison.OrdinalIgnoreCase);
        var homeSwiss = string.Equals(parameters.TenantCountry, "CH", StringComparison.OrdinalIgnoreCase);
        return supplierSwiss == homeSwiss ? 0 : Math.Max(0, item.CustomsDays ?? DefaultCustomsDays);
    }

    private static IEnumerable<PlannedProposal> Advise(ItemPlanningData item, List<DemandLine> lines, List<SupplyLine> supplies, DateOnly today)
    {
        for (var index = 0; index < supplies.Count; index++)
        {
            var supply = supplies[index];
            if (string.Equals(supply.Type, MrpVocabulary.SupplyInTransit, StringComparison.Ordinal))
            {
                continue;
            }

            var needed = FirstShortage(item, lines, supplies.Where((_, other) => other != index), today);
            var current = Later(today, supply.Date);
            if (needed == current)
            {
                continue;
            }

            var (type, code) = needed switch
            {
                null => (MrpVocabulary.CancelProposal, MrpVocabulary.ExcessSupply),
                { } day when day < current => (MrpVocabulary.ExpediteProposal, MrpVocabulary.Expedite),
                _ => (MrpVocabulary.DeferProposal, MrpVocabulary.Defer),
            };
            var target = needed ?? current;
            var advice = new PlannedProposal
            {
                Type = type,
                ItemId = item.Id,
                RequiredQty = supply.Quantity,
                SuggestedQty = supply.Quantity,
                NeedBy = target,
                ReleaseBy = current,
                PlannedStart = current,
                PlannedEnd = target,
                Pegging = [.. lines.Where(l => l.Date == target).Select(l => new MrpPeg(l.SourceType, l.SourceId, l.Quantity))],
                SupplyReference = supply.Reference,
            };
            advice.AddException(code);
            yield return advice;
        }
    }

    private static DateOnly? FirstShortage(ItemPlanningData item, List<DemandLine> lines, IEnumerable<SupplyLine> supplies, DateOnly today)
    {
        var gross = Totals(lines.Select(l => (l.Date, l.Quantity)));
        var receipts = Totals(supplies.Select(s => (Later(today, s.Date), s.Quantity)));
        var projected = item.OnHand - item.Allocated;
        foreach (var date in gross.Keys.Concat(receipts.Keys).Append(today).Distinct().Order())
        {
            projected += receipts.GetValueOrDefault(date) - gross.GetValueOrDefault(date);
            if (projected < item.SafetyStock)
            {
                return date;
            }
        }

        return null;
    }

    private static IReadOnlyList<ScheduleBlockPlan> Schedule(List<PlannedProposal> proposals, MrpSnapshot snapshot)
    {
        var orders = proposals
            .Where(p => string.Equals(p.Type, MrpVocabulary.ProductionProposal, StringComparison.Ordinal) && snapshot.Items[p.ItemId].Operations.Count > 0)
            .ToDictionary(p => p.Id);
        var blocks = CapacityScheduler.Schedule(
            [.. orders.Values.Select(p => new SchedulableOrder(p.Id, p.SuggestedQty, p.NeedBy, snapshot.Items[p.ItemId].Operations))],
            snapshot);
        foreach (var group in blocks.GroupBy(b => b.ProposalId))
        {
            var proposal = orders[group.Key];
            proposal.PlannedStart = group.Min(b => b.StartDate);
            proposal.PlannedEnd = group.Max(b => b.EndDate);
            proposal.WorkCenterId = group.MinBy(b => b.Sequence)!.WorkCenterId;
            if (proposal.PlannedStart < snapshot.Parameters.Today)
            {
                proposal.AddException(MrpVocabulary.PastDueRelease);
            }
        }

        return blocks;
    }
}
