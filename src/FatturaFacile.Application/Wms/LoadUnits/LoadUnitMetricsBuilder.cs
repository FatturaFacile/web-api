// <copyright file="LoadUnitMetricsBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Rolls up the weights, the volume and the content of load units together with the units nested in them (Laravel "LoadUnitMetrics").
/// </summary>
/// <param name="units">The load units.</param>
/// <param name="lines">The item lines of the load units.</param>
/// <param name="items">The stock items.</param>
public sealed class LoadUnitMetricsBuilder(IRepository<LoadUnit> units, IRepository<LoadUnitItem> lines, IRepository<StockItem> items)
{
    private const decimal CubicCentimetresPerCubicMetre = 1_000_000m;

    /// <summary>Gets the volume (m3) of the box a unit occupies.</summary>
    /// <param name="unit">The unit.</param>
    /// <returns>The volume, or null when the length, width or height is unknown.</returns>
    public static decimal? EnvelopeVolume(LoadUnit unit)
    {
        ArgumentNullException.ThrowIfNull(unit);
        return unit.LengthCm is { } length && unit.WidthCm is { } width && unit.HeightCm is { } height
            ? Truncate(length * width * height / CubicCentimetresPerCubicMetre, 5)
            : null;
    }

    /// <summary>Builds the metrics of load units.</summary>
    /// <param name="roots">The load units.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The metrics of each unit, by unit identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, LoadUnitMetricsDto>> BuildAsync(IReadOnlyList<LoadUnit> roots, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(roots);
        return BuildCoreAsync(roots, cancellationToken);
    }

    private static decimal Truncate(decimal value, int decimals)
    {
        var factor = (decimal)Math.Pow(10, decimals);
        return Math.Truncate(value * factor) / factor;
    }

    private static List<Guid> Family(Guid root, Dictionary<Guid, List<Guid>> childrenOf)
    {
        var family = new List<Guid> { root };
        for (var index = 0; index < family.Count; index++)
        {
            if (childrenOf.TryGetValue(family[index], out var children))
            {
                family.AddRange(children);
            }
        }

        return family;
    }

    private static LoadUnitMetricsDto Rollup(
        LoadUnit root,
        List<Guid> family,
        Dictionary<Guid, LoadUnit> byId,
        ILookup<Guid, LoadUnitItem> linesOf,
        Dictionary<Guid, StockItem> itemById)
    {
        var net = 0m;
        var itemVolume = 0m;
        var quantity = 0m;
        var tare = 0m;
        var lineCount = 0;
        foreach (var memberId in family)
        {
            tare += byId[memberId].TareWeightKg;
            foreach (var line in linesOf[memberId])
            {
                _ = itemById.TryGetValue(line.StockItemId, out var item);
                var unitWeight = item?.NetWeightKg ?? item?.WeightKg ?? 0m;
                net += Truncate(line.Quantity * unitWeight, 3);
                itemVolume += Truncate(line.Quantity * (item?.VolumeM3 ?? 0m), 5);
                quantity += line.Quantity;
                lineCount++;
            }
        }

        return new LoadUnitMetricsDto(net, net + tare, EnvelopeVolume(root) ?? itemVolume, lineCount, family.Count, quantity);
    }

    private async Task<IReadOnlyDictionary<Guid, LoadUnitMetricsDto>> BuildCoreAsync(IReadOnlyList<LoadUnit> roots, CancellationToken cancellationToken)
    {
        var byId = roots.ToDictionary(u => u.Id);
        var childrenOf = new Dictionary<Guid, List<Guid>>();
        var frontier = roots.Select(u => u.Id).ToList();
        while (frontier.Count > 0)
        {
            var parents = frontier;
            var children = await units.ListAsync(u => u.ParentLoadUnitId != null && parents.Contains(u.ParentLoadUnitId.Value), cancellationToken).ConfigureAwait(false);
            frontier = [];
            foreach (var child in children.Where(c => !byId.ContainsKey(c.Id)))
            {
                byId[child.Id] = child;
                var parent = child.ParentLoadUnitId!.Value;
                if (!childrenOf.TryGetValue(parent, out var siblings))
                {
                    siblings = [];
                    childrenOf[parent] = siblings;
                }

                siblings.Add(child.Id);
                frontier.Add(child.Id);
            }
        }

        var allIds = byId.Keys.ToList();
        var lineRows = await lines.ListAsync(l => allIds.Contains(l.LoadUnitId), cancellationToken).ConfigureAwait(false);
        var itemIds = lineRows.Select(l => l.StockItemId).Distinct().ToList();
        var itemRows = itemIds.Count == 0
            ? []
            : await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        var itemById = itemRows.ToDictionary(i => i.Id);
        var linesOf = lineRows.ToLookup(l => l.LoadUnitId);
        return roots.ToDictionary(root => root.Id, root => Rollup(root, Family(root.Id, childrenOf), byId, linesOf, itemById));
    }
}
