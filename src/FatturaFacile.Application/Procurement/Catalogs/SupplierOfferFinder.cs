// <copyright file="SupplierOfferFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Finds the valid offers of every active catalogue entry of an internal SKU, cheapest first (Laravel
/// "SupplierPriceService::offersForSku"). The offers endpoint and the purchase suggestions share it.
/// </summary>
/// <param name="catalogs">The catalogue entries.</param>
/// <param name="prices">The price lists.</param>
public sealed class SupplierOfferFinder(IRepository<SupplierCatalog> catalogs, IRepository<SupplierPriceList> prices)
{
    /// <summary>
    /// Maps an offer to its response.
    /// </summary>
    /// <param name="offer">The offer.</param>
    /// <returns>The response.</returns>
    public static SupplierOfferDto ToDto(SupplierOffer offer)
    {
        ArgumentNullException.ThrowIfNull(offer);
        return new SupplierOfferDto(
            offer.SupplierId,
            offer.SupplierCatalogId,
            ProcurementDecimal.Text(offer.UnitPrice, SupplierPriceList.Scale),
            offer.Currency,
            offer.LeadTimeDays,
            ProcurementDecimal.Text(offer.MinQuantity, SupplierPriceList.Scale));
    }

    /// <summary>
    /// Finds the offers of an item for a quantity on a day.
    /// </summary>
    /// <param name="internalSku">The internal SKU.</param>
    /// <param name="quantity">The quantity to buy.</param>
    /// <param name="day">The day the price must be valid on.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The offers, cheapest first.</returns>
    public Task<IReadOnlyList<SupplierOffer>> FindAsync(string internalSku, decimal quantity, DateOnly day, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(internalSku);
        return FindCoreAsync(internalSku, quantity, day, cancellationToken);
    }

    private async Task<IReadOnlyList<SupplierOffer>> FindCoreAsync(string internalSku, decimal quantity, DateOnly day, CancellationToken cancellationToken)
    {
        var entries = await catalogs.ListAsync(c => c.InternalSku == internalSku && c.IsActive, cancellationToken).ConfigureAwait(false);
        var offers = new List<SupplierOffer>();
        foreach (var entry in entries)
        {
            var entryId = entry.Id;
            var candidates = await prices.ListAsync(p => p.SupplierCatalogId == entryId, cancellationToken).ConfigureAwait(false);
            if (SupplierPriceResolver.Resolve(candidates, quantity, day) is { } price)
            {
                offers.Add(new SupplierOffer(entry.SupplierId, entry.Id, price.UnitPrice, price.Currency, entry.LeadTimeDays, entry.MinimumOrderQuantity));
            }
        }

        return [.. offers.OrderBy(o => o.UnitPrice).ThenBy(o => o.SupplierCatalogId)];
    }
}
