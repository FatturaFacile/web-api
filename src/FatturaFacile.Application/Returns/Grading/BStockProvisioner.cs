// <copyright file="BStockProvisioner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Rmas;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// Converts a graded unit into a B-stock item (Laravel "ReturnGradingService::createRefurbishedBStock"): the outlet product of the
/// original ("SKU-BSTOCK-B" or "SKU-BSTOCK-C") is created or re-costed, a stock item for it is created when the original is stocked,
/// the refurbished item is recorded with its devalued cost and the goods enter the warehouse through the stock ledger. The caller saves
/// the rest of the changes.
/// </summary>
/// <param name="products">The products.</param>
/// <param name="stockItems">The stock items.</param>
/// <param name="items">The refurbished items.</param>
/// <param name="booker">The stock bookings of the returns.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BStockProvisioner(
    IRepository<CatalogProduct> products,
    IRepository<StockItem> stockItems,
    IRepository<RefurbishedItem> items,
    RmaStockBooker booker,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork)
{
    /// <summary>The type of document the stock movements of a refurbished item are booked for.</summary>
    public const string OriginType = "returns_refurbished_item";

    private const string Suffix = "-BSTOCK-";

    /// <summary>The room left for the SKU of the original product: the suffix "-BSTOCK-B" takes nine characters.</summary>
    private const int SuffixedSkuRoom = CatalogProduct.SkuMaxLength - 9;

    private const int UniqueSuffixLength = 6;

    /// <summary>
    /// Creates the refurbished item of a graded unit.
    /// </summary>
    /// <param name="request">The unit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The refurbished item, tracked for insertion.</returns>
    public Task<RefurbishedItem> CreateAsync(BStockRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CreateCoreAsync(request, cancellationToken);
    }

    private static decimal Round(decimal value, int digits) => Math.Round(value, digits, MidpointRounding.AwayFromZero);

    private static string Truncate(string value, int length) => value.Length <= length ? value : value[..length];

    private async Task<CatalogProduct> EnsureProductAsync(BStockRequest request, string tag, decimal suggested, CancellationToken cancellationToken)
    {
        var original = request.Original;
        var sku = Truncate(original.Sku, SuffixedSkuRoom) + Suffix + tag;
        var existing = (await products.ListAsync(p => p.Sku == sku, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null)
        {
            existing.SetPricing(request.RevaluedCost, existing.SalePrice, existing.TaxRate);
            products.Update(existing);
            return existing;
        }

        var created = new CatalogProduct(sku, Truncate(original.Name, CatalogProduct.NameMaxLength - " (B-Stock Grade X)".Length) + " (B-Stock Grade " + tag + ")");
        created.AssignTenant(tenants.TenantId);
        created.Describe(original.Description, original.UnitMeasure);
        created.SetPricing(request.RevaluedCost, suggested, original.TaxRate);
        created.SetTracking(original.TrackInventory);
        await products.AddAsync(created, cancellationToken).ConfigureAwait(false);
        return created;
    }

    private async Task EnsureStockItemAsync(CatalogProduct original, CatalogProduct bStock, decimal cost, CancellationToken cancellationToken)
    {
        if (!original.TrackInventory)
        {
            return;
        }

        var source = (await stockItems.ListAsync(i => i.ProductId == original.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (source is null || await stockItems.AnyAsync(i => i.ProductId == bStock.Id, cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        var item = new StockItem(source.CategoryId, bStock.Sku, bStock.Name);
        item.AssignTenant(tenants.TenantId);
        item.Describe(description: null, barcodeEan13: null, barcodeCustom: null, source.Uom, StockItem.TrackingNone);
        item.Link(source.CompanyId, bStock.Id);
        item.SetCostAndSize(cost, cost, weightKg: null, volumeM3: null);
        await stockItems.AddAsync(item, cancellationToken).ConfigureAwait(false);
    }

    private async Task<RefurbishedItem> CreateCoreAsync(BStockRequest request, CancellationToken cancellationToken)
    {
        var tag = string.Equals(request.Grade, ReturnGrades.GradeC, StringComparison.Ordinal) ? "C" : "B";
        var suggested = Round(request.SuggestedSalePrice ?? (request.Original.SalePrice * (1m - (request.DevaluationPercent / 100m))), 4);
        var product = await EnsureProductAsync(request, tag, suggested, cancellationToken).ConfigureAwait(false);
        await EnsureStockItemAsync(request.Original, product, request.RevaluedCost, cancellationToken).ConfigureAwait(false);

        var refurbishmentCost = Round(request.RefurbishmentCost ?? 0m, 4);
        var unique = Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture)[..UniqueSuffixLength].ToUpperInvariant();
        var sku = product.Sku + "-" + unique;
        var item = new RefurbishedItem(sku, request.Original.Id, request.Grade, request.Quantity);
        item.AssignTenant(tenants.TenantId);
        item.SetSources(product.Id, request.CustomerReturnId, request.RmaId);
        item.Describe(request.SerialNumber, request.LotNumber, request.Notes);
        item.SetCosts(request.OriginalCost, request.DevaluationPercent, refurbishmentCost, Round(request.RevaluedCost + refurbishmentCost, 4), suggested);
        item.SetWorkOrder(request.WorkOrderStatus ?? RefurbishedWorkOrderStatuses.Completed, request.WorkOrderStepsJson ?? GradingJson.DefaultSteps);
        await items.AddAsync(item, cancellationToken).ConfigureAwait(false);

        // The stock item of the B-stock product must be stored before the goods can enter the ledger.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var movementId = await booker.ReceiveForAsync(product.Id, request.Quantity, request.WarehouseId, new RmaStockOrigin(OriginType, item.Id), "B-Stock / Refurbished receipt " + sku, zone: null, cancellationToken).ConfigureAwait(false);
        item.Place(request.InspectionId, request.WarehouseId, movementId);
        items.Update(item);
        return item;
    }
}
