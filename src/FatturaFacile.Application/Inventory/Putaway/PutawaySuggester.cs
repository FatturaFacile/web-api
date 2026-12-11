// <copyright file="PutawaySuggester.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Bins;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// Suggests the bins where incoming stock should be stored (the legacy "PutawayService::suggest"): the bins the putaway rules point at
/// (item rules first, then category rules, then rules of every item, each by priority and strategy) that take putaway and have the
/// capacity, or, when no rule matches, the bins that already hold the item and then the empty ones. The temperature of a zone is
/// always "ambient": zones do not carry a temperature control yet.
/// </summary>
/// <param name="rules">The putaway rules.</param>
/// <param name="layouts">The reader of the layout of a warehouse.</param>
public sealed class PutawaySuggester(IRepository<PutawayRule> rules, PutawayLayoutReader layouts)
{
    /// <summary>
    /// The source of a suggestion a putaway rule offered.
    /// </summary>
    public const string RuleSource = "rule";

    /// <summary>
    /// The source of a suggestion offered because no rule matched.
    /// </summary>
    public const string FallbackSource = "fallback";

    private const string AmbientTemperature = "ambient";

    /// <summary>
    /// Suggests bins.
    /// </summary>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="item">The item.</param>
    /// <param name="quantity">The quantity to store.</param>
    /// <param name="limit">The most bins to suggest (at least one).</param>
    /// <param name="context">What is known about the incoming stock.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestions, best first.</returns>
    public Task<IReadOnlyList<PutawaySuggestionDto>> SuggestAsync(Warehouse warehouse, StockItem item, decimal quantity, int limit, PutawayContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);
        return SuggestCoreAsync(warehouse, item, quantity, limit, context, cancellationToken);
    }

    private static bool Matches(string? ruleValue, string? given) =>
        ruleValue is null || (!string.IsNullOrEmpty(given) && string.Equals(ruleValue, given, StringComparison.Ordinal));

    private static bool Applies(PutawayRule rule, StockItem item, PutawayContext context)
    {
        var scopeMatches = Matches(rule.AbcClass, context.AbcClass)
            && Matches(rule.TemperatureControl, context.TemperatureControl)
            && Matches(rule.PackagingUnit, context.PackagingUnit);
        var itemMatches = rule.StockItemId == item.Id
            || (rule.StockItemId is null && (rule.CategoryId is null || rule.CategoryId == item.CategoryId));
        return scopeMatches && itemMatches;
    }

    private async Task<IReadOnlyList<PutawaySuggestionDto>> SuggestCoreAsync(Warehouse warehouse, StockItem item, decimal quantity, int limit, PutawayContext context, CancellationToken cancellationToken)
    {
        var scoped = context with { AbcClass = context.AbcClass ?? item.AbcClass };
        var layout = await layouts.ReadAsync(warehouse.Id, cancellationToken).ConfigureAwait(false);
        var docks = layout.Docks(scoped.AbcClass);
        var offers = new Offers(layout, item, quantity, scoped, docks);
        foreach (var rule in await RulesForAsync(warehouse, item, scoped, cancellationToken).ConfigureAwait(false))
        {
            foreach (var bin in layout.Rank(layout.Candidates(rule), item.Id, rule.Strategy, docks))
            {
                offers.Offer(bin, rule.Id, rule.Strategy, RuleSource);
            }
        }

        if (offers.Count == 0)
        {
            foreach (var bin in layout.Rank(layout.Storable, item.Id, PutawayRule.Consolidate, docks))
            {
                offers.Offer(bin, ruleId: null, PutawayRule.Consolidate, FallbackSource);
            }
        }

        return [.. offers.Suggestions.Take(Math.Max(1, limit))];
    }

    private async Task<IReadOnlyList<PutawayRule>> RulesForAsync(Warehouse warehouse, StockItem item, PutawayContext context, CancellationToken cancellationToken)
    {
        var warehouseId = warehouse.Id;
        var active = await rules.ListAsync(r => r.WarehouseId == warehouseId && r.IsActive, cancellationToken).ConfigureAwait(false);
        return [.. active.Where(r => Applies(r, item, context)).OrderBy(r => r.Specificity).ThenBy(r => r.Priority).ThenBy(r => r.Id)];
    }

    private sealed class Offers(PutawayLayout layout, StockItem item, decimal quantity, PutawayContext context, IReadOnlyList<WarehouseBin> docks)
    {
        private readonly HashSet<Guid> _seen = [];
        private readonly List<PutawaySuggestionDto> _suggestions = [];

        public int Count => _suggestions.Count;

        public IReadOnlyList<PutawaySuggestionDto> Suggestions => _suggestions;

        public void Offer(WarehouseBin bin, Guid? ruleId, string strategy, string source)
        {
            if (_seen.Contains(bin.Id) || !Admits(bin))
            {
                return;
            }

            _ = _seen.Add(bin.Id);
            var occupancy = layout.OccupancyOf(bin);
            var distance = PutawayLayout.DistanceToDock(bin, docks);
            _suggestions.Add(new PutawaySuggestionDto(
                bin.Id,
                bin.Barcode,
                bin.Code,
                layout.PathOf(bin),
                layout.LocationOf(bin).ZoneCode,
                bin.BinType,
                ruleId,
                strategy,
                source,
                occupancy,
                Utilization(occupancy.WeightKg, item.WeightKg, bin.MaxWeightKg),
                Utilization(occupancy.VolumeM3, item.VolumeM3, bin.MaxVolumeCbm),
                distance is { } nearest ? Math.Round(nearest, 2, MidpointRounding.AwayFromZero) : null,
                ReasonsOf(bin, strategy, source, distance)));
        }

        private double? Utilization(string held, decimal? unitSize, decimal? max) =>
            max is not { } limit || unitSize is not { } size || limit <= 0m
                ? null
                : Math.Round(((double)decimal.Parse(held, CultureInfo.InvariantCulture) + ((double)quantity * (double)size)) / (double)limit * 100d, 1, MidpointRounding.AwayFromZero);

        private List<string> ReasonsOf(WarehouseBin bin, string strategy, string source, double? distance)
        {
            var reasons = new List<string>
            {
                string.Equals(source, RuleSource, StringComparison.Ordinal) ? $"Matches putaway rule ({strategy})" : "Fallback: no putaway rule matched",
            };
            if (layout.HeldIn(bin).Any(q => q.StockItemId == item.Id && (context.LotId is null || q.LotId == context.LotId)))
            {
                reasons.Add(context.LotId is not null ? "Consolidates with the same item and lot" : "Consolidates with the same item");
            }

            if (distance is { } meters)
            {
                var dock = string.Equals(context.AbcClass, "C", StringComparison.Ordinal) ? "receiving" : "shipping";
                reasons.Add(string.Create(CultureInfo.InvariantCulture, $"{meters:0.0} m from the {dock} dock"));
            }

            return reasons;
        }

        private bool Admits(WarehouseBin bin)
        {
            if (!WarehouseCapacityService.Fits(bin, item, quantity, layout.OccupancyOf(bin)))
            {
                return false;
            }

            var held = layout.HeldIn(bin);
            if (!bin.AllowMixedSkus && held.Any(q => q.StockItemId != item.Id))
            {
                return false;
            }

            if (!bin.AllowMixedLots && held.Any(q => q.LotId != context.LotId))
            {
                return false;
            }

            var temperature = context.TemperatureControl ?? string.Empty;
            return temperature.Length == 0 || string.Equals(AmbientTemperature, temperature, StringComparison.Ordinal);
        }
    }
}
