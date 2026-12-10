// <copyright file="CatalogProduct.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// A catalogue product (table "products"): a simple product, the parent of a family of variants or one of its variants. A
/// variant is a product of its own (own SKU, barcode, price, stock) that points at its parent and carries the option
/// attributes (size, colour, ...) that tell it apart. The row is shared with the global catalogue when it has no tenant.
/// This is the part of the legacy "products" table the inventory API needs; the product catalogue slice extends it.
/// </summary>
/// <param name="sku">The stock keeping unit (at most 50 characters).</param>
/// <param name="name">The name (at most 255 characters).</param>
public sealed class CatalogProduct(string sku, string name) : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>
    /// The maximum length of a SKU.
    /// </summary>
    public const int SkuMaxLength = 50;

    /// <summary>
    /// The maximum length of a name.
    /// </summary>
    public const int NameMaxLength = 255;

    /// <summary>
    /// The maximum length of a barcode.
    /// </summary>
    public const int BarcodeMaxLength = 50;

    /// <summary>
    /// The maximum length of the unit of measure label.
    /// </summary>
    public const int UnitMeasureMaxLength = 20;

    /// <summary>
    /// The default unit of measure label.
    /// </summary>
    public const string DefaultUnitMeasure = "PZ";

    private readonly Dictionary<string, string> _optionAttributes = [with(StringComparer.Ordinal)];

    /// <summary>
    /// Gets the owning tenant, or <see langword="null"/> for a product of the global catalogue.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the stock keeping unit.
    /// </summary>
    public string Sku { get; private set; } = CatalogText.Required(sku, SkuMaxLength, nameof(sku));

    /// <summary>
    /// Gets the barcode (EAN, Code 128, ...), if any.
    /// </summary>
    public string? Barcode { get; private set; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; private set; } = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the unit of measure label.
    /// </summary>
    public string UnitMeasure { get; private set; } = DefaultUnitMeasure;

    /// <summary>
    /// Gets the cost price.
    /// </summary>
    public decimal CostPrice { get; private set; }

    /// <summary>
    /// Gets the sale price, net of tax.
    /// </summary>
    public decimal SalePrice { get; private set; }

    /// <summary>
    /// Gets the tax rate in percent.
    /// </summary>
    public decimal TaxRate { get; private set; } = 22m;

    /// <summary>
    /// Gets a value indicating whether the stock of the product is tracked.
    /// </summary>
    public bool TrackInventory { get; private set; } = true;

    /// <summary>
    /// Gets a value indicating whether the product can be used.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the product category.
    /// </summary>
    public Guid? CategoryId { get; private set; }

    /// <summary>
    /// Gets the product brand.
    /// </summary>
    public Guid? BrandId { get; private set; }

    /// <summary>
    /// Gets the unit of measure master record.
    /// </summary>
    public Guid? UnitOfMeasureId { get; private set; }

    /// <summary>
    /// Gets the parent product of a variant.
    /// </summary>
    public Guid? ParentId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the product is a variant of a parent product.
    /// </summary>
    public bool IsVariant { get; private set; }

    /// <summary>
    /// Gets the option attributes of a variant (size, colour, ...), without the lifecycle flag.
    /// </summary>
    public IReadOnlyDictionary<string, string> OptionAttributes => _optionAttributes;

    /// <summary>
    /// Gets a value indicating whether the product is switched off when its stock reaches zero.
    /// </summary>
    public bool DiscontinueOnZeroStock { get; private set; }

    /// <summary>
    /// Gets the minimum stock level, if any.
    /// </summary>
    public decimal? MinStock { get; private set; }

    /// <summary>
    /// Creates a variant of a parent: it inherits the catalogue data of the parent and gets its own identity and attributes.
    /// </summary>
    /// <param name="parent">The parent product.</param>
    /// <param name="sku">The SKU of the variant.</param>
    /// <param name="name">The name of the variant.</param>
    /// <param name="salePrice">The sale price of the variant.</param>
    /// <param name="attributes">The option attributes.</param>
    /// <param name="discontinueOnZeroStock">Whether the variant is switched off when its stock reaches zero.</param>
    /// <returns>The new variant.</returns>
    public static CatalogProduct CreateVariant(CatalogProduct parent, string sku, string name, decimal salePrice, IReadOnlyDictionary<string, string> attributes, bool discontinueOnZeroStock)
    {
        ArgumentNullException.ThrowIfNull(parent);
        ArgumentNullException.ThrowIfNull(attributes);
        var variant = new CatalogProduct(sku, name)
        {
            Description = parent.Description,
            UnitMeasure = parent.UnitMeasure,
            CostPrice = parent.CostPrice,
            SalePrice = salePrice,
            TaxRate = parent.TaxRate,
            TrackInventory = parent.TrackInventory,
            CategoryId = parent.CategoryId,
            BrandId = parent.BrandId,
            UnitOfMeasureId = parent.UnitOfMeasureId,
            ParentId = parent.Id,
            IsVariant = true,
            MinStock = parent.MinStock,
            DiscontinueOnZeroStock = discontinueOnZeroStock,
        };
        variant.SetVariantAttributes(attributes, discontinueOnZeroStock);
        return variant;
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the descriptive data.
    /// </summary>
    /// <param name="description">The description.</param>
    /// <param name="unitMeasure">The unit of measure label.</param>
    public void Describe(string? description, string unitMeasure)
    {
        Description = description;
        UnitMeasure = CatalogText.Required(unitMeasure, UnitMeasureMaxLength, nameof(unitMeasure));
    }

    /// <summary>
    /// Sets the prices and the tax rate.
    /// </summary>
    /// <param name="costPrice">The cost price.</param>
    /// <param name="salePrice">The sale price, net of tax.</param>
    /// <param name="taxRate">The tax rate in percent.</param>
    public void SetPricing(decimal costPrice, decimal salePrice, decimal taxRate)
    {
        CostPrice = costPrice;
        SalePrice = salePrice;
        TaxRate = taxRate;
    }

    /// <summary>
    /// Sets whether the stock of the product is tracked.
    /// </summary>
    /// <param name="trackInventory">Whether the stock is tracked.</param>
    public void SetTracking(bool trackInventory) => TrackInventory = trackInventory;

    /// <summary>
    /// Sets the classification of the product.
    /// </summary>
    /// <param name="categoryId">The category.</param>
    /// <param name="brandId">The brand.</param>
    /// <param name="unitOfMeasureId">The unit of measure master record.</param>
    public void Classify(Guid? categoryId, Guid? brandId, Guid? unitOfMeasureId)
    {
        CategoryId = categoryId;
        BrandId = brandId;
        UnitOfMeasureId = unitOfMeasureId;
    }

    /// <summary>
    /// Renames the product.
    /// </summary>
    /// <param name="name">The new name.</param>
    public void Rename(string name) => Name = CatalogText.Required(name, NameMaxLength, nameof(name));

    /// <summary>
    /// Changes the SKU.
    /// </summary>
    /// <param name="sku">The new SKU.</param>
    public void ChangeSku(string sku) => Sku = CatalogText.Required(sku, SkuMaxLength, nameof(sku));

    /// <summary>
    /// Sets the barcode.
    /// </summary>
    /// <param name="barcode">The barcode, or <see langword="null"/> to clear it.</param>
    public void SetBarcode(string? barcode) => Barcode = CatalogText.Optional(barcode, BarcodeMaxLength, nameof(barcode));

    /// <summary>
    /// Sets the sale price.
    /// </summary>
    /// <param name="salePrice">The sale price, net of tax.</param>
    public void SetSalePrice(decimal salePrice) => SalePrice = salePrice;

    /// <summary>
    /// Sets the minimum stock level.
    /// </summary>
    /// <param name="minStock">The minimum stock, or <see langword="null"/> for none.</param>
    public void SetMinStock(decimal? minStock) => MinStock = minStock;

    /// <summary>
    /// Sets whether the product can be used.
    /// </summary>
    /// <param name="isActive">Whether the product is active.</param>
    public void SetActive(bool isActive) => IsActive = isActive;

    /// <summary>
    /// Replaces the option attributes and the lifecycle flag of a variant.
    /// </summary>
    /// <param name="attributes">The option attributes.</param>
    /// <param name="discontinueOnZeroStock">Whether the variant is switched off when its stock reaches zero.</param>
    public void SetVariantAttributes(IReadOnlyDictionary<string, string> attributes, bool discontinueOnZeroStock)
    {
        ArgumentNullException.ThrowIfNull(attributes);
        KeyValuePair<string, string>[] copy = [.. attributes];
        _optionAttributes.Clear();
        foreach (var (attribute, value) in copy)
        {
            _optionAttributes[attribute] = value;
        }

        DiscontinueOnZeroStock = discontinueOnZeroStock;
    }
}
