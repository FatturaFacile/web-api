// <copyright file="MrpPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Routings;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>
/// Regenerative netting, level by level: when the projected stock of a day falls below the safety stock a planned order
/// covers the gap, due that day; the components of make orders become demand of the lower levels.
/// </summary>
/// <param name="plannedOrders">The planned orders.</param>
/// <param name="peggings">The peggings.</param>
/// <param name="shortages">The shortages.</param>
/// <param name="demand">The demand reader.</param>
/// <param name="exploder">The effective BOM.</param>
/// <param name="catalog">The effective routing.</param>
/// <param name="clock">The clock.</param>
public sealed class MrpPlanner(
    IRepository<ManufacturingMrpPlannedOrder> plannedOrders,
    IRepository<ManufacturingMrpPegging> peggings,
    IRepository<ManufacturingMrpShortage> shortages,
    MrpDemandReader demand,
    BomExploder exploder,
    RoutingCatalog catalog,
    IDateTimeProvider clock)
{
    private const int MaxDepth = 25;

    /// <summary>Plans the items of the inputs and fills the totals of the run.</summary>
    /// <param name="run">The run.</param>
    /// <param name="inputs">The inputs.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task PlanAsync(ManufacturingMrpRun run, MrpInputs inputs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(inputs);
        return PlanCoreAsync(run, inputs, cancellationToken);
    }

    private static bool IsBought(ManufacturingItem item) => string.Equals(item.EffectiveProcurementType, ManufacturingVocabulary.Buy, StringComparison.Ordinal);

    private async Task PlanCoreAsync(ManufacturingMrpRun run, MrpInputs inputs, CancellationToken cancellationToken)
    {
        var levels = await LowLevelCodesAsync(inputs, cancellationToken).ConfigureAwait(false);
        foreach (var item in inputs.Items.Values.OrderBy(i => levels[i.Id]).ThenBy(i => i.ItemCode, StringComparer.Ordinal))
        {
            await NetAsync(run, item, levels[item.Id], inputs, cancellationToken).ConfigureAwait(false);
        }

        run.TotalItemsProcessed = inputs.Items.Count;
    }

    private async Task<Dictionary<Guid, int>> LowLevelCodesAsync(MrpInputs inputs, CancellationToken cancellationToken)
    {
        var children = new Dictionary<Guid, List<Guid>>();
        foreach (var item in inputs.Items.Values)
        {
            if (await exploder.FindEffectiveAsync(item.Id, inputs.Start, cancellationToken).ConfigureAwait(false) is { } bom)
            {
                children[item.Id] = [.. (await demand.ComponentsAsync(bom, 1m, inputs.Start, cancellationToken).ConfigureAwait(false)).Select(r => r.ItemId).Where(inputs.Items.ContainsKey).Distinct()];
            }
        }

        var levels = inputs.Items.Keys.ToDictionary(id => id, _ => 0);

        // Relaxation bounded by the maximum depth, so a circular bill cannot loop.
        for (var pass = 0; pass < MaxDepth; pass++)
        {
            var changed = false;
            foreach (var (parent, rows) in children)
            {
                foreach (var child in rows.Where(c => levels[c] < levels[parent] + 1))
                {
                    levels[child] = levels[parent] + 1;
                    changed = true;
                }
            }

            if (!changed)
            {
                break;
            }
        }

        return levels;
    }

    private async Task NetAsync(ManufacturingMrpRun run, ManufacturingItem item, int level, MrpInputs inputs, CancellationToken cancellationToken)
    {
        var requirements = inputs.Demand.TryGetValue(item.Id, out var demanded) ? demanded : [];
        var receipts = inputs.Receipts.TryGetValue(item.Id, out var expected) ? expected : [];
        var onHand = inputs.OnHand.TryGetValue(item.Id, out var stock) ? stock : 0m;
        var projected = onHand;
        var net = 0m;
        DateOnly? firstShort = null;
        foreach (var date in requirements.Select(r => r.Date).Concat(receipts.Select(r => r.Date)).Append(inputs.Start).Distinct().Order().ToList())
        {
            var due = requirements.Where(r => r.Date == date).ToList();
            projected += receipts.Where(r => r.Date == date).Sum(r => r.Quantity) - due.Sum(r => r.Quantity);
            if (projected >= item.SafetyStock)
            {
                continue;
            }

            var shortfall = item.SafetyStock - projected;
            net += shortfall;
            firstShort ??= date;
            var open = new Queue<MrpRequirement>(due);
            var unpegged = shortfall;
            foreach (var quantity in MrpLotSizing.Lots(shortfall, item.MinLotSize, item.LotSizeMultiple, item.MaxLotSize))
            {
                var covered = Math.Min(quantity, unpegged);
                var order = await CreateAsync(run, item, (level, quantity, covered, date), cancellationToken).ConfigureAwait(false);
                projected += quantity;
                unpegged -= covered;
                await PegAsync(order, open, covered, cancellationToken).ConfigureAwait(false);
                await ExplodeAsync(order, inputs, cancellationToken).ConfigureAwait(false);
            }
        }

        if (firstShort is not { } required)
        {
            return;
        }

        run.TotalShortages++;
        await shortages.AddAsync(
            new()
            {
                MrpRunId = run.Id,
                ItemId = item.Id,
                RequiredDate = required,
                GrossRequirement = requirements.Sum(r => r.Quantity),
                AvailableInventory = onHand,
                ScheduledReceipts = receipts.Sum(r => r.Quantity),
                SafetyStock = item.SafetyStock,
                NetShortage = ProductionAmounts.Quantity(net),
                RecommendedAction = IsBought(item) ? "purchase_order" : "make_order",
            },
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<ManufacturingMrpPlannedOrder> CreateAsync(ManufacturingMrpRun run, ManufacturingItem item, (int Level, decimal Quantity, decimal Net, DateOnly Due) lot, CancellationToken cancellationToken)
    {
        var buy = IsBought(item);
        var start = lot.Due.AddDays(-Math.Max(0, item.LeadTimeDays));
        var bom = buy ? null : await exploder.FindEffectiveAsync(item.Id, start, cancellationToken).ConfigureAwait(false);
        var routing = buy ? null : await catalog.FindEffectiveAsync(item.Id, start, cancellationToken).ConfigureAwait(false);
        var order = new ManufacturingMrpPlannedOrder
        {
            PlannedOrderNumber = ProductionAmounts.Number("PLN", clock.UtcNow),
            MrpRunId = run.Id,
            ItemId = item.Id,
            OrderType = buy ? "buy" : "make",
            Quantity = lot.Quantity,
            NetRequirement = ProductionAmounts.Quantity(lot.Net),
            BomLevel = lot.Level,
            Uom = item.Uom,
            StartDate = start,
            DueDate = lot.Due,
            BomId = bom?.Id,
            RoutingId = routing?.Id,
        };
        await plannedOrders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        run.TotalPlannedOrders++;
        return order;
    }

    private async Task PegAsync(ManufacturingMrpPlannedOrder order, Queue<MrpRequirement> open, decimal quantity, CancellationToken cancellationToken)
    {
        while (quantity > 0m && open.TryPeek(out var row))
        {
            var pegged = Math.Min(quantity, row.Quantity);
            await peggings.AddAsync(new() { PlannedOrderId = order.Id, DemandType = row.Type, DemandReferenceId = row.ReferenceId, PeggedQuantity = pegged }, cancellationToken).ConfigureAwait(false);
            quantity -= pegged;
            _ = open.Dequeue();
            if (row.Quantity > pegged)
            {
                // The rest of the demand stays first in line for the next lot.
                var rest = open.ToList();
                open.Clear();
                open.Enqueue(row with { Quantity = row.Quantity - pegged });
                rest.ForEach(open.Enqueue);
            }
        }

        if (quantity > 0m)
        {
            await peggings.AddAsync(new() { PlannedOrderId = order.Id, DemandType = "safety_stock", PeggedQuantity = quantity }, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task ExplodeAsync(ManufacturingMrpPlannedOrder order, MrpInputs inputs, CancellationToken cancellationToken)
    {
        if (order.BomId is not { } bomId || await exploder.FindEffectiveAsync(order.ItemId, order.StartDate, cancellationToken).ConfigureAwait(false) is not { } bom || bom.Id != bomId)
        {
            return;
        }

        foreach (var (component, quantity) in await demand.ComponentsAsync(bom, order.Quantity, order.StartDate, cancellationToken).ConfigureAwait(false))
        {
            inputs.Require(component, new(order.StartDate, quantity, "planned_order", order.Id));
        }
    }
}
