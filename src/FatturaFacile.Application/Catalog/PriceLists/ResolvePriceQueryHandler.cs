// <copyright file="ResolvePriceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// Handles <see cref="ResolvePriceQuery"/>. The list is the one assigned to the contact when it applies on the date,
/// otherwise the default list with the highest priority. The price is the item with the highest minimum quantity that
/// covers the quantity; when the list has none the search continues in the parent list, scaled by the adjustment of
/// every list passed. The discount cascade is applied and the rounding mode of the starting list rounds the result.
/// </summary>
/// <param name="priceLists">The price list repository.</param>
/// <param name="items">The item repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="contacts">The contact lookup.</param>
/// <param name="clock">The clock.</param>
public sealed class ResolvePriceQueryHandler(
    IRepository<PriceList> priceLists,
    IRepository<PriceListItem> items,
    IQueryExecutor executor,
    IContactPricingLookup contacts,
    IDateTimeProvider clock)
    : IRequestHandler<ResolvePriceQuery, ResolvedPriceDto>
{
    /// <inheritdoc/>
    public Task<ResolvedPriceDto> Handle(ResolvePriceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ResolvedPriceDto NoPrice(Guid productId, Guid? priceListId, string? currency, decimal quantity, DateOnly date) => new(
        ProductId: productId,
        PriceListId: priceListId,
        Currency: currency,
        Quantity: quantity,
        Date: date,
        BasePrice: null,
        DiscountCascade: null,
        DiscountMode: null,
        Price: null);

    private async Task<ResolvedPriceDto> HandleCoreAsync(ResolvePriceQuery query, CancellationToken cancellationToken)
    {
        var productId = query.ProductId.Value!.Value;
        var quantity = query.Quantity.Value ?? 1m;
        var date = DateOnly.FromDateTime(query.Date.Value ?? clock.UtcNow);
        var start = query.PriceListId.Value is { } named
            && await priceLists.GetByIdAsync(named, cancellationToken).ConfigureAwait(false) is { } explicitList
            && explicitList.AppliesOn(date)
                ? explicitList
                : await FindStartingListAsync(query.ContactId.Value, date, cancellationToken).ConfigureAwait(false);
        if (start is null)
        {
            return NoPrice(productId, priceListId: null, currency: null, quantity, date);
        }

        var factor = 1m;
        var visited = new HashSet<Guid>();
        var current = (PriceList?)start;
        while (current is not null && visited.Add(current.Id))
        {
            var listId = current.Id;
            var candidates = await items.ListAsync(i => i.PriceListId == listId && i.ProductId == productId, cancellationToken).ConfigureAwait(false);
            var match = candidates.Where(i => i.Matches(quantity, date)).OrderByDescending(i => i.MinQuantity).FirstOrDefault();
            if (match is not null)
            {
                var discounted = DiscountModes.Apply(match.Price, match.DiscountCascade, match.DiscountMode) * factor;
                var price = PriceRoundingModes.Apply(discounted, start.RoundingMode);
                return new ResolvedPriceDto(
                    ProductId: productId,
                    PriceListId: start.Id,
                    Currency: start.Currency,
                    Quantity: quantity,
                    Date: date,
                    BasePrice: match.Price,
                    DiscountCascade: match.DiscountCascade,
                    DiscountMode: match.DiscountMode,
                    Price: price);
            }

            factor *= 1m + ((current.PriceAdjustmentPercent ?? 0m) / 100m);
            current = current.ParentPriceListId is { } parent
                ? await priceLists.GetByIdAsync(parent, cancellationToken).ConfigureAwait(false)
                : null;
        }

        return NoPrice(productId, start.Id, start.Currency, quantity, date);
    }

    private async Task<PriceList?> FindStartingListAsync(Guid? contactId, DateOnly date, CancellationToken cancellationToken)
    {
        if (contactId is { } contact
            && await contacts.GetPriceListIdAsync(contact, cancellationToken).ConfigureAwait(false) is { } assigned
            && await priceLists.GetByIdAsync(assigned, cancellationToken).ConfigureAwait(false) is { } assignedList
            && assignedList.AppliesOn(date))
        {
            return assignedList;
        }

        var defaults = await executor.ToListAsync(priceLists.Query().Where(l => l.IsDefault && l.IsActive), cancellationToken).ConfigureAwait(false);
        return defaults.Where(l => l.AppliesOn(date)).OrderByDescending(l => l.Priority).ThenBy(l => l.Name, StringComparer.Ordinal).FirstOrDefault();
    }
}
