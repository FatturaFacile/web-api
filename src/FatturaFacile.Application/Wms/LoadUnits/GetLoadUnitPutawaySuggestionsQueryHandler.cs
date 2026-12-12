// <copyright file="GetLoadUnitPutawaySuggestionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Putaway;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Handles <see cref="GetLoadUnitPutawaySuggestionsQuery"/> (Laravel "LoadUnitPutawayService::suggest"): the inventory putaway engine
/// proposes bins for the main item of the unit, those that cannot take the whole unit are dropped and the rest are scored.
/// </summary>
/// <param name="units">The units.</param>
/// <param name="lines">The unit lines.</param>
/// <param name="items">The stock items.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="bins">The bins.</param>
/// <param name="quants">The stock.</param>
/// <param name="suggester">The inventory putaway engine.</param>
/// <param name="guard">The placement rules.</param>
/// <param name="metrics">The rolled up figures.</param>
public sealed class GetLoadUnitPutawaySuggestionsQueryHandler(
    IRepository<LoadUnit> units,
    IRepository<LoadUnitItem> lines,
    IRepository<StockItem> items,
    IRepository<Warehouse> warehouses,
    IRepository<WarehouseBin> bins,
    IRepository<StockQuant> quants,
    PutawaySuggester suggester,
    LoadUnitPlacementGuard guard,
    LoadUnitMetricsBuilder metrics)
    : IRequestHandler<GetLoadUnitPutawaySuggestionsQuery, IReadOnlyList<LoadUnitPutawaySuggestionDto>>
{
    /// <summary>The bins proposed when no limit is sent.</summary>
    public const int DefaultLimit = 5;

    /// <summary>The candidates asked to the inventory engine.</summary>
    public const int Candidates = 50;

    /// <inheritdoc/>
    public Task<IReadOnlyList<LoadUnitPutawaySuggestionDto>> Handle(GetLoadUnitPutawaySuggestionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static double Round(double value) => Math.Round(value, 1, MidpointRounding.AwayFromZero);

    private async Task<List<Guid>> FamilyAsync(Guid root, CancellationToken cancellationToken)
    {
        var family = new List<Guid> { root };
        List<Guid> frontier = [root];
        while (frontier.Count > 0)
        {
            var parents = frontier;
            var children = await units.ListAsync(u => u.ParentLoadUnitId != null && parents.Contains(u.ParentLoadUnitId.Value), cancellationToken).ConfigureAwait(false);
            frontier = [.. children.Select(c => c.Id).Where(id => !family.Contains(id))];
            family.AddRange(frontier);
        }

        return family;
    }

    private async Task<IReadOnlyList<LoadUnitPutawaySuggestionDto>> HandleCoreAsync(GetLoadUnitPutawaySuggestionsQuery request, CancellationToken cancellationToken)
    {
        var unit = await units.GetByIdAsync(request.LoadUnitId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.LoadUnitNotFound();
        var family = await FamilyAsync(unit.Id, cancellationToken).ConfigureAwait(false);
        var content = await lines.ListAsync(l => family.Contains(l.LoadUnitId), cancellationToken).ConfigureAwait(false);
        if (content.Count == 0)
        {
            throw WmsErrors.PutawayNeedsContent();
        }

        var main = content.OrderByDescending(l => l.Quantity).ThenBy(l => l.Id).First();
        var item = await items.GetByIdAsync(main.StockItemId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.StockItemNotFound();
        var warehouse = await warehouses.GetByIdAsync(unit.WarehouseId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.WarehouseNotFound();
        var quantity = content.Where(l => l.StockItemId == main.StockItemId).Sum(l => l.Quantity);
        var context = new PutawayContext(main.LotId, TemperatureControl: null, PackagingUnit: null, AbcClass: null);
        var candidates = await suggester.SuggestAsync(warehouse, item, quantity, Candidates, context, cancellationToken).ConfigureAwait(false);
        var gross = (await metrics.BuildAsync([unit], cancellationToken).ConfigureAwait(false))[unit.Id].GrossWeightKg;
        var binIds = candidates.Select(c => c.BinId).ToList();
        var binById = (await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id);
        var farthest = candidates.Select(c => c.DistanceToDock ?? 0d).DefaultIfEmpty(0d).Max();
        var itemId = item.Id;
        var scored = new List<LoadUnitPutawaySuggestionDto>();
        foreach (var candidate in candidates)
        {
            if (!binById.TryGetValue(candidate.BinId, out var bin) || bin.Id == unit.BinId)
            {
                continue;
            }

            var stored = decimal.Parse(candidate.Occupancy.WeightKg, CultureInfo.InvariantCulture);
            if (await guard.RejectionAsync(unit, gross, bin, stored, cancellationToken).ConfigureAwait(false) is not null)
            {
                continue;
            }

            var binId = bin.Id;
            var holds = await quants.AnyAsync(q => q.WarehouseBinId == binId && q.StockItemId == itemId && q.QuantityOnHand > 0m, cancellationToken).ConfigureAwait(false);
            var breakdown = new LoadUnitPutawayScoreDto(
                Round(LoadUnitPutawayScoring.Velocity(item.AbcClass, bin.AbcVelocityClass) * LoadUnitPutawayScoring.VelocityWeight),
                Round(LoadUnitPutawayScoring.CapacityFit(candidate.WeightUtilizationPct, candidate.VolumeUtilizationPct) * LoadUnitPutawayScoring.CapacityWeight),
                holds ? LoadUnitPutawayScoring.ConsolidationWeight : 0d,
                Round(LoadUnitPutawayScoring.Closeness(candidate.DistanceToDock, farthest) * LoadUnitPutawayScoring.DistanceWeight));
            scored.Add(new LoadUnitPutawaySuggestionDto(
                bin.Id,
                bin.Code,
                candidate.FullPathCode,
                candidate.ZoneCode,
                Round(breakdown.Velocity + breakdown.Capacity + breakdown.Consolidation + breakdown.Distance),
                breakdown,
                candidate.DistanceToDock,
                candidate.Reasons));
        }

        var limit = int.TryParse(request.Limit, NumberStyles.Integer, CultureInfo.InvariantCulture, out var asked) ? asked : DefaultLimit;
        return [.. scored.OrderByDescending(s => s.Score).Take(limit)];
    }
}
