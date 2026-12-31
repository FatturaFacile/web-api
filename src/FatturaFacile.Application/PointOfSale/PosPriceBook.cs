// <copyright file="PosPriceBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>
/// Prices a product the way the offline catalog of a till does: the quantity break of the price list (parent lists included), else
/// of the default list, else the sale price of the product.
/// </summary>
/// <param name="priceLists">The price lists.</param>
/// <param name="items">The price list items.</param>
public sealed class PosPriceBook(IRepository<PriceList> priceLists, IRepository<PriceListItem> items)
{
    /// <summary>Loads the prices that apply to a cart.</summary>
    /// <param name="priceListId">The price list of the cart, if any.</param>
    /// <param name="productIds">The products of the cart.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A function giving the price of a product for a quantity.</returns>
    public async Task<Func<CatalogProduct, decimal, decimal>> LoadAsync(Guid? priceListId, IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken)
    {
        var all = (await priceLists.ListAsync(l => l.IsActive, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        var listIds = all.Keys.ToArray();
        var rows = (await items.ListAsync(i => listIds.Contains(i.PriceListId) && productIds.Contains(i.ProductId), cancellationToken).ConfigureAwait(false))
            .ToLookup(i => i.PriceListId);
        var chosen = priceListId is { } id && all.TryGetValue(id, out var list) ? list : null;
        var fallback = all.Values.FirstOrDefault(l => l.IsDefault);
        var prices = new[] { chosen, fallback }
            .Where(l => l is not null)
            .Select(l => PosCatalogBuilder.Merge(l!, all, rows).Items)
            .ToList();
        return (product, quantity) => prices
            .Select(p => p.Where(r => r.ProductId == product.Id && r.MinQuantity <= quantity).OrderByDescending(r => r.MinQuantity).FirstOrDefault())
            .FirstOrDefault(r => r is not null)?.Price ?? product.SalePrice;
    }
}
