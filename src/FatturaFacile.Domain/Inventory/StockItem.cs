// <copyright file="StockItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A stock item (table "stock_items"): the inventory master record of something that is kept in a warehouse. It may be linked to
/// a catalogue product. This is the part of the legacy table the inventory slices need so far (identity, tracking, cost, size,
/// ABC class and the shelf-life picking rules); the stock item slice extends it.
/// </summary>
/// <param name="categoryId">The category.</param>
/// <param name="sku">The stock keeping unit (at most 100 characters, unique per tenant).</param>
/// <param name="name">The name (at most 255 characters).</param>
public sealed class StockItem(Guid categoryId, string sku, string name) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a SKU.
    /// </summary>
    public const int SkuMaxLength = 100;

    /// <summary>
    /// The maximum length of a name.
    /// </summary>
    public const int NameMaxLength = 255;

    /// <summary>
    /// The default unit of measure.
    /// </summary>
    public const string DefaultUom = "PCE";

    /// <summary>
    /// The tracking type of an item without lots and serial numbers.
    /// </summary>
    public const string TrackingNone = "none";

    /// <summary>
    /// The ABC classes.
    /// </summary>
    public static readonly IReadOnlyList<string> AbcClasses = ["A", "B", "C"];

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company the item belongs to, if scoped.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the category.
    /// </summary>
    public Guid CategoryId { get; } = categoryId;

    /// <summary>
    /// Gets the catalogue product the item is linked to, if any.
    /// </summary>
    public Guid? ProductId { get; private set; }

    /// <summary>
    /// Gets the stock keeping unit.
    /// </summary>
    public string Sku { get; } = sku;

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; } = name;

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the EAN-13 barcode, if any.
    /// </summary>
    public string? BarcodeEan13 { get; private set; }

    /// <summary>
    /// Gets the custom (internal) barcode, if any.
    /// </summary>
    public string? BarcodeCustom { get; private set; }

    /// <summary>
    /// Gets the unit of measure.
    /// </summary>
    public string Uom { get; private set; } = DefaultUom;

    /// <summary>
    /// Gets the tracking type: "none", "lot" or "serial".
    /// </summary>
    public string TrackingType { get; private set; } = TrackingNone;

    /// <summary>
    /// Gets the standard cost.
    /// </summary>
    public decimal StandardCost { get; private set; }

    /// <summary>
    /// Gets the current moving average cost.
    /// </summary>
    public decimal CurrentMovingAverageCost { get; private set; }

    /// <summary>
    /// Gets the weight of one unit in kilograms, if known.
    /// </summary>
    public decimal? WeightKg { get; private set; }

    /// <summary>
    /// Gets the volume of one unit in cubic metres, if known.
    /// </summary>
    public decimal? VolumeM3 { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the item is active.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the picking strategy of the item ("fifo", "lifo" or "fefo"), if it has its own.
    /// </summary>
    public string? PickingStrategy { get; private set; }

    /// <summary>
    /// Gets the shelf-life tracking mode ("none", "fifo", "fefo" or "fefo_strict"), if any.
    /// </summary>
    public string? ShelfLifeTrackingMode { get; private set; }

    /// <summary>
    /// Gets the shelf life in days that a lot must still have to be picked.
    /// </summary>
    public int MinRemainingShelfLifeDays { get; private set; }

    /// <summary>
    /// Gets the date the expiry is based on: "expiration_date" or "best_before_date".
    /// </summary>
    public string? ExpiryBasis { get; private set; }

    /// <summary>
    /// Gets the ABC class, if classified.
    /// </summary>
    public string? AbcClass { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the class was set by hand and is left alone by the classification runs.
    /// </summary>
    public bool AbcClassLocked { get; private set; }

    /// <summary>
    /// Gets the reason of the manual ABC class.
    /// </summary>
    public string? AbcOverrideReason { get; private set; }

    /// <summary>
    /// Gets when the ABC class was last set.
    /// </summary>
    public DateTime? AbcClassifiedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the item to a company and a catalogue product.
    /// </summary>
    /// <param name="companyId">The company.</param>
    /// <param name="productId">The catalogue product.</param>
    public void Link(Guid? companyId, Guid? productId)
    {
        CompanyId = companyId;
        ProductId = productId;
    }

    /// <summary>
    /// Sets the identification of the item.
    /// </summary>
    /// <param name="description">The description.</param>
    /// <param name="barcodeEan13">The EAN-13 barcode.</param>
    /// <param name="barcodeCustom">The custom barcode.</param>
    /// <param name="uom">The unit of measure.</param>
    /// <param name="trackingType">The tracking type.</param>
    public void Describe(string? description, string? barcodeEan13, string? barcodeCustom, string uom, string trackingType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(uom);
        ArgumentException.ThrowIfNullOrWhiteSpace(trackingType);
        Description = description;
        BarcodeEan13 = barcodeEan13;
        BarcodeCustom = barcodeCustom;
        Uom = uom;
        TrackingType = trackingType;
    }

    /// <summary>
    /// Sets the costs and the size of the item.
    /// </summary>
    /// <param name="standardCost">The standard cost.</param>
    /// <param name="movingAverageCost">The moving average cost.</param>
    /// <param name="weightKg">The weight in kilograms.</param>
    /// <param name="volumeM3">The volume in cubic metres.</param>
    public void SetCostAndSize(decimal standardCost, decimal movingAverageCost, decimal? weightKg, decimal? volumeM3)
    {
        StandardCost = standardCost;
        CurrentMovingAverageCost = movingAverageCost;
        WeightKg = weightKg;
        VolumeM3 = volumeM3;
    }

    /// <summary>
    /// Sets the shelf-life picking rules of the item.
    /// </summary>
    /// <param name="pickingStrategy">The picking strategy.</param>
    /// <param name="shelfLifeTrackingMode">The shelf-life tracking mode.</param>
    /// <param name="minRemainingShelfLifeDays">The shelf life a lot must still have.</param>
    /// <param name="expiryBasis">The date the expiry is based on.</param>
    public void SetPickingRules(string? pickingStrategy, string? shelfLifeTrackingMode, int minRemainingShelfLifeDays, string? expiryBasis)
    {
        PickingStrategy = pickingStrategy;
        ShelfLifeTrackingMode = shelfLifeTrackingMode;
        MinRemainingShelfLifeDays = minRemainingShelfLifeDays;
        ExpiryBasis = expiryBasis;
    }

    /// <summary>
    /// Activates or deactivates the item.
    /// </summary>
    /// <param name="isActive">Whether the item is active.</param>
    public void SetActive(bool isActive) => IsActive = isActive;

    /// <summary>
    /// Sets the ABC class from a classification run.
    /// </summary>
    /// <param name="abcClass">The class.</param>
    /// <param name="at">When it was classified.</param>
    public void Classify(string abcClass, DateTime at)
    {
        AbcClass = abcClass;
        AbcClassifiedAt = at;
    }

    /// <summary>
    /// Sets the ABC class by hand, or releases the manual class.
    /// </summary>
    /// <param name="abcClass">The class, or <see langword="null"/> to release the manual class.</param>
    /// <param name="reason">The reason of the manual class.</param>
    /// <param name="at">When it was set.</param>
    public void OverrideClass(string? abcClass, string reason, DateTime at)
    {
        if (abcClass is null)
        {
            AbcClassLocked = false;
            AbcOverrideReason = null;
            return;
        }

        AbcClass = abcClass;
        AbcClassLocked = true;
        AbcOverrideReason = reason;
        AbcClassifiedAt = at;
    }
}
