// <copyright file="BestBuyEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierCatalogs;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Compares the offers and allocates the materials by strategy.</summary>
public static class BestBuyEngine
{
    /// <summary>Runs the evaluate operation.</summary>
    /// <param name="offer">The offer.</param>
    /// <param name="requested">The requested.</param>
    /// <param name="maxLeadTimeDays">The max lead time days.</param>
    /// <returns>The result of the evaluate operation.</returns>
    public static ComparisonOffer Evaluate(ComparisonOffer offer, decimal requested, int? maxLeadTimeDays)
    {
        ArgumentNullException.ThrowIfNull(offer);
        var effective = Math.Max(requested, Math.Max(0m, offer.Moq));
        if (offer.OrderMultiple > 1m)
        {
            effective = Math.Ceiling(Math.Round(effective / offer.OrderMultiple, 6, MidpointRounding.AwayFromZero)) * offer.OrderMultiple;
        }

        var landed = offer.NetUnit * (1m + (offer.DutyRatePercent / 100m));
        return offer with
        {
            RequestedQuantity = requested,
            EffectiveQuantity = effective,
            MoqPenalty = effective > requested,
            LandedUnit = CatalogMath.Round(landed),
            TotalNet = Money(effective * offer.NetUnit),
            TotalList = Money(effective * offer.ListUnit),
            TotalLanded = Money(effective * landed),
            ExcludedByLeadTime = maxLeadTimeDays is { } max && offer.LeadTimeDays > max,
        };
    }

    /// <summary>Runs the pick operation.</summary>
    /// <param name="offers">The offers.</param>
    /// <param name="strategy">The strategy.</param>
    /// <returns>The result of the pick operation.</returns>
    public static ComparisonOffer? Pick(IEnumerable<ComparisonOffer> offers, string strategy)
    {
        ArgumentNullException.ThrowIfNull(offers);
        var ordered = strategy switch
        {
            CatalogVocabulary.StrategyFastest => offers.OrderBy(o => o.LeadTimeDays ?? int.MaxValue).ThenBy(o => o.TotalNet),
            CatalogVocabulary.StrategyLowestLandedCost => offers.OrderBy(o => o.TotalLanded).ThenBy(o => o.LeadTimeDays ?? int.MaxValue),
            _ => offers.OrderBy(o => o.TotalNet).ThenBy(o => o.LeadTimeDays ?? int.MaxValue),
        };
        return ordered.ThenBy(o => o.ItemId).FirstOrDefault();
    }

    /// <summary>Runs the allocate operation.</summary>
    /// <param name="lines">The lines.</param>
    /// <param name="overrides">The overrides.</param>
    /// <returns>The result of the allocate operation.</returns>
    public static IReadOnlyDictionary<string, ComparisonStrategyDto> Allocate(IReadOnlyList<ComparisonLineDto> lines, IReadOnlyDictionary<string, Guid>? overrides)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var result = new Dictionary<string, ComparisonStrategyDto>(StringComparer.Ordinal);
        foreach (var strategy in CatalogVocabulary.Strategies)
        {
            if (!string.Equals(strategy, CatalogVocabulary.StrategyManual, StringComparison.Ordinal) || overrides is { Count: > 0 })
            {
                result[strategy] = Summarize(lines, strategy, overrides);
            }
        }

        var baseline = result[CatalogVocabulary.StrategySingleSupplier].TotalNet;
        return result.ToDictionary(p => p.Key, p => p.Value with { SavingsVsSingle = baseline - p.Value.TotalNet }, StringComparer.Ordinal);
    }

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static Guid? BestSingleSupplier(IReadOnlyList<ComparisonLineDto> lines) =>
        lines.SelectMany(line => line.Offers
                .Where(o => !o.ExcludedByLeadTime)
                .GroupBy(o => o.SupplierId)
                .Select(g => (Supplier: g.Key, Total: g.Min(o => o.TotalNet))))
            .GroupBy(s => s.Supplier)
            .OrderByDescending(g => g.Count())
            .ThenBy(g => g.Sum(s => s.Total))
            .Select(g => (Guid?)g.Key)
            .FirstOrDefault();

    private static ComparisonStrategyDto Summarize(IReadOnlyList<ComparisonLineDto> lines, string strategy, IReadOnlyDictionary<string, Guid>? overrides)
    {
        var single = string.Equals(strategy, CatalogVocabulary.StrategySingleSupplier, StringComparison.Ordinal) ? BestSingleSupplier(lines) : null;
        var allocations = new List<ComparisonAllocationDto>();
        var uncovered = 0;
        foreach (var line in lines)
        {
            var selectable = line.Offers.Where(o => !o.ExcludedByLeadTime).ToList();
            var wanted = single;
            if (string.Equals(strategy, CatalogVocabulary.StrategyManual, StringComparison.Ordinal) && overrides is not null && overrides.TryGetValue(line.Key, out var chosenSupplier))
            {
                wanted = chosenSupplier;
            }

            var chosen = wanted is { } supplier ? Pick(selectable.Where(o => o.SupplierId == supplier), CatalogVocabulary.StrategyLowestCost) : Pick(selectable, strategy);
            var fallback = false;
            if (chosen is null && selectable.Count > 0)
            {
                chosen = Pick(selectable, CatalogVocabulary.StrategyLowestCost);
                fallback = true;
            }

            if (chosen is null || fallback)
            {
                uncovered++;
            }

            if (chosen is not null)
            {
                allocations.Add(new ComparisonAllocationDto(
                    line.Key,
                    chosen.ItemId,
                    chosen.SupplierId,
                    chosen.SupplierName,
                    chosen.RequestedQuantity,
                    chosen.EffectiveQuantity,
                    chosen.NetUnit,
                    chosen.TotalNet,
                    chosen.TotalList,
                    chosen.DutyRatePercent,
                    chosen.TotalLanded,
                    chosen.LeadTimeDays,
                    chosen.MoqPenalty,
                    fallback));
            }
        }

        var net = allocations.Sum(a => a.TotalNet);
        var list = allocations.Sum(a => a.TotalList);
        return new ComparisonStrategyDto(
            strategy,
            single,
            net,
            list,
            allocations.Sum(a => a.TotalLanded),
            list - net,
            0m,
            allocations.Count,
            uncovered,
            allocations.Count == 0 ? null : allocations.Max(a => a.LeadTimeDays ?? 0),
            allocations);
    }
}
