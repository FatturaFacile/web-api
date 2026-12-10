// <copyright file="PromotionEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// Evaluates the active promotions on priced lines (Laravel "PromotionEvaluator"). A non-stackable promotion applies only
/// when nothing applied before it and then stops the rest. Line rewards raise the promotion discount of the lines; the cart
/// tier is a document discount.
/// </summary>
/// <param name="promotions">The promotions.</param>
/// <param name="products">The catalogue products, for the free gifts.</param>
public sealed class PromotionEvaluator(IRepository<Promotion> promotions, IRepository<CatalogProduct> products)
{
    /// <summary>
    /// Evaluates the promotions valid on a day on a cart; the promotion discount of the lines is updated in place.
    /// </summary>
    /// <param name="lines">The priced lines.</param>
    /// <param name="date">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The promotions that applied, the gifts and the document discount.</returns>
    public Task<PromotionOutcome> EvaluateAsync(IReadOnlyList<PromotionCartLine> lines, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return EvaluateCoreAsync(lines, date, cancellationToken);
    }

    private static bool IsType(Promotion promotion, string type) => string.Equals(promotion.Type, type, StringComparison.Ordinal);

    private static decimal BuyXGetY(IReadOnlyList<PromotionCartLine> lines, PromotionRuleReader rules)
    {
        var buy = rules.ReadInt("buy_qty");
        var pay = rules.ReadInt("pay_qty");
        if (buy < 2 || pay < 1 || pay >= buy)
        {
            return 0m;
        }

        var productId = rules.ReadGuid("product_id");
        var total = 0m;
        foreach (var line in lines.Where(l => productId is null || productId == l.ProductId))
        {
            var free = (int)(Math.Floor(line.Quantity) / buy) * (buy - pay);
            total = PricingMath.Truncate(total + PricingMath.Truncate(free * line.NetUnitPrice, 4), 4);
        }

        return total;
    }

    private static decimal Bundle(IReadOnlyList<PromotionCartLine> lines, PromotionRuleReader rules)
    {
        var productIds = rules.ReadGuids("product_ids");
        var each = Math.Max(1, rules.ReadInt("min_each"));
        var percent = rules.ReadDecimal("discount_percent");
        if (productIds.Count == 0)
        {
            return 0m;
        }

        var bundles = int.MaxValue;
        foreach (var id in productIds)
        {
            var quantity = lines.Where(l => l.ProductId == id).Sum(l => l.Quantity);
            bundles = Math.Min(bundles, (int)(Math.Floor(quantity) / each));
        }

        if (bundles <= 0)
        {
            return 0m;
        }

        var value = 0m;
        foreach (var line in lines.Where(l => productIds.Contains(l.ProductId)))
        {
            value = PricingMath.Truncate(value + PricingMath.Truncate(bundles * each * line.NetUnitPrice, 4), 4);
        }

        return PricingMath.Truncate(value * PricingMath.Truncate(percent / 100m, 8), 4);
    }

    private static decimal CartTier(decimal total, PromotionRuleReader rules)
    {
        var best = 0m;
        foreach (var (minAmount, discountPercent) in rules.ReadTiers())
        {
            if (total >= minAmount && discountPercent > best)
            {
                best = discountPercent;
            }
        }

        return PricingMath.Truncate(total * PricingMath.Truncate(best / 100m, 8), 4);
    }

    private static void Spread(IReadOnlyList<PromotionCartLine> lines, string type, PromotionRuleReader rules, decimal amount)
    {
        var productIds = rules.ReadGuids("product_ids");
        var productId = rules.ReadGuid("product_id");
        var bundle = string.Equals(type, PromotionTypes.BundleDiscount, StringComparison.Ordinal);
        var targets = lines.Where(l => bundle ? productIds.Contains(l.ProductId) : productId is null || productId == l.ProductId).ToList();

        var baseValue = targets.Sum(l => l.LineTotal);
        foreach (var line in targets)
        {
            var share = baseValue > 0m ? PricingMath.Truncate(amount * PricingMath.Truncate(line.LineTotal / baseValue, 8), 4) : 0m;
            line.PromotionDiscount = PricingMath.Truncate(line.PromotionDiscount + share, 4);
        }
    }

    private async Task<ResolveGiftDto?> FreeGiftAsync(IReadOnlyList<PromotionCartLine> lines, PromotionRuleReader rules, string code, CancellationToken cancellationToken)
    {
        if (rules.ReadGuid("gift_product_id") is not { } giftProductId)
        {
            return null;
        }

        var trigger = rules.ReadGuid("trigger_product_id");
        var minQuantity = rules.ReadDecimal("trigger_min_quantity");
        var minAmount = rules.ReadDecimal("trigger_min_amount");
        var matching = lines.Where(l => trigger is null || trigger == l.ProductId).ToList();
        var quantity = matching.Sum(l => l.Quantity);
        var amount = matching.Sum(l => PricingMath.Truncate(l.LineTotal - l.PromotionDiscount, 4));
        if (lines.Count == 0 || quantity < minQuantity || amount < minAmount)
        {
            return null;
        }

        var product = await products.GetByIdAsync(giftProductId, cancellationToken).ConfigureAwait(false);
        if (product is null)
        {
            return null;
        }

        var giftQuantity = rules.ReadDecimal("gift_quantity", 1m);
        var treatment = rules.ReadText("vat_treatment") ?? PromotionVatTreatments.WithoutRecourse;
        var value = PricingMath.Truncate(product.SalePrice * giftQuantity, 4);

        // With recourse (rivalsa, art. 18 DPR 633/72) the VAT of the gift is charged to the customer; without it the VAT is a
        // cost of the seller and the gift line carries no VAT to charge.
        var recourse = string.Equals(treatment, PromotionVatTreatments.WithRecourse, StringComparison.Ordinal)
            ? PricingMath.Truncate(PricingMath.Truncate(value * product.TaxRate, 6) / 100m, 4)
            : 0m;
        return new ResolveGiftDto(
            product.Id,
            PricingMath.Format(giftQuantity, 4),
            PricingMath.Format(0m, 4),
            IsGift: true,
            PricingMath.Format(value, 4),
            treatment,
            PricingMath.Format(recourse, 4),
            code);
    }

    private async Task<PromotionOutcome> EvaluateCoreAsync(IReadOnlyList<PromotionCartLine> lines, DateOnly date, CancellationToken cancellationToken)
    {
        var applied = new List<AppliedPromotionDto>();
        var gifts = new List<ResolveGiftDto>();
        var documentDiscount = 0m;

        var active = (await promotions.ListAsync(p => p.IsActive, cancellationToken).ConfigureAwait(false))
            .Where(p => p.IsValidOn(date))
            .OrderBy(p => p.CreatedAt)
            .ThenBy(p => p.Code, StringComparer.Ordinal);

        foreach (var promotion in active)
        {
            if (!promotion.IsStackable && applied.Count > 0)
            {
                continue;
            }

            var rules = new PromotionRuleReader(promotion.Rules);
            var amount = 0m;
            ResolveGiftDto? gift = null;
            if (IsType(promotion, PromotionTypes.BuyXGetY))
            {
                amount = BuyXGetY(lines, rules);
            }
            else if (IsType(promotion, PromotionTypes.BundleDiscount))
            {
                amount = Bundle(lines, rules);
            }
            else if (IsType(promotion, PromotionTypes.FreeGift))
            {
                gift = await FreeGiftAsync(lines, rules, promotion.Code, cancellationToken).ConfigureAwait(false);
            }
            else if (IsType(promotion, PromotionTypes.CartValueTier))
            {
                amount = CartTier(lines.Sum(l => PricingMath.Truncate(l.LineTotal - l.PromotionDiscount, 4)), rules);
                documentDiscount = PricingMath.Truncate(documentDiscount + amount, 4);
            }

            if (gift is null && amount <= 0m)
            {
                continue;
            }

            if (gift is not null)
            {
                gifts.Add(gift);
            }
            else if (!IsType(promotion, PromotionTypes.CartValueTier))
            {
                Spread(lines, promotion.Type, rules, amount);
            }

            applied.Add(new AppliedPromotionDto(promotion.Id, promotion.Code, promotion.Type, PricingMath.Format(amount, 4), promotion.IsStackable));
            if (!promotion.IsStackable)
            {
                break;
            }
        }

        return new PromotionOutcome(applied, gifts, PricingMath.Truncate(documentDiscount, 4));
    }
}
