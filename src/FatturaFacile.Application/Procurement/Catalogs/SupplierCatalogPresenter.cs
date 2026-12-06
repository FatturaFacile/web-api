// <copyright file="SupplierCatalogPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Catalogs;

/// <summary>
/// Maps the catalogue entries and their prices to the response contracts.
/// </summary>
public static class SupplierCatalogPresenter
{
    /// <summary>
    /// Maps a catalogue entry with its prices.
    /// </summary>
    /// <param name="catalog">The entry.</param>
    /// <param name="prices">The prices of the entry.</param>
    /// <returns>The response record.</returns>
    public static SupplierCatalogDto Map(SupplierCatalog catalog, IEnumerable<SupplierPriceList> prices)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(prices);
        return new SupplierCatalogDto(
            catalog.Id,
            catalog.SupplierId,
            catalog.SupplierPartNumber,
            catalog.InternalSku,
            catalog.Name,
            catalog.Description,
            catalog.Uom,
            catalog.LeadTimeDays,
            ProcurementDecimal.Text(catalog.MinimumOrderQuantity, SupplierCatalog.QuantityScale),
            catalog.IsActive,
            [.. prices.Select(MapPrice)]);
    }

    /// <summary>
    /// Maps a price.
    /// </summary>
    /// <param name="price">The price.</param>
    /// <returns>The response record.</returns>
    public static SupplierPriceDto MapPrice(SupplierPriceList price)
    {
        ArgumentNullException.ThrowIfNull(price);
        return new SupplierPriceDto(
            price.Id,
            price.Currency,
            ProcurementDecimal.Text(price.MinQuantity, SupplierPriceList.Scale),
            ProcurementDecimal.Text(price.UnitPrice, SupplierPriceList.Scale),
            price.ValidFrom,
            price.ValidTo);
    }
}
