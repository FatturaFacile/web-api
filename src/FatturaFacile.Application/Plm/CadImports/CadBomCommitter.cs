// <copyright file="CadBomCommitter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>Writes the first level of a CAD part list to a draft manufacturing bill.</summary>
/// <param name="boms">The bills.</param>
/// <param name="components">The bill lines.</param>
/// <param name="writer">The writer.</param>
public sealed class CadBomCommitter(IRepository<BillOfMaterials> boms, IRepository<BillOfMaterialsComponent> components, BomWriter writer)
{
    /// <summary>Takes the lines of the first level that refer to an item, adding up repeated items.</summary>
    /// <param name="product">The product item.</param>
    /// <param name="parts">The parts.</param>
    /// <param name="itemsByCode">The items by code.</param>
    /// <returns>The lines.</returns>
    public static IReadOnlyList<BomComponentInput> Lines(Guid product, IReadOnlyList<CadPart> parts, IReadOnlyDictionary<string, ManufacturingItem> itemsByCode)
    {
        ArgumentNullException.ThrowIfNull(parts);
        ArgumentNullException.ThrowIfNull(itemsByCode);
        return
        [
            .. parts
                .Where(p => p.Level == 1 && p.Quantity > 0m && itemsByCode.TryGetValue(p.ItemCode, out var item) && item.Id != product)
                .GroupBy(p => itemsByCode[p.ItemCode].Id)
                .Select(g => new BomComponentInput
                {
                    ComponentItemId = new Optional<Guid?>(g.Key),
                    QuantityPer = new Optional<decimal?>(g.Sum(p => p.Quantity)),
                    Notes = g.First().DrawingNumber is { } drawing ? new Optional<string?>("CAD DWG: " + drawing) : default,
                }),
        ];
    }

    /// <summary>Replaces the lines of the draft bill, or adds a new draft revision that supersedes the live one.</summary>
    /// <param name="product">The product.</param>
    /// <param name="live">The latest live bill of the product.</param>
    /// <param name="name">The name of a new bill.</param>
    /// <param name="revision">The wished revision label.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The written bill.</returns>
    public Task<BillOfMaterials> CommitAsync(
        ManufacturingItem product,
        BillOfMaterials? live,
        string name,
        string revision,
        IReadOnlyList<BomComponentInput> lines,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentNullException.ThrowIfNull(lines);
        return CommitCoreAsync(product, live, name, revision, lines, cancellationToken);
    }

    private async Task<BillOfMaterials> CommitCoreAsync(
        ManufacturingItem product,
        BillOfMaterials? live,
        string name,
        string revision,
        IReadOnlyList<BomComponentInput> lines,
        CancellationToken cancellationToken)
    {
        if (live is { IsLocked: false } && string.Equals(live.Status, ManufacturingVocabulary.Draft, StringComparison.Ordinal))
        {
            var liveId = live.Id;
            foreach (var old in await components.ListAsync(c => c.BomId == liveId, cancellationToken).ConfigureAwait(false))
            {
                components.Remove(old);
            }

            await writer.AddLinesAsync(live, lines, cancellationToken).ConfigureAwait(false);
            return live;
        }

        var number = live?.BomNumber ?? ("BOM-" + product.ItemCode.ToUpperInvariant());
        var version = await writer.NextVersionAsync(number, cancellationToken).ConfigureAwait(false);
        var label = revision;
        var next = version;
        while (await boms.AnyAsync(b => b.BomNumber == number && b.Revision == label, cancellationToken).ConfigureAwait(false))
        {
            label = BomRevisionLabel.After(label, next++);
        }

        var draft = new BillOfMaterials
        {
            BomNumber = number,
            ItemId = product.Id,
            Name = name,
            Revision = label,
            Version = version,
            BomType = live?.BomType ?? "standard",
            BaseQuantity = 1m,
            Uom = product.Uom,
            SupersedesBomId = live?.Id,
        };
        await boms.AddAsync(draft, cancellationToken).ConfigureAwait(false);
        await writer.AddLinesAsync(draft, lines, cancellationToken).ConfigureAwait(false);
        return draft;
    }
}
