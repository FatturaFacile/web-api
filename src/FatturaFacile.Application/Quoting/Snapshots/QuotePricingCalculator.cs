// <copyright file="QuotePricingCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Resolution;
using FatturaFacile.Domain.Quoting;

namespace FatturaFacile.Application.Quoting.Snapshots;

/// <summary>
/// Prices an interactive quote for a selection of the customer (Laravel "QuotePricingCalculator"): volume tiers, line,
/// section and quote discounts, VAT by rate, the cash rounding step and the margin. Every product is truncated at eight
/// decimals like the "bcmath" original and every result is rounded half away from zero.
/// </summary>
public static class QuotePricingCalculator
{
    private const int Scale = 8;

    private const decimal Hundred = 100m;

    /// <summary>
    /// Prices the quote.
    /// </summary>
    /// <param name="sections">The sections.</param>
    /// <param name="lines">The lines, in order.</param>
    /// <param name="selections">The choices of the customer by line; a line without choice follows its default.</param>
    /// <param name="headerDiscountPercent">The discount of the whole quote in percent.</param>
    /// <param name="roundingStep">The step the payable total is rounded to; zero or less for no rounding.</param>
    /// <returns>The prices and the totals.</returns>
    public static QuotePricing Calculate(
        IReadOnlyList<QuoteSnapshotSection> sections,
        IReadOnlyList<QuoteSnapshotLine> lines,
        IReadOnlyDictionary<Guid, bool> selections,
        decimal headerDiscountPercent,
        decimal roundingStep)
    {
        ArgumentNullException.ThrowIfNull(sections);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(selections);
        var included = ResolveIncluded(lines, selections);
        var sectionDiscount = sections.ToDictionary(s => s.Id, s => s.DiscountPercent);
        var results = new Dictionary<Guid, QuoteLinePricing>();
        var sectionTotals = new Dictionary<Guid, decimal>();
        var running = new Dictionary<Guid, decimal>();
        var netByRate = new SortedDictionary<decimal, decimal>();
        var cost = 0m;

        foreach (var line in lines)
        {
            var sectionId = line.SectionId ?? Guid.Empty;
            if (string.Equals(line.LineType, CpqLineTypes.Subtotal, StringComparison.Ordinal))
            {
                results[line.Id] = new QuoteLinePricing(Included: true, UnitPrice: null, ListTotal: 0m, Discount: 0m, Net: 0m, TaxRate: null, RunningSubtotal: Round(running.GetValueOrDefault(sectionId), 2));
                continue;
            }

            var priced = CpqLineTypes.IsPriced(line.LineType);
            if (!priced || !included.GetValueOrDefault(line.Id))
            {
                results[line.Id] = new QuoteLinePricing(!priced, UnitPrice: null, ListTotal: 0m, Discount: 0m, Net: 0m, TaxRate: null);
                continue;
            }

            var unit = UnitPrice(line);
            var listTotal = PricingMath.Truncate(line.Quantity * unit, Scale);
            var lineDiscount = PricingMath.Truncate(PricingMath.Truncate(listTotal * line.DiscountPercent, Scale) / Hundred, Scale) + line.DiscountFixed;
            var afterLine = FloorZero(listTotal - lineDiscount);
            var afterSection = ApplyPercent(afterLine, sectionDiscount.GetValueOrDefault(sectionId));
            var afterHeader = ApplyPercent(afterSection, headerDiscountPercent);
            var net = Round(afterHeader, 2);
            var rate = Round(line.TaxRate, 4);

            results[line.Id] = new QuoteLinePricing(Included: true, Round(unit, 4), Round(listTotal, 2), Round(listTotal - afterHeader, 2), net, rate);
            netByRate[rate] = netByRate.GetValueOrDefault(rate) + net;
            sectionTotals[sectionId] = sectionTotals.GetValueOrDefault(sectionId) + net;
            running[sectionId] = running.GetValueOrDefault(sectionId) + net;
            cost += PricingMath.Truncate(line.Quantity * line.UnitCost, Scale);
        }

        var breakdown = new List<QuoteTaxBreakdown>();
        var totalNet = 0m;
        var totalTax = 0m;
        foreach (var (rate, net) in netByRate)
        {
            var tax = Round(PricingMath.Truncate(PricingMath.Truncate(net * rate, Scale) / Hundred, Scale), 2);
            breakdown.Add(new QuoteTaxBreakdown(rate, net, tax));
            totalNet += net;
            totalTax += tax;
        }

        var gross = totalNet + totalTax;
        var payable = RoundToStep(gross, roundingStep);
        var roundedCost = Round(cost, 2);
        var margin = totalNet - roundedCost;
        decimal? marginPercent = totalNet == 0m ? null : Round(PricingMath.Truncate(PricingMath.Truncate(margin / totalNet, Scale) * Hundred, Scale), 2);
        var subtotals = sections.Select(s => s.Id).Concat(sectionTotals.Keys).Distinct().ToDictionary(id => id, id => Round(sectionTotals.GetValueOrDefault(id), 2));

        return new QuotePricing(results, subtotals, breakdown, new QuoteTotals(totalNet, totalTax, gross, payable - gross, payable, roundedCost, margin, marginPercent));
    }

    /// <summary>
    /// Decides which lines are in the offer: the mandatory ones, the optional ones the customer kept (or selected by default)
    /// and one line for each group of alternatives.
    /// </summary>
    /// <param name="lines">The lines.</param>
    /// <param name="selections">The choices of the customer by line.</param>
    /// <returns>Whether each line is included, by line.</returns>
    public static IReadOnlyDictionary<Guid, bool> ResolveIncluded(IReadOnlyList<QuoteSnapshotLine> lines, IReadOnlyDictionary<Guid, bool> selections)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(selections);
        var included = new Dictionary<Guid, bool>();
        var groups = new Dictionary<string, List<QuoteSnapshotLine>>(StringComparer.Ordinal);

        foreach (var line in lines)
        {
            if (string.Equals(line.SelectionMode, CpqSelectionModes.Optional, StringComparison.Ordinal))
            {
                included[line.Id] = selections.TryGetValue(line.Id, out var chosen) ? chosen : line.IsDefaultSelected;
            }
            else if (string.Equals(line.SelectionMode, CpqSelectionModes.AlternativeGroup, StringComparison.Ordinal))
            {
                var key = line.AlternativeGroup ?? "default";
                if (!groups.TryGetValue(key, out var group))
                {
                    group = [];
                    groups[key] = group;
                }

                group.Add(line);
            }
            else
            {
                included[line.Id] = true;
            }
        }

        foreach (var group in groups.Values)
        {
            var chosen = group.FirstOrDefault(c => selections.TryGetValue(c.Id, out var picked) && picked)
                ?? group.FirstOrDefault(c => c.IsDefaultSelected)
                ?? group[0];
            foreach (var candidate in group)
            {
                included[candidate.Id] = candidate.Id == chosen.Id;
            }
        }

        return included;
    }

    private static decimal UnitPrice(QuoteSnapshotLine line)
    {
        var unit = line.UnitPrice;
        decimal? bestMin = null;
        foreach (var tier in line.TierPrices ?? [])
        {
            if (line.Quantity >= tier.MinQty && (bestMin is null || tier.MinQty > bestMin))
            {
                bestMin = tier.MinQty;
                unit = tier.UnitPrice;
            }
        }

        return unit;
    }

    private static decimal ApplyPercent(decimal amount, decimal percent) =>
        percent == 0m ? amount : PricingMath.Truncate(amount * PricingMath.Truncate(1m - PricingMath.Truncate(percent / Hundred, Scale), Scale), Scale);

    private static decimal FloorZero(decimal value) => value < 0m ? 0m : value;

    private static decimal RoundToStep(decimal amount, decimal step)
    {
        if (step <= 0m)
        {
            return amount;
        }

        var steps = Round(PricingMath.Truncate(amount / step, Scale), 0);
        return Round(steps * step, 2);
    }

    private static decimal Round(decimal value, int decimals) => Math.Round(value, decimals, MidpointRounding.AwayFromZero);
}
