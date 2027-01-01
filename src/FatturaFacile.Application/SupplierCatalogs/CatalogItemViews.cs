// <copyright file="CatalogItemViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierCatalogs;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Maps articles to their view.</summary>
public static class CatalogItemViews
{
    /// <summary>Runs the map operation.</summary>
    /// <param name="i">The i.</param>
    /// <param name="supplierName">The supplier name.</param>
    /// <returns>The result of the map operation.</returns>
    public static CatalogItemDto Map(ExternalCatalogItem i, string? supplierName)
    {
        ArgumentNullException.ThrowIfNull(i);
        return new CatalogItemDto(
            i.Id,
            i.SupplierId,
            supplierName,
            i.SupplierSku,
            i.ManufacturerCode,
            i.ManufacturerName,
            i.EanGtin,
            i.EtimClassCode,
            i.MerchandiseGroupCode,
            i.ShortDescription,
            i.UnitOfMeasure,
            i.PriceUnitMultiplier,
            i.ListPrice,
            CatalogMath.Round(CatalogMath.UnitList(i.ListPrice, i.PriceUnitMultiplier)),
            i.NetPrice,
            i.Currency,
            [i.Discount1, i.Discount2, i.Discount3],
            i.DiscountFamilyCode,
            i.Moq,
            i.OrderMultiple,
            i.LeadTimeDays,
            i.AvailabilityStatus,
            i.PromotedProductId,
            i.PromotedProductId is not null,
            i.ValidUntil,
            i.LastImportedAt);
    }
}
