// <copyright file="MultiLevelBomExploder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Explodes a revision with waste, phantom flattening and lead-time offsets.</summary>
/// <param name="items">The items.</param>
/// <param name="exploder">The revision and line reader.</param>
public sealed class MultiLevelBomExploder(IRepository<ManufacturingItem> items, BomExploder exploder)
{
    private const int MaxDepth = 50;
    private const int MaxRows = 20000;

    /// <summary>Explodes a revision.</summary>
    /// <param name="bom">The revision.</param>
    /// <param name="quantity">The parent quantity.</param>
    /// <param name="date">The date of the sub level revisions.</param>
    /// <param name="multiLevel">Whether to explode all levels.</param>
    /// <param name="flattenPhantoms">Whether to replace phantoms by their components.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The explosion.</returns>
    public Task<BomMultiLevelExplosionDto> ExplodeAsync(BillOfMaterials bom, decimal quantity, DateOnly date, bool multiLevel, bool flattenPhantoms, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(bom);
        return ExplodeCoreAsync(bom, quantity, new Run(date, multiLevel, flattenPhantoms, []), cancellationToken);
    }

    private static BomMultiLevelLineDto Row(BillOfMaterials bom, BillOfMaterialsComponent line, ManufacturingItem item, decimal ratio, Node node)
    {
        var net = line.QuantityPer * ratio;
        var gross = line.GrossQuantity(ratio);
        return new()
        {
            Level = node.Level,
            ComponentItemId = item.Id,
            ComponentItemCode = item.ItemCode,
            ComponentName = item.Name,
            ParentItemId = bom.ItemId,
            BomComponentId = line.Id,
            NetQuantity = MasterDataRules.Round(net),
            VariableWasteQuantity = MasterDataRules.Round(gross - line.FixedScrapQuantity - net),
            FixedWasteQuantity = MasterDataRules.Round(line.FixedScrapQuantity),
            ScrapQuantity = MasterDataRules.Round(gross - net),
            EffectiveQuantity = MasterDataRules.Round(gross),
            Uom = line.Uom,
            ViaPhantom = node.ViaPhantom,
            IssueMethod = line.IssueMethod,
            OperationSequence = line.OperationSequence,
            SubstituteItemIds = [.. line.SubstituteItemIds],
            ItemLeadTimeDays = item.LeadTimeDays,
            LeadTimeOffsetDays = node.LeadOffset,
            Path = [.. node.Trail, item.ItemCode],
        };
    }

    private async Task<BomMultiLevelExplosionDto> ExplodeCoreAsync(BillOfMaterials bom, decimal quantity, Run run, CancellationToken cancellationToken)
    {
        var root = await items.GetByIdAsync(bom.ItemId, cancellationToken).ConfigureAwait(false);
        var rootLead = root?.LeadTimeDays ?? 0;
        await WalkAsync(bom, quantity, new Node(1, rootLead, ViaPhantom: false, [bom.BomNumber], [bom.ItemId]), run, cancellationToken).ConfigureAwait(false);
        var total = run.Rows.Aggregate(rootLead, (max, l) => Math.Max(max, l.LeadTimeOffsetDays + (l.HasBom ? 0 : l.ItemLeadTimeDays)));
        return new(bom.Id, quantity, run.Date, run.MultiLevel, run.Flatten, total, run.Rows);
    }

    private async Task WalkAsync(BillOfMaterials bom, decimal quantity, Node node, Run run, CancellationToken cancellationToken)
    {
        if (node.Level > MaxDepth || run.Rows.Count > MaxRows)
        {
            throw MasterDataErrors.BomTooDeep(MaxDepth);
        }

        var ratio = quantity / (bom.BaseQuantity > 0m ? bom.BaseQuantity : 1m);
        foreach (var line in await exploder.ListLinesAsync(bom.Id, cancellationToken).ConfigureAwait(false))
        {
            if (await items.GetByIdAsync(line.ComponentItemId, cancellationToken).ConfigureAwait(false) is not { } item)
            {
                continue;
            }

            if (node.Ancestors.Contains(item.Id))
            {
                throw MasterDataErrors.BomCircular([.. node.Trail, item.ItemCode]);
            }

            var child = await exploder.FindEffectiveAsync(item.Id, run.Date, cancellationToken).ConfigureAwait(false);
            var phantom = line.IsPhantom
                || string.Equals(item.ItemType, ManufacturingVocabulary.Phantom, StringComparison.Ordinal)
                || string.Equals(child?.BomType, ManufacturingVocabulary.Phantom, StringComparison.Ordinal);
            var flattened = run.Flatten && phantom && child is not null;
            if (!flattened)
            {
                run.Rows.Add(Row(bom, line, item, ratio, node) with { IsPhantom = phantom, HasBom = child is not null });
            }

            if (child is null || (!run.MultiLevel && !flattened))
            {
                continue;
            }

            var next = flattened
                ? node with { ViaPhantom = true, Ancestors = [.. node.Ancestors, item.Id] }
                : new Node(node.Level + 1, node.LeadOffset + item.LeadTimeDays, node.ViaPhantom, [.. node.Trail, item.ItemCode], [.. node.Ancestors, item.Id]);
            await WalkAsync(child, line.GrossQuantity(ratio), next, run, cancellationToken).ConfigureAwait(false);
        }
    }

    private sealed record Node(int Level, int LeadOffset, bool ViaPhantom, IReadOnlyList<string> Trail, IReadOnlyList<Guid> Ancestors);

    private sealed record Run(DateOnly Date, bool MultiLevel, bool Flatten, List<BomMultiLevelLineDto> Rows);
}
