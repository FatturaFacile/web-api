// <copyright file="RollupRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Common;
using FatturaFacile.Application.ManufacturingCosting.Rollup;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Calculates a version and replaces its item summaries and cost trees.</summary>
/// <param name="engine">The rollup engine.</param>
/// <param name="rules">The allocation rules.</param>
/// <param name="breakdowns">The item summaries.</param>
/// <param name="nodes">The tree nodes.</param>
/// <param name="clock">The clock.</param>
public sealed class RollupRunner(
    StandardCostRollupEngine engine,
    IRepository<CoProductAllocationRule> rules,
    IRepository<StandardCostItemBreakdown> breakdowns,
    IRepository<StandardCostRollupNode> nodes,
    TimeProvider clock)
{
    /// <summary>Calculates the version from its effective date.</summary>
    /// <param name="version">The version.</param>
    /// <param name="itemIds">The items, every manufactured item when empty.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RunAsync(StandardCostRollupVersion version, IReadOnlyList<Guid> itemIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(version);
        ArgumentNullException.ThrowIfNull(itemIds);
        return RunCoreAsync(version, itemIds, cancellationToken);
    }

    private static StandardCostItemBreakdown Breakdown(Guid versionId, RolledItem item) => new()
    {
        RollupVersionId = versionId,
        MfgItemId = item.Item.Id,
        ItemCode = item.Item.Code,
        ItemName = item.Item.Name,
        BomId = item.BomId,
        RoutingId = item.RoutingId,
        LowLevel = item.LowLevel,
        IsManufactured = item.BomId is not null,
        BaseQuantity = item.BaseQuantity,
        ComponentMaterialCost = item.Costs.Material,
        DirectLaborCost = item.Costs.Labor,
        MachineRunAndSetupCost = item.Costs.Machine,
        SubcontractingCost = item.Costs.Subcontracting,
        ManufacturingOverheadSurcharge = item.Costs.Overhead,
        CoProductByProductCredit = item.Costs.Credit,
        TotalStandardUnitCost = item.Costs.Total,
        ExcludedNonProductionCost = Math.Round(item.Costs.Total * CostingContract.ExcludedNonProductionRate, 6, MidpointRounding.AwayFromZero),
    };

    private static StandardCostRollupNode Node(Guid versionId, Guid rootId, int sequence, RollupTreeRow row, Guid? parentId) => new()
    {
        RollupVersionId = versionId,
        RootItemId = rootId,
        ParentNodeId = parentId,
        NodeType = row.NodeType,
        Level = row.Level,
        Sequence = sequence,
        ItemId = row.ItemId,
        BomId = row.BomId,
        RoutingId = row.RoutingId,
        SubcontractingPhaseId = row.SubcontractingPhaseId,
        CostCenterId = row.CostCenterId,
        Label = row.Label.Length > 190 ? row.Label[..190] : row.Label,
        QuantityPerParent = row.QuantityPerParent,
        ScrapFactor = row.ScrapFactor,
        ComponentMaterialCost = row.Costs.Material,
        DirectLaborCost = row.Costs.Labor,
        MachineRunAndSetupCost = row.Costs.Machine,
        SubcontractingCost = row.Costs.Subcontracting,
        ManufacturingOverheadSurcharge = row.Costs.Overhead,
        CoProductByProductCredit = row.Costs.Credit,
        TotalStandardUnitCost = row.Costs.Total,
        ExtendedCost = row.ExtendedCost,
    };

    private async Task RunCoreAsync(StandardCostRollupVersion version, IReadOnlyList<Guid> itemIds, CancellationToken cancellationToken)
    {
        foreach (var old in await breakdowns.ListAsync(b => b.RollupVersionId == version.Id, cancellationToken).ConfigureAwait(false))
        {
            breakdowns.Remove(old);
        }

        foreach (var old in await nodes.ListAsync(n => n.RollupVersionId == version.Id, cancellationToken).ConfigureAwait(false))
        {
            nodes.Remove(old);
        }

        var active = await rules.ListAsync(r => r.IsActive, cancellationToken).ConfigureAwait(false);
        var result = await engine.RollUpAsync(itemIds, version.EffectiveFrom, active, cancellationToken).ConfigureAwait(false);
        foreach (var item in result.Items.Values)
        {
            await breakdowns.AddAsync(Breakdown(version.Id, item), cancellationToken).ConfigureAwait(false);
        }

        var count = 0;
        foreach (var rootId in result.Roots)
        {
            var rows = StandardCostRollupEngine.Tree(result, rootId);
            count += rows.Count;
            if (count > CostingContract.MaxTreeNodes * 5)
            {
                throw CostingErrors.TreeTooLarge(CostingContract.MaxTreeNodes);
            }

            var ids = new List<Guid>(rows.Count);
            foreach (var row in rows)
            {
                var node = Node(version.Id, rootId, ids.Count, row, row.ParentIndex is { } parent ? ids[parent] : null);
                ids.Add(node.Id);
                await nodes.AddAsync(node, cancellationToken).ConfigureAwait(false);
            }
        }

        version.RootItemIds = [.. result.Roots];
        version.ItemsCount = result.Items.Count;
        version.NodesCount = count;
        version.TotalStandardValue = Math.Round(result.Roots.Sum(id => result.Items[id].Costs.Total), 4, MidpointRounding.AwayFromZero);
        version.CalculatedAt = clock.GetUtcNow().UtcDateTime;
    }
}
