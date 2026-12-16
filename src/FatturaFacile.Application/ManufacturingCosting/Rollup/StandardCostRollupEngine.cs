// <copyright file="StandardCostRollupEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using FatturaFacile.Domain.ManufacturingCosting;

namespace FatturaFacile.Application.ManufacturingCosting.Rollup;

/// <summary>
/// Bottom-up multi-level standard cost explosion. A bought item (or one without an effective bill of materials) costs its standard price as
/// material; a manufactured item costs its components at their rolled-up cost, labor, machine setup and run time and overhead at the work
/// center rates, subcontracted operations, minus the by-product credit and the cost shifted to co-products. A circular bill is refused.
/// </summary>
/// <param name="source">The production structure.</param>
public sealed class StandardCostRollupEngine(IProductionStructureSource source)
{
    /// <summary>Explodes the tree of a root item in depth-first order, items and routing operations.</summary>
    /// <param name="result">The rollup.</param>
    /// <param name="rootItemId">The root item.</param>
    /// <returns>The rows.</returns>
    public static IReadOnlyList<RollupTreeRow> Tree(RollupResult result, Guid rootItemId)
    {
        ArgumentNullException.ThrowIfNull(result);
        var rows = new List<RollupTreeRow>();
        Append(result.Items, rows, rootItemId, parent: null, level: 0, quantity: 1m, scrap: 0m);
        return rows;
    }

    /// <summary>Rolls up the given items, or every manufactured item with an effective bill of materials.</summary>
    /// <param name="itemIds">The items.</param>
    /// <param name="date">The date the structure is effective on.</param>
    /// <param name="rules">The active allocation rules.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rolled items and the roots.</returns>
    public Task<RollupResult> RollUpAsync(IReadOnlyCollection<Guid> itemIds, DateOnly date, IReadOnlyList<CoProductAllocationRule> rules, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(itemIds);
        ArgumentNullException.ThrowIfNull(rules);
        return RollUpCoreAsync(itemIds, new Run(date, rules.ToLookup(r => r.BomId)), cancellationToken);
    }

    private static void Append(IReadOnlyDictionary<Guid, RolledItem> items, List<RollupTreeRow> rows, Guid itemId, int? parent, int level, decimal quantity, decimal scrap)
    {
        if (rows.Count >= CostingContract.MaxTreeNodes)
        {
            throw CostingErrors.TreeTooLarge(CostingContract.MaxTreeNodes);
        }

        var item = items[itemId];
        var index = rows.Count;
        rows.Add(new RollupTreeRow(parent, CostingContract.ItemNode, level, itemId, item.BomId, item.RoutingId, SubcontractingPhaseId: null, CostCenterId: null, $"{item.Item.Code} - {item.Item.Name}", quantity, scrap, item.Costs, Round(quantity * item.Costs.Total)));
        foreach (var operation in item.Operations)
        {
            var step = operation.Operation;
            rows.Add(new RollupTreeRow(index, CostingContract.OperationNode, level + 1, itemId, BomId: null, operation.RoutingId, step.IsSubcontracted ? step.Id : null, step.CostCenterId, $"{step.Code} - {step.Name}", 1m, 0m, operation.Costs, operation.Costs.Total));
        }

        foreach (var child in item.Children)
        {
            Append(items, rows, child.ItemId, index, level + 1, child.QuantityPerParent, child.ScrapFactor);
        }
    }

    private static CostFigures PerUnit(decimal material, decimal labor, decimal machine, decimal subcontracting, decimal overhead, decimal credit, decimal quantity)
    {
        material = Round(material / quantity);
        labor = Round(labor / quantity);
        machine = Round(machine / quantity);
        subcontracting = Round(subcontracting / quantity);
        overhead = Round(overhead / quantity);
        credit = Round(credit / quantity);
        return new CostFigures(material, labor, machine, subcontracting, overhead, credit, Round(material + labor + machine + subcontracting + overhead + credit));
    }

    private static RolledItem Priced(CostingItem item, decimal price) =>
        new(item, BomId: null, RoutingId: null, 0, 1m, PerUnit(price, 0m, 0m, 0m, 0m, 0m, 1m), [], []);

    private static CostFigures OperationCost(CostingOperation operation, decimal quantity)
    {
        if (operation.IsSubcontracted)
        {
            return new CostFigures(0m, 0m, 0m, operation.SubcontractUnitCost * quantity, 0m, 0m, 0m);
        }

        var machineMinutes = operation.SetupTimeMinutes + (operation.RunTimeMinutesPerUnit * quantity);
        var setupMinutes = Math.Min(operation.SetupTimeMinutes, machineMinutes);
        var perUnit = operation.LaborTimeMinutesPerUnit > 0m ? operation.LaborTimeMinutesPerUnit : operation.RunTimeMinutesPerUnit;
        var laborMinutes = operation.SetupTimeMinutes + (perUnit * quantity);
        return new CostFigures(
            0m,
            laborMinutes * operation.HourlyLaborRate / 60m,
            ((setupMinutes * operation.HourlySetupRate) + ((machineMinutes - setupMinutes) * operation.HourlyMachineRate)) / 60m,
            0m,
            machineMinutes * operation.HourlyOverheadRate / 60m,
            0m,
            0m);
    }

    private static decimal Round(decimal value) => Math.Round(value, 6, MidpointRounding.AwayFromZero);

    private static decimal Credit(Guid itemId, CostingBom bom, decimal joint, Run run)
    {
        var outputs = BomOutputRules.Outputs(itemId, bom, [.. run.Rules[bom.Id]]);
        if (outputs.Count == 0)
        {
            return 0m;
        }

        var shares = JointCostAllocator.Allocate(joint, outputs);
        foreach (var (outputId, share) in shares)
        {
            if (outputId != itemId && string.Equals(share.ProductType, CostingContract.CoProduct, StringComparison.Ordinal))
            {
                run.CoProductCosts[outputId] = share.UnitCost;
            }
        }

        // What the main product does not carry of the joint cost.
        return shares[itemId].AllocatedCost - joint;
    }

    private async Task<RollupResult> RollUpCoreAsync(IReadOnlyCollection<Guid> itemIds, Run run, CancellationToken cancellationToken)
    {
        var roots = new List<Guid>();
        var candidates = await source.ListActiveItemsAsync(itemIds, cancellationToken).ConfigureAwait(false);
        foreach (var item in candidates.OrderBy(i => i.Code, StringComparer.Ordinal))
        {
            if (itemIds.Count == 0 && (item.IsPurchased || await source.FindEffectiveBomAsync(item.Id, run.Date, cancellationToken).ConfigureAwait(false) is null))
            {
                continue;
            }

            _ = await BreakDownAsync(item, run, [], cancellationToken).ConfigureAwait(false);
            roots.Add(item.Id);
        }

        // Co-products take the cost shifted to them by their main product unless they are manufactured on their own.
        foreach (var (itemId, unitCost) in run.CoProductCosts)
        {
            if (!run.Items.ContainsKey(itemId) && await source.FindItemAsync(itemId, cancellationToken).ConfigureAwait(false) is { } coProduct)
            {
                run.Items[itemId] = Priced(coProduct, unitCost);
            }
        }

        if (itemIds.Count == 0)
        {
            var used = run.Items.Values.SelectMany(i => i.Children).Select(c => c.ItemId).ToHashSet();
            _ = roots.RemoveAll(used.Contains);
        }

        return new RollupResult(run.Items, roots);
    }

    private async Task<RolledItem> BreakDownAsync(CostingItem item, Run run, List<CostingItem> path, CancellationToken cancellationToken)
    {
        var start = path.FindIndex(p => p.Id == item.Id);
        if (start >= 0)
        {
            throw CostingErrors.CircularBom(path.Skip(start).Append(item).Select(p => p.Code));
        }

        if (run.Items.TryGetValue(item.Id, out var known))
        {
            return known;
        }

        var bom = item.IsPurchased ? null : await source.FindEffectiveBomAsync(item.Id, run.Date, cancellationToken).ConfigureAwait(false);
        if (bom is null)
        {
            return run.Items[item.Id] = Priced(item, item.StandardCost > 0m ? item.StandardCost : item.CurrentCost);
        }

        var quantity = bom.BaseQuantity > 0m ? bom.BaseQuantity : 1m;
        var material = 0m;
        var height = 0;
        var children = new List<RolledChild>();
        foreach (var component in bom.Components)
        {
            var child = await source.FindItemAsync(component.ItemId, cancellationToken).ConfigureAwait(false)
                ?? throw new InvalidOperationException($"The bill of materials {bom.Id} refers to a missing item.");
            var rolled = await BreakDownAsync(child, run, [.. path, item], cancellationToken).ConfigureAwait(false);
            material += component.EffectiveQuantity * rolled.Costs.Total;
            height = Math.Max(height, rolled.LowLevel + 1);
            children.Add(new RolledChild(child.Id, Round(component.EffectiveQuantity / quantity), Round(component.ScrapPercentage / 100m)));
        }

        var routing = await source.FindEffectiveRoutingAsync(item.Id, run.Date, cancellationToken).ConfigureAwait(false);
        var costs = (routing?.Operations ?? []).Select(o => (Operation: o, Cost: OperationCost(o, quantity))).ToList();
        var labor = costs.Sum(c => c.Cost.Labor);
        var machine = costs.Sum(c => c.Cost.Machine);
        var subcontracting = costs.Sum(c => c.Cost.Subcontracting);
        var overhead = costs.Sum(c => c.Cost.Overhead);
        var credit = Credit(item.Id, bom, material + labor + machine + subcontracting + overhead, run);
        var operations = costs.ConvertAll(c => new RolledOperation(c.Operation, routing!.Id, PerUnit(0m, c.Cost.Labor, c.Cost.Machine, c.Cost.Subcontracting, c.Cost.Overhead, 0m, quantity)));
        var figures = PerUnit(material, labor, machine, subcontracting, overhead, credit, quantity);
        return run.Items[item.Id] = new RolledItem(item, bom.Id, routing?.Id, height, quantity, figures, children, operations);
    }

    private sealed class Run(DateOnly date, ILookup<Guid, CoProductAllocationRule> rules)
    {
        public DateOnly Date => date;

        public ILookup<Guid, CoProductAllocationRule> Rules => rules;

        public Dictionary<Guid, RolledItem> Items { get; } = [];

        public Dictionary<Guid, decimal> CoProductCosts { get; } = [];
    }
}
