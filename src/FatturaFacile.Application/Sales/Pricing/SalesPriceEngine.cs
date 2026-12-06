// <copyright file="SalesPriceEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// Discounts of a sales line (Laravel "SalesPriceEngine::determine"): the discount policy named on the document plus every
/// auto-apply promotion, in priority order. A promotion can be limited to a minimum line quantity and a minimum order amount;
/// a promotion with rules applies only through the rules that match the product, the customer or the customer group, each
/// adding its own discount (the policy named on the document keeps its header discount even when no rule matches). A
/// promotion that is not stackable applies only when it is the first one to apply, and then stops the others. Percentages
/// cascade (each applies to the price left by the previous ones); fixed discounts are amounts per unit that lower the unit
/// price, which the percentage then applies to.
/// </summary>
public static class SalesPriceEngine
{
    private const int PriceDecimals = 4;
    private const int PercentageDecimals = 2;

    /// <summary>
    /// Applies the discounts to a list price.
    /// </summary>
    /// <param name="list">The list price of the product.</param>
    /// <param name="candidates">The policies that can apply, already filtered by validity and customer; any order.</param>
    /// <param name="line">What the policies look at on the line.</param>
    /// <returns>The price of the line.</returns>
    public static SalesPriceDto Determine(ListPriceQuote list, IReadOnlyList<DiscountCandidate> candidates, SalesLineContext line)
    {
        ArgumentNullException.ThrowIfNull(list);
        ArgumentNullException.ThrowIfNull(candidates);
        ArgumentNullException.ThrowIfNull(line);
        var remaining = 1m;
        var fixedTotal = 0m;
        var applied = new List<AppliedDiscountDto>();
        foreach (var candidate in candidates.OrderBy(c => c.Policy.Priority).ThenBy(c => c.Policy.Code, StringComparer.Ordinal))
        {
            var policy = candidate.Policy;
            var named = line.ExplicitPolicyId == policy.Id;
            if (Contribution(candidate, line, named) is not { } contribution || (!policy.IsStackable && applied.Count > 0))
            {
                continue;
            }

            remaining *= 1m - (Math.Min(contribution.Percentage, 100m) / 100m);
            fixedTotal += contribution.FixedAmount;
            applied.Add(new AppliedDiscountDto(
                policy.Id,
                policy.Code,
                policy.Name,
                policy.Priority,
                Round(contribution.Percentage, PercentageDecimals),
                Round(contribution.FixedAmount, PriceDecimals),
                named));
            if (!policy.IsStackable)
            {
                break;
            }
        }

        var unitPrice = Round(Math.Max(list.Price - fixedTotal, 0m), PriceDecimals);
        return new SalesPriceDto(
            Round(list.Price, PriceDecimals),
            list.Source,
            list.PriceListId,
            unitPrice,
            Round((1m - remaining) * 100m, PercentageDecimals),
            Round(list.Price - unitPrice, PriceDecimals),
            Round(unitPrice * remaining, PriceDecimals),
            applied);
    }

    private static decimal Round(decimal value, int decimals) => Math.Round(value, decimals, MidpointRounding.AwayFromZero);

    private static (decimal Percentage, decimal FixedAmount)? Contribution(DiscountCandidate candidate, SalesLineContext line, bool named)
    {
        var policy = candidate.Policy;
        var belowQuantity = policy.MinQuantity > 0 && line.Quantity < policy.MinQuantity;
        var belowOrderAmount = policy.MinOrderAmount > 0 && (line.OrderAmount is null || line.OrderAmount < policy.MinOrderAmount);
        if (belowQuantity || belowOrderAmount)
        {
            return null;
        }

        var matching = candidate.Rules.Where(rule => RuleMatches(rule, line)).ToList();
        if (candidate.Rules.Count > 0 && matching.Count == 0 && !named)
        {
            return null;
        }

        var isPercentage = string.Equals(policy.DiscountType, DiscountTypes.Percentage, StringComparison.Ordinal);
        var percentage = isPercentage ? policy.Value : 0m;
        var fixedAmount = isPercentage ? 0m : policy.Value;
        return (percentage + matching.Sum(rule => rule.DiscountPercent), fixedAmount + matching.Sum(rule => rule.DiscountFixedAmount));
    }

    private static bool RuleMatches(DiscountPolicyRule rule, SalesLineContext line)
    {
        var targeted = Targets(rule.ProductId, line.ProductId) && Targets(rule.CustomerGroupId, line.CustomerGroupId) && Targets(rule.ContactId, line.ContactId);
        return rule.HasTarget && line.Quantity >= rule.MinThreshold && targeted;
    }

    private static bool Targets(Guid? ruleValue, Guid? lineValue) => ruleValue is null || ruleValue == lineValue;
}
