// <copyright file="BomWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Writes the lines and numbers the revisions of bills of materials.</summary>
/// <param name="boms">The bills.</param>
/// <param name="components">The lines.</param>
/// <param name="items">The items.</param>
public sealed class BomWriter(
    IRepository<BillOfMaterials> boms,
    IRepository<BillOfMaterialsComponent> components,
    IRepository<ManufacturingItem> items)
{
    /// <summary>Gets the next version of a bill number.</summary>
    /// <param name="number">The bill number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The version.</returns>
    public async Task<int> NextVersionAsync(string number, CancellationToken cancellationToken)
    {
        var rows = await boms.ListAsync(b => b.BomNumber == number, cancellationToken).ConfigureAwait(false);
        return rows.Count == 0 ? 1 : rows.Max(b => b.Version) + 1;
    }

    /// <summary>Adds the lines of a revision, refusing recursive structures and unfit substitutes.</summary>
    /// <param name="bom">The revision.</param>
    /// <param name="lines">The lines, already validated.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AddLinesAsync(BillOfMaterials bom, IReadOnlyList<BomComponentInput> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(bom);
        ArgumentNullException.ThrowIfNull(lines);
        return AddLinesAsyncCoreAsync(bom, lines, cancellationToken);
    }

    private async Task AddLinesAsyncCoreAsync(BillOfMaterials bom, IReadOnlyList<BomComponentInput> lines, CancellationToken cancellationToken)
    {
        await EnsureAcyclicAsync(bom, [.. lines.Select(l => l.ComponentItemId.Value!.Value)], cancellationToken).ConfigureAwait(false);
        var sequence = 10;
        foreach (var line in lines)
        {
            var itemId = line.ComponentItemId.Value!.Value;
            var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
            var component = new BillOfMaterialsComponent
            {
                BomId = bom.Id,
                ComponentItemId = item.Id,
                Sequence = line.Sequence.Value ?? sequence,
                QuantityPer = MasterDataRules.Round(line.QuantityPer.Value!.Value),
                Uom = item.Uom,
                ScrapPercentage = line.ScrapPercentage.Value ?? 0m,
                YieldPercentage = line.YieldPercentage.Value ?? 100m,
                IsPhantom = line.IsPhantom.Value ?? false,
                IssueMethod = line.IssueMethod.Value ?? "manual",
                OperationSequence = line.OperationSequence.Value,
                FixedScrapQuantity = MasterDataRules.Round(line.FixedScrapQuantity.Value ?? 0m),
                SubstituteItemIds = await SubstitutesAsync(bom, item, line.SubstituteItemIds.Value ?? [], cancellationToken).ConfigureAwait(false),
                Notes = line.Notes.Value,
            };
            await components.AddAsync(component, cancellationToken).ConfigureAwait(false);
            sequence += 10;
        }
    }

    private async Task<IList<Guid>> SubstitutesAsync(BillOfMaterials bom, ManufacturingItem component, IReadOnlyList<string> ids, CancellationToken cancellationToken)
    {
        var result = new List<Guid>();
        foreach (var id in ids.Select(Guid.Parse).Distinct())
        {
            var substitute = await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
            if (substitute.Id == component.Id || substitute.Id == bom.ItemId || !string.Equals(substitute.Uom, component.Uom, StringComparison.Ordinal))
            {
                throw MasterDataErrors.BomSubstitute(substitute.ItemCode);
            }

            result.Add(substitute.Id);
        }

        return result;
    }

    private async Task EnsureAcyclicAsync(BillOfMaterials bom, IReadOnlyList<Guid> children, CancellationToken cancellationToken)
    {
        var live = await boms.ListAsync(
            b => b.Id != bom.Id
                && (b.Status == ManufacturingVocabulary.Draft || b.Status == ManufacturingVocabulary.PendingEcoApproval || b.Status == ManufacturingVocabulary.Active),
            cancellationToken).ConfigureAwait(false);
        var parents = live.ToDictionary(b => b.Id, b => b.ItemId);
        var ids = parents.Keys.ToList();
        var graph = (await components.ListAsync(c => ids.Contains(c.BomId), cancellationToken).ConfigureAwait(false))
            .ToLookup(c => parents[c.BomId], c => c.ComponentItemId);

        var seen = new HashSet<Guid>();
        var stack = new Stack<Guid>(children);
        while (stack.Count > 0)
        {
            var node = stack.Pop();
            if (node == bom.ItemId)
            {
                var item = await items.GetByIdAsync(bom.ItemId, cancellationToken).ConfigureAwait(false);
                throw MasterDataErrors.BomCircular([item?.ItemCode ?? string.Empty, item?.ItemCode ?? string.Empty]);
            }

            if (!seen.Add(node))
            {
                continue;
            }

            foreach (var child in graph[node])
            {
                stack.Push(child);
            }
        }
    }
}
