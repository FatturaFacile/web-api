// <copyright file="CatalogPromoter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierCatalogs;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Turns an article into a product, reusing one with the same barcode or part number.</summary>
/// <param name="items">The articles.</param>
/// <param name="products">The products.</param>
/// <param name="mappings">The ETIM to category mappings.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CatalogPromoter(
    IRepository<ExternalCatalogItem> items,
    IRepository<CatalogProduct> products,
    IRepository<EtimCategoryMapping> mappings,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork)
{
    private const decimal DefaultMarkup = 30m;

    /// <summary>Runs the promote async operation.</summary>
    /// <param name="item">The item.</param>
    /// <param name="markupPercent">The markup percent.</param>
    /// <param name="salePrice">The sale price.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the promote async operation.</returns>
    public Task<CatalogPromotionDto> PromoteAsync(ExternalCatalogItem item, decimal? markupPercent, decimal? salePrice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return PromoteCoreAsync(item, markupPercent, salePrice, cancellationToken);
    }

    private static CatalogPromotionDto Map(CatalogProduct p, bool created) =>
        new(p.Id, p.Sku, p.Name, p.Barcode, p.UnitMeasure, p.TaxRate, p.CostPrice, p.SalePrice, created);

    private async Task<CatalogProduct?> ExistingAsync(ExternalCatalogItem item, CancellationToken cancellationToken)
    {
        var variants = Gtin.Variants(item.EanGtin).ToList();
        if (variants.Count > 0)
        {
            var byBarcode = await products.ListAsync(p => p.Barcode != null && variants.Contains(p.Barcode), cancellationToken).ConfigureAwait(false);
            if (byBarcode.Count > 0)
            {
                return byBarcode[0];
            }
        }

        if (string.IsNullOrEmpty(item.ManufacturerCode))
        {
            return null;
        }

        var bySku = await products.ListAsync(p => p.Sku == item.ManufacturerCode, cancellationToken).ConfigureAwait(false);
        return bySku.Count > 0 ? bySku[0] : null;
    }

    private async Task<CatalogProduct> CreateAsync(ExternalCatalogItem item, decimal? markupPercent, decimal? salePrice, CancellationToken cancellationToken)
    {
        var sku = CatalogTextReader.Text(item.ManufacturerCode ?? item.SupplierSku, CatalogProduct.SkuMaxLength)!;
        if (await products.AnyAsync(p => p.Sku == sku, cancellationToken).ConfigureAwait(false))
        {
            sku = CatalogTextReader.Text(sku, CatalogProduct.SkuMaxLength - 9) + "-" + item.Id.ToString("N")[^8..].ToUpperInvariant();
        }

        var name = CatalogTextReader.Text(item.ShortDescription ?? item.ManufacturerCode ?? item.SupplierSku, CatalogProduct.NameMaxLength)!;
        var product = new CatalogProduct(sku, name);
        product.AssignTenant(tenants.TenantId);
        product.SetBarcode(item.EanGtin);
        product.Describe(item.LongDescription ?? item.ShortDescription, item.UnitOfMeasure);
        var cost = item.NetPrice;
        var sale = salePrice ?? Math.Round(cost * (1m + ((markupPercent ?? DefaultMarkup) / 100m)), 2, MidpointRounding.AwayFromZero);
        var tax = item.VatRate ?? (string.Equals(item.Currency, "CHF", StringComparison.Ordinal) ? 8.1m : 22m);
        product.SetPricing(cost, sale, tax);
        await products.AddAsync(product, cancellationToken).ConfigureAwait(false);
        return product;
    }

    private async Task<CatalogPromotionDto> PromoteCoreAsync(ExternalCatalogItem item, decimal? markupPercent, decimal? salePrice, CancellationToken cancellationToken)
    {
        if (item.PromotedProductId is { } linkedId
            && await products.GetByIdAsync(linkedId, cancellationToken).ConfigureAwait(false) is { } linked)
        {
            return Map(linked, created: false);
        }

        var product = await ExistingAsync(item, cancellationToken).ConfigureAwait(false);
        var created = product is null;
        var category = item.EtimClassCode is { } etim
            ? (await mappings.ListAsync(m => m.EtimClassCode == etim && m.IsActive, cancellationToken).ConfigureAwait(false)).Select(m => (Guid?)m.ProductCategoryId).FirstOrDefault()
            : null;
        if (product is null)
        {
            product = await CreateAsync(item, markupPercent, salePrice, cancellationToken).ConfigureAwait(false);
            product.Classify(category, brandId: null, unitOfMeasureId: null);
        }
        else if (product.CategoryId is null && category is not null)
        {
            product.Classify(category, product.BrandId, product.UnitOfMeasureId);
            products.Update(product);
        }

        item.PromotedProductId = product.Id;
        items.Update(item);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Map(product, created);
    }
}
