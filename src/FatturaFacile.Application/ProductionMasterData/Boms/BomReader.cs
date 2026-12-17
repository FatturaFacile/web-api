// <copyright file="BomReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Builds the bill of materials responses.</summary>
/// <param name="components">The lines.</param>
/// <param name="items">The items.</param>
/// <param name="coProducts">The co-products.</param>
/// <param name="mapper">The mapper.</param>
public sealed class BomReader(
    IRepository<BillOfMaterialsComponent> components,
    IRepository<ManufacturingItem> items,
    IRepository<ManufacturingBomCoProduct> coProducts,
    IMapper mapper)
{
    /// <summary>Describes revisions with their item and line count, and their lines when asked.</summary>
    /// <param name="boms">The revisions.</param>
    /// <param name="withLines">Whether the lines are included.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The responses, in the same order.</returns>
    public Task<IReadOnlyList<BomDto>> DescribeAsync(IReadOnlyList<BillOfMaterials> boms, bool withLines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(boms);
        return DescribeAsyncCoreAsync(boms, withLines, cancellationToken);
    }

    /// <summary>Describes one revision in full.</summary>
    /// <param name="bom">The revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    public async Task<BomDto> DescribeAsync(BillOfMaterials bom, CancellationToken cancellationToken) =>
        (await DescribeAsync([bom], withLines: true, cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<BomDto>> DescribeAsyncCoreAsync(IReadOnlyList<BillOfMaterials> boms, bool withLines, CancellationToken cancellationToken)
    {
        var bomIds = boms.Select(b => b.Id).ToList();
        var lines = await components.ListAsync(c => bomIds.Contains(c.BomId), cancellationToken).ConfigureAwait(false);
        var itemIds = boms.Select(b => b.ItemId).Concat(lines.Select(l => l.ComponentItemId)).Distinct().ToList();
        var found = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var byBom = lines.OrderBy(l => l.Sequence).ThenBy(l => l.Id).ToLookup(l => l.BomId);
        var outputs = withLines
            ? (await coProducts.ListAsync(c => bomIds.Contains(c.BomId), cancellationToken).ConfigureAwait(false)).ToLookup(c => c.BomId)
            : null;
        return
        [
            .. boms.Select(bom => mapper.Map<BomDto>(bom) with
            {
                ItemCode = found.GetValueOrDefault(bom.ItemId)?.ItemCode,
                ItemName = found.GetValueOrDefault(bom.ItemId)?.Name,
                ComponentsCount = byBom[bom.Id].Count(),
                Components = withLines
                    ? [.. byBom[bom.Id].Select(l => mapper.Map<BomComponentDto>(l) with { ComponentItemCode = found.GetValueOrDefault(l.ComponentItemId)?.ItemCode })]
                    : null,
                CoProducts = outputs is null ? null : [.. outputs[bom.Id].OrderBy(c => c.Id).Select(mapper.Map<BomCoProductDto>)],
            }),
        ];
    }
}
