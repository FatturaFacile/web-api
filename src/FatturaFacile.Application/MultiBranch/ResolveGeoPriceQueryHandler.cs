// <copyright file="ResolveGeoPriceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>
/// Handles <see cref="ResolveGeoPriceQuery"/>: the lists that apply on the day and match the destination or the branch, by priority,
/// then specificity, then code; without a match the default list of the branch. A list that cannot price the product is skipped.
/// </summary>
/// <param name="priceLists">The geographic price lists.</param>
/// <param name="overrides">The item prices.</param>
/// <param name="branches">The branches.</param>
/// <param name="products">The products.</param>
/// <param name="stockItems">The stock items, for the weight of a product.</param>
/// <param name="baseLists">The sales price lists.</param>
/// <param name="baseItems">The items of the sales price lists.</param>
/// <param name="converter">The currency converter.</param>
/// <param name="clock">The clock.</param>
public sealed class ResolveGeoPriceQueryHandler(
    IRepository<GeographicRegionalPriceList> priceLists,
    IRepository<GeographicPriceListItemOverride> overrides,
    IRepository<Branch> branches,
    IRepository<CatalogProduct> products,
    IRepository<StockItem> stockItems,
    IRepository<PriceList> baseLists,
    IRepository<PriceListItem> baseItems,
    GeoPriceCurrencyConverter converter,
    IDateTimeProvider clock)
    : IRequestHandler<ResolveGeoPriceQuery, GeoResolvedPriceDto>
{
    /// <inheritdoc/>
    public Task<GeoResolvedPriceDto> Handle(ResolveGeoPriceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GeoResolvedPriceDto> HandleCoreAsync(ResolveGeoPriceQuery query, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(query.ProductId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw MultiBranchErrors.ProductNotFound();
        var day = query.Date ?? DateOnly.FromDateTime(clock.UtcNow);
        var candidates = await CandidatesAsync(query, day, cancellationToken).ConfigureAwait(false);
        if (candidates.Count == 0)
        {
            throw MultiBranchErrors.PriceListNotFound();
        }

        var weight = query.WeightKg ?? (await UnitWeightAsync(product.Id, cancellationToken).ConfigureAwait(false) * query.Quantity!.Value);
        foreach (var list in candidates)
        {
            var price = await PriceAsync(list, product, query, day, weight, cancellationToken).ConfigureAwait(false);
            if (price is not null)
            {
                return price;
            }
        }

        throw MultiBranchErrors.PriceNotFound();
    }

    private async Task<IReadOnlyList<GeographicRegionalPriceList>> CandidatesAsync(ResolveGeoPriceQuery query, DateOnly day, CancellationToken cancellationToken)
    {
        var branch = query.BranchId is { } branchId
            ? await branches.GetByIdAsync(branchId, cancellationToken).ConfigureAwait(false)
                ?? throw RequestValidationException.ForField("branch_id", "The selected branch id is invalid.")
            : null;
        if (query.PriceListId is { } wanted && !await priceLists.AnyAsync(l => l.Id == wanted, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("price_list_id", "The selected price list id is invalid.");
        }

        var active = await priceLists.ListAsync(l => l.IsActive, cancellationToken).ConfigureAwait(false);
        var valid = active.Where(l => (l.ValidFrom is null || l.ValidFrom <= day) && (l.ValidTo is null || l.ValidTo >= day)).ToList();

        // An explicit list is taken as it is, whatever its zones.
        if (query.PriceListId is { } explicitId)
        {
            return [.. valid.Where(l => l.Id == explicitId)];
        }

        var matching = valid
            .Select(l => (List: l, Score: GeoZoneMatcher.Specificity(l.Zones, query.Country, query.Canton, query.Region, query.Province, query.BranchId)))
            .Where(static row => row.Score is not null)
            .OrderBy(static row => row.List.Priority)
            .ThenByDescending(static row => row.Score)
            .ThenBy(static row => row.List.Code, StringComparer.Ordinal)
            .Select(static row => row.List)
            .ToList();
        return matching.Count > 0 || branch?.DefaultGeoPriceListId is not { } fallback
            ? matching
            : [.. valid.Where(l => l.Id == fallback)];
    }

    private async Task<GeoResolvedPriceDto?> PriceAsync(GeographicRegionalPriceList list, CatalogProduct product, ResolveGeoPriceQuery query, DateOnly day, decimal weight, CancellationToken cancellationToken)
    {
        var currency = query.Currency ?? list.CurrencyCode;
        var quantity = query.Quantity!.Value;
        var listId = list.Id;
        var productId = product.Id;
        var rows = await overrides.ListAsync(o => o.GeoPriceListId == listId && o.ProductId == productId, cancellationToken).ConfigureAwait(false);
        var row = rows.Where(o => o.MinQuantity <= quantity).OrderByDescending(o => o.MinQuantity).FirstOrDefault();
        decimal? itemPrice = row is null
            ? null
            : await converter.ConvertAsync(row.OverrideUnitPrice, list.CurrencyCode, currency, day, cancellationToken).ConfigureAwait(false);
        var basePrice = row is null ? await BasePriceAsync(list, product, quantity, currency, day, cancellationToken).ConfigureAwait(false) : null;
        if (itemPrice is null && basePrice is null)
        {
            return null;
        }

        // A percentage has no currency; the fixed amounts are stated in the currency of the list.
        var percentage = string.Equals(list.TransportZoneSurchargeType, GeoSurchargeTypes.Percentage, StringComparison.Ordinal);
        var surcharge = percentage
            ? list.TransportZoneSurchargeValue
            : await converter.ConvertAsync(list.TransportZoneSurchargeValue, list.CurrencyCode, currency, day, cancellationToken).ConfigureAwait(false);
        var tiers = new List<GeoWeightTier>();
        foreach (var tier in list.TransportZoneWeightTiers ?? [])
        {
            var amount = await converter.ConvertAsync(tier.Amount, list.CurrencyCode, currency, day, cancellationToken).ConfigureAwait(false);
            tiers.Add(tier with { Amount = amount });
        }

        var price = GeoPriceCalculator.Compute(
            itemPrice,
            basePrice,
            list.RegionalMarkupOrDiscountPct,
            new GeoSurchargeTerms(list.TransportZoneSurchargeType, surcharge, tiers),
            quantity,
            weight);
        return price with { PriceListId = list.Id, PriceListCode = list.Code, Currency = currency };
    }

    private async Task<decimal?> BasePriceAsync(GeographicRegionalPriceList list, CatalogProduct product, decimal quantity, string currency, DateOnly day, CancellationToken cancellationToken)
    {
        if (list.BasePriceListId is not { } baseId)
        {
            return product.SalePrice > 0m
                ? await converter.ConvertAsync(product.SalePrice, list.CurrencyCode, currency, day, cancellationToken).ConfigureAwait(false)
                : null;
        }

        var baseList = await baseLists.GetByIdAsync(baseId, cancellationToken).ConfigureAwait(false);
        if (baseList is null)
        {
            return null;
        }

        var productId = product.Id;
        var found = await baseItems.ListAsync(i => i.PriceListId == baseId && i.ProductId == productId, cancellationToken).ConfigureAwait(false);
        var item = found.Where(i => i.Matches(quantity, day)).OrderByDescending(i => i.MinQuantity).FirstOrDefault();
        return item is null
            ? null
            : await converter.ConvertAsync(DiscountModes.Apply(item.Price, item.DiscountCascade, item.DiscountMode), baseList.Currency, currency, day, cancellationToken).ConfigureAwait(false);
    }

    private async Task<decimal> UnitWeightAsync(Guid productId, CancellationToken cancellationToken)
    {
        var items = await stockItems.ListAsync(i => i.ProductId == productId, cancellationToken).ConfigureAwait(false);
        return items.Select(static i => i.WeightKg ?? i.NetWeightKg).FirstOrDefault(static w => w > 0m) ?? 0m;
    }
}
