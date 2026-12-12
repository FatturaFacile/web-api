// <copyright file="ProductStockItemResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Purchases.GoodsReceipts;

/// <summary>The stock item a catalogue product moves stock through (Laravel "ProductStockItemResolver").</summary>
/// <param name="stockItems">The stock items.</param>
/// <param name="categories">The stock categories.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ProductStockItemResolver(
    IRepository<StockItem> stockItems,
    IRepository<StockItemCategory> categories,
    IUnitOfWork unitOfWork)
{
    private const string DefaultCategoryCode = "GENERAL";
    private const int SkuStemLength = 90;
    private const int SkuSuffixLength = 8;
    private const int EanLength = 13;

    /// <summary>Gets the stock item of a product, adopting the one with its SKU or creating it when missing.</summary>
    /// <param name="product">The product.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock item.</returns>
    public Task<StockItem> ResolveAsync(CatalogProduct product, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(product);
        return ResolveCoreAsync(product, cancellationToken);
    }

    private static bool IsEan(string barcode) => barcode.Length == EanLength && barcode.All(char.IsAsciiDigit);

    private async Task<StockItem> ResolveCoreAsync(CatalogProduct product, CancellationToken cancellationToken)
    {
        var productId = product.Id;
        var linked = await stockItems.ListAsync(i => i.ProductId == productId, cancellationToken).ConfigureAwait(false);
        if (linked.Count > 0)
        {
            return linked.OrderBy(i => i.CreatedAt).ThenBy(i => i.Id).First();
        }

        var sku = product.Sku;
        var sameSku = await stockItems.ListAsync(i => i.Sku == sku, cancellationToken).ConfigureAwait(false);
        if (sameSku.Count > 0 && sameSku[0].ProductId is null)
        {
            sameSku[0].Link(sameSku[0].CompanyId, productId);
            stockItems.Update(sameSku[0]);
            return sameSku[0];
        }

        if (sameSku.Count > 0)
        {
            sku = sku[..Math.Min(sku.Length, SkuStemLength)] + "-" + productId.ToString("N")[^SkuSuffixLength..];
        }

        var category = await CategoryAsync(cancellationToken).ConfigureAwait(false);
        var item = new StockItem(category.Id, sku, product.Name);
        var barcode = product.Barcode;
        item.Describe(
            product.Description,
            barcode is not null && IsEan(barcode) ? barcode : null,
            barcode is not null && !IsEan(barcode) ? barcode : null,
            product.UnitMeasure,
            StockItem.TrackingNone);
        item.Link(companyId: null, productId);
        item.SetCostAndSize(product.CostPrice, product.CostPrice, weightKg: null, volumeM3: null);
        await stockItems.AddAsync(item, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return item;
    }

    private async Task<StockItemCategory> CategoryAsync(CancellationToken cancellationToken)
    {
        var found = await categories.ListAsync(c => c.Code == DefaultCategoryCode, cancellationToken).ConfigureAwait(false);
        if (found.Count > 0)
        {
            return found[0];
        }

        var category = new StockItemCategory(DefaultCategoryCode, "General");
        await categories.AddAsync(category, cancellationToken).ConfigureAwait(false);
        return category;
    }
}
