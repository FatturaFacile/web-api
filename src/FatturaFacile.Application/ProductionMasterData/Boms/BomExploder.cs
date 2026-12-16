// <copyright file="BomExploder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Reads the bills of materials over their levels.</summary>
/// <param name="boms">The bills.</param>
/// <param name="components">The lines.</param>
/// <param name="items">The items.</param>
public sealed class BomExploder(
    IRepository<BillOfMaterials> boms,
    IRepository<BillOfMaterialsComponent> components,
    IRepository<ManufacturingItem> items)
{
    private const int MaxDepth = 25;

    private const int MaxRows = 20000;

    /// <summary>Finds the revision of an item effective on a date.</summary>
    /// <param name="itemId">The item.</param>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revision, or null.</returns>
    public async Task<BillOfMaterials?> FindEffectiveAsync(Guid itemId, DateOnly date, CancellationToken cancellationToken)
    {
        var rows = await boms.ListAsync(
            b => b.ItemId == itemId && b.Status != ManufacturingVocabulary.Draft && b.Status != ManufacturingVocabulary.PendingEcoApproval,
            cancellationToken).ConfigureAwait(false);
        return rows
            .Where(b => (b.EffectiveFrom is null || b.EffectiveFrom <= date) && (b.EffectiveTo is null || b.EffectiveTo >= date))
            .OrderByDescending(b => b.EffectiveFrom).ThenByDescending(b => b.Version).FirstOrDefault();
    }

    /// <summary>Lists the lines of a revision in order.</summary>
    /// <param name="bomId">The revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<BillOfMaterialsComponent>> ListLinesAsync(Guid bomId, CancellationToken cancellationToken)
    {
        var rows = await components.ListAsync(c => c.BomId == bomId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(c => c.Sequence).ThenBy(c => c.Id)];
    }

    /// <summary>Explodes a revision, sub levels using the revisions effective on the date.</summary>
    /// <param name="bom">The revision.</param>
    /// <param name="quantity">The parent quantity.</param>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines of all levels.</returns>
    public Task<IReadOnlyList<BomExplosionRow>> ExplodeAsync(BillOfMaterials bom, decimal quantity, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(bom);
        return ExplodeAsyncCoreAsync(bom, quantity, date, cancellationToken);
    }

    private static BomExplosionRow Row(BillOfMaterials bom, BillOfMaterialsComponent line, ManufacturingItem item, int level, decimal gross, bool hasBom) => new()
    {
        ComponentItemId = item.Id,
        ComponentItemCode = item.ItemCode,
        ComponentName = item.Name,
        BomComponentId = line.Id,
        ParentItemId = bom.ItemId,
        Level = level,
        QuantityPer = line.QuantityPer,
        ScrapPercentage = line.ScrapPercentage,
        YieldPercentage = line.YieldPercentage,
        EffectiveQuantity = MasterDataRules.Round(gross),
        Uom = line.Uom,
        IsPhantom = line.IsPhantom || string.Equals(item.ItemType, ManufacturingVocabulary.Phantom, StringComparison.Ordinal),
        HasBom = hasBom,
        IssueMethod = line.IssueMethod,
        OperationSequence = line.OperationSequence,
    };

    private async Task<IReadOnlyList<BomExplosionRow>> ExplodeAsyncCoreAsync(BillOfMaterials bom, decimal quantity, DateOnly date, CancellationToken cancellationToken)
    {
        var rows = new List<BomExplosionRow>();
        await WalkAsync(bom, quantity, date, 1, [bom.ItemId], rows, cancellationToken).ConfigureAwait(false);
        return rows;
    }

    private async Task WalkAsync(
        BillOfMaterials bom,
        decimal quantity,
        DateOnly date,
        int level,
        HashSet<Guid> path,
        List<BomExplosionRow> rows,
        CancellationToken cancellationToken)
    {
        if (level > MaxDepth || rows.Count > MaxRows)
        {
            throw MasterDataErrors.BomTooDeep(MaxDepth);
        }

        var ratio = quantity / (bom.BaseQuantity > 0m ? bom.BaseQuantity : 1m);
        foreach (var line in await ListLinesAsync(bom.Id, cancellationToken).ConfigureAwait(false))
        {
            if (await items.GetByIdAsync(line.ComponentItemId, cancellationToken).ConfigureAwait(false) is not { } item)
            {
                continue;
            }

            if (!path.Add(item.Id))
            {
                throw MasterDataErrors.BomCircular([item.ItemCode, item.ItemCode]);
            }

            var gross = line.GrossQuantity(ratio);
            var child = await FindEffectiveAsync(item.Id, date, cancellationToken).ConfigureAwait(false);
            rows.Add(Row(bom, line, item, level, gross, child is not null));
            if (child is not null)
            {
                await WalkAsync(child, gross, date, level + 1, path, rows, cancellationToken).ConfigureAwait(false);
            }

            _ = path.Remove(item.Id);
        }
    }
}
