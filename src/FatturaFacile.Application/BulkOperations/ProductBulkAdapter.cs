// <copyright file="ProductBulkAdapter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Catalog products.</summary>
/// <param name="repository">The products.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The tenant.</param>
public sealed class ProductBulkAdapter(IRepository<CatalogProduct> repository, IQueryExecutor executor, ITenantProvider tenant)
    : BulkRecordAdapter<CatalogProduct>(repository, executor, tenant)
{
    /// <inheritdoc/>
    public override IReadOnlyList<string> Entities { get; } = ["products"];

    /// <inheritdoc/>
    public override IReadOnlyList<string> ReferenceSuffixes { get; } = ["ProductId", "ItemId", "ParentId"];

    /// <inheritdoc/>
    protected override Dictionary<string, string?> Read(CatalogProduct record)
    {
        ArgumentNullException.ThrowIfNull(record);
        return new(StringComparer.Ordinal)
        {
            ["sku"] = record.Sku,
            ["barcode"] = record.Barcode,
            ["name"] = record.Name,
            ["description"] = record.Description,
            ["unit_measure"] = record.UnitMeasure,
            ["cost_price"] = Format(record.CostPrice),
            ["sale_price"] = Format(record.SalePrice),
            ["tax_rate"] = Format(record.TaxRate),
            ["track_inventory"] = Format(record.TrackInventory),
            ["is_active"] = Format(record.IsActive),
            ["min_stock"] = Format(record.MinStock),
            ["category_id"] = record.CategoryId?.ToString("D"),
        };
    }

    /// <inheritdoc/>
    protected override Task<CatalogProduct> NewAsync(string entity, IReadOnlyDictionary<string, string?> values, CancellationToken cancellationToken) =>
        Task.FromResult(new CatalogProduct(Text(values, "sku")!, Text(values, "name")!));

    /// <inheritdoc/>
    protected override Task ApplyAsync(CatalogProduct record, IReadOnlyDictionary<string, string?> values, IReadOnlySet<string> changed, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        if (Touches(changed, "sku"))
        {
            record.ChangeSku(Text(values, "sku")!);
        }

        if (Touches(changed, "name"))
        {
            record.Rename(Text(values, "name")!);
        }

        if (Touches(changed, "barcode"))
        {
            record.SetBarcode(Text(values, "barcode"));
        }

        if (Touches(changed, "description", "unit_measure"))
        {
            record.Describe(Text(values, "description"), Text(values, "unit_measure") ?? CatalogProduct.DefaultUnitMeasure);
        }

        if (Touches(changed, "cost_price", "sale_price", "tax_rate"))
        {
            record.SetPricing(Number(values, "cost_price") ?? 0m, Number(values, "sale_price") ?? 0m, Number(values, "tax_rate") ?? record.TaxRate);
        }

        if (Touches(changed, "track_inventory"))
        {
            record.SetTracking(Flag(values, "track_inventory", record.TrackInventory));
        }

        if (Touches(changed, "is_active"))
        {
            record.SetActive(Flag(values, "is_active", record.IsActive));
        }

        if (Touches(changed, "min_stock"))
        {
            record.SetMinStock(Number(values, "min_stock"));
        }

        if (Touches(changed, "category_id"))
        {
            record.Classify(Id(values, "category_id"), record.BrandId, record.UnitOfMeasureId);
        }

        return Task.CompletedTask;
    }
}
