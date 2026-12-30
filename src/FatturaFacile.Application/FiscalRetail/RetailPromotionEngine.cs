// <copyright file="RetailPromotionEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Domain.FiscalRetail;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>
/// Computes the discounts of a ticket. Promotions are tried by priority (highest first, then name). A promotion applies when it is
/// active, inside its period, weekdays and time window, and the subtotal of the lines it targets reaches its minimum. A promotion
/// without product targets the whole ticket. A non-stackable promotion only takes untouched lines and locks them; a stackable one
/// works on what is left. Buy X get Y gives away the cheapest whole units per complete group of X + Y units.
/// </summary>
public static class RetailPromotionEngine
{
    /// <summary>Tells whether a promotion runs at a moment.</summary>
    /// <param name="promotion">The promotion.</param>
    /// <param name="utcNow">The moment, checked against the period.</param>
    /// <param name="localNow">The same moment on the calendar of the company, checked against weekdays and time window.</param>
    /// <returns>Whether it runs.</returns>
    public static bool IsActiveAt(RetailPromotion promotion, DateTime utcNow, DateTime localNow)
    {
        ArgumentNullException.ThrowIfNull(promotion);
        if (!promotion.IsActive || utcNow < promotion.StartsAt || utcNow > promotion.EndsAt)
        {
            return false;
        }

        var days = RetailPromotionWeekdays.Parse(promotion.Weekdays);
        var today = localNow.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)localNow.DayOfWeek;
        if (days.Count > 0 && !days.Contains(today))
        {
            return false;
        }

        if (promotion.TimeFrom is not { } from || promotion.TimeTo is not { } to)
        {
            return true;
        }

        var time = localNow.ToString("HH:mm", CultureInfo.InvariantCulture);
        var afterStart = string.CompareOrdinal(time, from) >= 0;
        var beforeEnd = string.CompareOrdinal(time, to) <= 0;

        // A window that crosses midnight (22:00 to 02:00) is open late in the evening or early in the morning.
        return string.CompareOrdinal(from, to) <= 0 ? afterStart && beforeEnd : afterStart || beforeEnd;
    }

    /// <summary>Applies the promotions to the lines.</summary>
    /// <param name="lines">The lines.</param>
    /// <param name="promotions">The promotions running now.</param>
    /// <returns>The promotions applied, in the order applied.</returns>
    public static IReadOnlyList<RetailAppliedPromotionDto> Evaluate(IReadOnlyList<PromotionCartLine> lines, IEnumerable<RetailPromotion> promotions)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(promotions);
        var net = lines.Select(l => PosTotals.Money(l.Quantity * l.UnitPrice)).ToArray();
        var discounted = new decimal[lines.Count];
        var locked = new bool[lines.Count];
        var applied = new List<RetailAppliedPromotionDto>();
        foreach (var promotion in promotions.OrderByDescending(p => p.Priority).ThenBy(p => p.Name, StringComparer.Ordinal))
        {
            var eligible = Enumerable.Range(0, lines.Count)
                .Where(i => Targets(promotion, lines[i]) && !locked[i] && Open(promotion, discounted[i]))
                .ToList();
            var subtotal = eligible.Sum(i => net[i] - discounted[i]);
            if (subtotal <= 0m || subtotal < promotion.MinSubtotal)
            {
                continue;
            }

            var shares = string.Equals(promotion.Type, RetailPromotionTypes.BuyXGetY, StringComparison.Ordinal)
                ? FreeUnits(promotion, eligible, lines, i => net[i] - discounted[i])
                : Spread(AmountOff(promotion, subtotal), eligible, i => net[i] - discounted[i]);
            var total = shares.Values.Sum();
            if (total <= 0m)
            {
                continue;
            }

            foreach (var (index, amount) in shares)
            {
                discounted[index] += amount;
                locked[index] |= !promotion.IsStackable;
            }

            applied.Add(new RetailAppliedPromotionDto(
                promotion.Id,
                promotion.Code,
                promotion.Name,
                total,
                [.. shares.GroupBy(s => lines[s.Key].TaxRate).OrderBy(g => g.Key).Select(g => new RetailRateDiscountDto(g.Key, g.Sum(s => s.Value)))])
            {
                LineShares = shares,
            });
        }

        return applied;
    }

    private static bool Targets(RetailPromotion promotion, PromotionCartLine line) =>
        promotion.ProductId is null || line.ProductId == promotion.ProductId;

    private static bool Open(RetailPromotion promotion, decimal discounted) => promotion.IsStackable || discounted == 0m;

    private static decimal AmountOff(RetailPromotion promotion, decimal subtotal)
    {
        var amount = string.Equals(promotion.Type, RetailPromotionTypes.Percentage, StringComparison.Ordinal)
            ? subtotal * promotion.Value / 100m
            : promotion.Value;
        return Math.Min(PosTotals.Money(amount), subtotal);
    }

    private static Dictionary<int, decimal> Spread(decimal amount, List<int> indexes, Func<int, decimal> remaining)
    {
        var baseline = indexes.Sum(remaining);
        var left = amount;
        var shares = new Dictionary<int, decimal>();
        for (var position = 0; position < indexes.Count; position++)
        {
            var index = indexes[position];
            var share = position == indexes.Count - 1 ? left : PosTotals.Money(amount * remaining(index) / baseline);
            share = Math.Min(share, remaining(index));
            left -= share;
            if (share > 0m)
            {
                shares[index] = share;
            }
        }

        return shares;
    }

    private static Dictionary<int, decimal> FreeUnits(RetailPromotion promotion, List<int> indexes, IReadOnlyList<PromotionCartLine> lines, Func<int, decimal> remaining)
    {
        if (promotion.ProductId is null || promotion.BuyQuantity is not (> 0 and var buy) || promotion.GetQuantity is not (> 0 and var get))
        {
            return [];
        }

        var cheapest = indexes.OrderBy(i => lines[i].UnitPrice).ToList();
        var free = Math.Floor(cheapest.Sum(i => Math.Floor(lines[i].Quantity)) / (buy + get)) * get;
        var shares = new Dictionary<int, decimal>();
        foreach (var index in cheapest)
        {
            var units = Math.Min(free, Math.Floor(lines[index].Quantity));
            if (units <= 0m)
            {
                continue;
            }

            shares[index] = Math.Min(units * PosTotals.Money(lines[index].UnitPrice), remaining(index));
            free -= units;
        }

        return shares;
    }
}
