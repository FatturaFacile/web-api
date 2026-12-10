// <copyright file="PriceResolutionEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Pricing.Margin;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// Deterministic price resolution of sales lines (Laravel "PriceResolutionEngine"). The base price comes from the first tier
/// that has one: a special price of the customer for the product (valid on the date, in the currency); the price list of the
/// document; the price list assigned to the customer; the price lists of the sales channel and currency, highest priority
/// first; the default price list of the currency, then the catalogue price of the product. The cascade of the item (or special
/// price) and the manual cascade of the line are then applied, the result is rounded with the rounding mode of the price list,
/// promotions are evaluated on the whole cart and the margin guardrail judges every line.
/// </summary>
/// <param name="priceLists">The price lists.</param>
/// <param name="priceListItems">The price list items.</param>
/// <param name="specialPrices">The customer special prices.</param>
/// <param name="products">The catalogue products.</param>
/// <param name="promotions">The promotion evaluator.</param>
/// <param name="guardrail">The margin guardrail.</param>
public sealed class PriceResolutionEngine(
    IRepository<PriceList> priceLists,
    IRepository<PriceListItem> priceListItems,
    IRepository<CustomerSpecialPrice> specialPrices,
    IRepository<CatalogProduct> products,
    PromotionEvaluator promotions,
    MarginGuardrail guardrail)
{
    /// <summary>The tier of a special price of the customer.</summary>
    public const string TierCustomerSpecial = "customer_special_price";

    /// <summary>The tier of the price list assigned to the customer.</summary>
    public const string TierCustomerList = "customer_price_list";

    /// <summary>The tier of a price list of the sales channel.</summary>
    public const string TierChannelList = "channel_price_list";

    /// <summary>The tier of a default price list, or of the catalogue price.</summary>
    public const string TierBase = "base_price";

    /// <summary>The tier of the price list of the document.</summary>
    public const string TierDocumentList = "document_price_list";

    /// <summary>
    /// Resolves the prices of a cart.
    /// </summary>
    /// <param name="request">The cart.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolution.</returns>
    /// <exception cref="EntityNotFoundException">A product does not exist.</exception>
    public Task<ResolveResultDto> ResolveAsync(PricingRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ResolveCoreAsync(request, cancellationToken);
    }

    private static string? DocumentMargin(decimal total, decimal cost) =>
        total <= 0m ? null : PricingMath.Format(PricingMath.Truncate(PricingMath.Truncate(total - cost, 4) / total, 8) * 100m, 2);

    private static bool InWindow(DateOnly? from, DateOnly? to, DateOnly day) =>
        (from is null || from <= day) && (to is null || to >= day);

    private static bool SameChannel(PriceList list, string channel) => string.Equals(list.Channel, channel, StringComparison.Ordinal);

    private static string ChannelRounding(IReadOnlyList<PriceList> lists, string channel) =>
        lists.Where(l => SameChannel(l, channel)).OrderByDescending(l => l.Priority).FirstOrDefault()?.RoundingMode ?? PriceRoundingModes.None;

    private static Dictionary<string, object?> TraceEntry(string rule, params (string Key, object? Value)[] values)
    {
        var entry = new Dictionary<string, object?>(StringComparer.Ordinal) { ["rule"] = rule };
        foreach (var (key, value) in values)
        {
            entry[key] = value;
        }

        return entry;
    }

    private static bool ItemFits(PriceListItem item, Guid listId, Guid productId, decimal quantity)
    {
        var sameRow = item.PriceListId == listId && item.ProductId == productId;
        var inBand = item.MinQuantity <= quantity && (item.MaxQuantity is null || item.MaxQuantity >= quantity);
        return sameRow && inBand;
    }

    private static (decimal Price, PriceListItem Item)? PriceInList(PriceList list, ResolutionContext context, Guid productId, decimal quantity)
    {
        var adjustments = new List<decimal>();
        var seen = new HashSet<Guid>();
        var current = list;

        while (seen.Add(current.Id))
        {
            var listId = current.Id;
            var item = context.Items
                .Where(i => ItemFits(i, listId, productId, quantity) && InWindow(i.ValidFrom, i.ValidTo, context.Date))
                .OrderByDescending(i => i.MinQuantity)
                .ThenBy(i => i.ValidFrom is null)
                .ThenByDescending(i => i.ValidFrom)
                .FirstOrDefault();

            if (item is not null)
            {
                var price = adjustments.Aggregate(item.Price, (p, percent) => PricingMath.Truncate(PricingMath.Truncate(p * (100m + percent), 7) / 100m, 4));
                return (PricingMath.Truncate(price, 4), item);
            }

            var parentId = current.ParentPriceListId;
            var parent = context.Lists.FirstOrDefault(l => l.Id == parentId);
            if (parent is null)
            {
                return null;
            }

            adjustments.Insert(0, current.PriceAdjustmentPercent ?? 0m);
            current = parent;
        }

        return null;
    }

    private static List<(string Tier, PriceList? List)> Candidates(ResolutionContext context)
    {
        var candidates = new List<(string Tier, PriceList? List)>();
        if (context.DocumentPriceListId is { } documentList)
        {
            candidates.Add((TierDocumentList, context.Lists.FirstOrDefault(l => l.Id == documentList)));
        }

        if (context.CustomerPriceListId is { } customerList)
        {
            candidates.Add((TierCustomerList, context.Lists.FirstOrDefault(l => l.Id == customerList)));
        }

        foreach (var list in context.Lists.Where(l => SameChannel(l, context.Channel)).OrderByDescending(l => l.Priority))
        {
            candidates.Add((TierChannelList, list));
        }

        foreach (var list in context.Lists.Where(l => l.IsDefault).OrderByDescending(l => l.Priority))
        {
            candidates.Add((TierBase, list));
        }

        return candidates;
    }

    private static BaseResolution BasePrice(CatalogProduct product, decimal quantity, ResolutionContext context)
    {
        var trace = new List<IReadOnlyDictionary<string, object?>>();
        var special = context.SpecialFor(product.Id);
        if (special?.FixedPrice is { } fixedPrice)
        {
            var price = PricingMath.Truncate(fixedPrice, 4);
            trace.Add(TraceEntry(TierCustomerSpecial, ("special_price_id", special.Id), ("price", PricingMath.Format(price, 4))));
            return new BaseResolution(price, TierCustomerSpecial, List: null, Item: null, special, trace);
        }

        foreach (var (tier, list) in Candidates(context))
        {
            if (list is not null && PriceInList(list, context, product.Id, quantity) is { } found)
            {
                trace.Add(TraceEntry(tier, ("price_list_id", list.Id), ("price_list_item_id", found.Item.Id), ("price", PricingMath.Format(found.Price, 4))));
                return new BaseResolution(found.Price, tier, list, found.Item, special, trace);
            }
        }

        var catalogue = PricingMath.Truncate(product.SalePrice, 4);
        trace.Add(TraceEntry(TierBase, ("source", "product"), ("price", PricingMath.Format(catalogue, 4))));
        return new BaseResolution(catalogue, TierBase, List: null, Item: null, special, trace);
    }

    private static void TraceCascade(List<IReadOnlyDictionary<string, object?>> trace, string rule, DiscountCascade cascade, decimal price) =>
        trace.Add(TraceEntry(rule, ("notation", cascade.Notation()), ("mode", cascade.Mode), ("effective_percent", PricingMath.Format(cascade.EffectivePercent(), 4)), ("price", PricingMath.Format(price, 4))));

    private static PricedLine PriceLine(int index, PricingLine line, ResolutionContext context)
    {
        var product = context.Products.GetValueOrDefault(line.ProductId) ?? throw EntityNotFoundException.For("product", line.ProductId);
        var quantity = PricingMath.Truncate(line.Quantity, 4);
        var resolution = BasePrice(product, quantity, context);
        var trace = resolution.Trace;

        var cascade = DiscountCascade.Parse(
            resolution.Special?.DiscountCascade ?? resolution.Item?.DiscountCascade,
            resolution.Special?.DiscountMode ?? resolution.Item?.DiscountMode);
        var afterList = cascade.Apply(resolution.Price);
        if (!cascade.IsEmpty)
        {
            TraceCascade(trace, "discount_cascade", cascade, afterList);
        }

        var manual = DiscountCascade.Parse(line.ManualDiscountCascade);
        var afterManual = manual.Apply(afterList);
        if (!manual.IsEmpty)
        {
            TraceCascade(trace, "manual_discount_cascade", manual, afterManual);
        }

        var roundingMode = resolution.List?.RoundingMode ?? ChannelRounding(context.Lists, context.Channel);
        var net = PricingMath.Truncate(PriceRoundingModes.Apply(afterManual, roundingMode), 4);
        var delta = PricingMath.Truncate(net - afterManual, 4);
        if (!string.Equals(roundingMode, PriceRoundingModes.None, StringComparison.Ordinal))
        {
            trace.Add(TraceEntry("rounding", ("mode", roundingMode), ("delta", PricingMath.Format(delta, 4)), ("price", PricingMath.Format(net, 4))));
        }

        var discountPercent = 0m;
        if (resolution.Price > 0m)
        {
            discountPercent = PricingMath.Truncate((1m - PricingMath.Truncate(net / resolution.Price, 8)) * 100m, 2);
        }

        return new PricedLine(index, product, quantity, resolution, new PricedFigures(cascade, manual, discountPercent, roundingMode, delta, net, PricingMath.Truncate(net * quantity, 4)));
    }

    private async Task<ResolveResultDto> ResolveCoreAsync(PricingRequest request, CancellationToken cancellationToken)
    {
        var context = await LoadAsync(request, cancellationToken).ConfigureAwait(false);
        var priced = request.Lines.Select((line, index) => PriceLine(index, line, context)).ToList();

        var cart = priced.ConvertAll(p => new PromotionCartLine(p.Product.Id, p.Quantity, p.Figures.LineTotal, p.Figures.NetUnitPrice));
        var outcome = await promotions.EvaluateAsync(cart, request.Date, cancellationToken).ConfigureAwait(false);

        var subtotal = 0m;
        var cost = 0m;
        var evaluations = new List<MarginEvaluation>();
        var resolved = new List<ResolveLineDto>();
        for (var i = 0; i < priced.Count; i++)
        {
            var line = priced[i];
            var discount = cart[i].PromotionDiscount;
            var lineNet = PricingMath.Truncate(line.Figures.LineTotal - discount, 4);
            var effectiveUnit = line.Quantity > 0m ? PricingMath.Truncate(lineNet / line.Quantity, 4) : line.Figures.NetUnitPrice;
            var margin = await guardrail.EvaluateAsync(line.Product, effectiveUnit, line.PriceListId, overrideCost: null, cancellationToken).ConfigureAwait(false);
            evaluations.Add(margin);
            subtotal = PricingMath.Truncate(subtotal + lineNet, 4);
            cost = PricingMath.Truncate(cost + PricingMath.Truncate(margin.Cost * line.Quantity, 4), 4);
            resolved.Add(line.ToDto(new LineAdjustments(discount, lineNet, effectiveUnit), margin));
        }

        var total = PricingMath.Truncate(subtotal - outcome.DocumentDiscount, 4);
        var summary = MarginGuardrail.Summarize(evaluations);
        return new ResolveResultDto(
            request.Currency,
            request.Channel,
            request.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            resolved,
            outcome.Gifts,
            outcome.Applied,
            PricingMath.Format(outcome.DocumentDiscount, 4),
            PricingMath.Format(subtotal, 4),
            PricingMath.Format(total, 4),
            new ResolveMarginDto(summary.Status, PricingMath.Format(summary.MarginPercent, 2), PricingMath.Format(summary.ThresholdPercent, 2), DocumentMargin(total, cost)));
    }

    private async Task<ResolutionContext> LoadAsync(PricingRequest request, CancellationToken cancellationToken)
    {
        var productIds = request.Lines.Select(l => l.ProductId).Distinct().ToArray();
        var found = await products.ListAsync(p => productIds.Contains(p.Id), cancellationToken).ConfigureAwait(false);

        var currency = request.Currency;
        var date = request.Date;
        var activeLists = (await priceLists.ListAsync(l => l.IsActive && l.Currency == currency, cancellationToken).ConfigureAwait(false))
            .Where(l => InWindow(l.ValidFrom, l.ValidTo, date))
            .ToList();
        var listIds = activeLists.Select(l => l.Id).ToArray();
        var items = listIds.Length == 0
            ? []
            : await priceListItems.ListAsync(i => productIds.Contains(i.ProductId) && listIds.Contains(i.PriceListId), cancellationToken).ConfigureAwait(false);

        IReadOnlyList<CustomerSpecialPrice> specials = [];
        if (request.CustomerId is { } customer)
        {
            var candidates = await specialPrices
                .ListAsync(s => s.CustomerId == customer && productIds.Contains(s.ProductId) && s.Currency == currency, cancellationToken)
                .ConfigureAwait(false);
            specials = [.. candidates.Where(s => InWindow(s.ValidFrom, s.ValidTo, date))];
        }

        return new ResolutionContext(request, activeLists, items, specials, found.ToDictionary(p => p.Id));
    }

    private sealed record BaseResolution(
        decimal Price,
        string Tier,
        PriceList? List,
        PriceListItem? Item,
        CustomerSpecialPrice? Special,
        List<IReadOnlyDictionary<string, object?>> Trace);

    private sealed record ResolutionContext(
        PricingRequest Request,
        IReadOnlyList<PriceList> Lists,
        IReadOnlyList<PriceListItem> Items,
        IReadOnlyList<CustomerSpecialPrice> Specials,
        Dictionary<Guid, CatalogProduct> Products)
    {
        public string Channel => Request.Channel;

        public DateOnly Date => Request.Date;

        public Guid? CustomerPriceListId => Request.CustomerPriceListId;

        public Guid? DocumentPriceListId => Request.DocumentPriceListId;

        public CustomerSpecialPrice? SpecialFor(Guid productId) =>
            Specials.Where(s => s.ProductId == productId).OrderBy(s => s.ValidFrom is null).ThenByDescending(s => s.ValidFrom).FirstOrDefault();
    }

    private sealed record PricedFigures(
        DiscountCascade Cascade,
        DiscountCascade Manual,
        decimal DiscountPercent,
        string RoundingMode,
        decimal RoundingDelta,
        decimal NetUnitPrice,
        decimal LineTotal);

    private sealed record LineAdjustments(decimal PromotionDiscount, decimal LineNet, decimal EffectiveUnit);

    private sealed record PricedLine(int Index, CatalogProduct Product, decimal Quantity, BaseResolution Resolution, PricedFigures Figures)
    {
        public Guid? PriceListId => Resolution.List?.Id;

        public ResolveLineDto ToDto(LineAdjustments adjustments, MarginEvaluation margin) =>
            new(
                Index,
                Product.Id,
                PricingMath.Format(Quantity, 4),
                PricingMath.Format(Resolution.Price, 4),
                Resolution.Tier,
                PriceListId,
                Figures.Cascade.Notation(),
                Figures.Cascade.Mode,
                Figures.Manual.Notation(),
                PricingMath.Format(Figures.DiscountPercent, 2),
                Figures.RoundingMode,
                PricingMath.Format(Figures.RoundingDelta, 4),
                PricingMath.Format(Figures.NetUnitPrice, 4),
                PricingMath.Format(Figures.LineTotal, 4),
                Resolution.Trace,
                PricingMath.Format(adjustments.PromotionDiscount, 4),
                PricingMath.Format(adjustments.LineNet, 4),
                PricingMath.Format(adjustments.EffectiveUnit, 4),
                PricingMath.Format(margin.Cost, 4),
                PricingMath.Format(margin.MarginPercent, 2),
                margin.Status,
                PricingMath.Format(margin.ThresholdPercent, 2),
                margin.RequiresApprovalRole);
    }
}
