// <copyright file="ExternalCatalogItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierCatalogs;

/// <summary>An article of a supplier price list.</summary>
public sealed class ExternalCatalogItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier id.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the import id.</summary>
    public Guid? ImportId { get; set; }

    /// <summary>Gets or sets the supplier sku.</summary>
    public string SupplierSku { get; set; } = string.Empty;

    /// <summary>Gets or sets the manufacturer code.</summary>
    public string? ManufacturerCode { get; set; }

    /// <summary>Gets or sets the manufacturer key.</summary>
    public string? ManufacturerKey { get; set; }

    /// <summary>Gets or sets the manufacturer name.</summary>
    public string? ManufacturerName { get; set; }

    /// <summary>Gets or sets the ean gtin.</summary>
    public string? EanGtin { get; set; }

    /// <summary>Gets or sets the etim class code.</summary>
    public string? EtimClassCode { get; set; }

    /// <summary>Gets or sets the etim version.</summary>
    public string? EtimVersion { get; set; }

    /// <summary>Gets or sets the etim features.</summary>
    public string? EtimFeatures { get; set; }

    /// <summary>Gets or sets the merchandise group code.</summary>
    public string? MerchandiseGroupCode { get; set; }

    /// <summary>Gets or sets the short description.</summary>
    public string? ShortDescription { get; set; }

    /// <summary>Gets or sets the long description.</summary>
    public string? LongDescription { get; set; }

    /// <summary>Gets or sets the unit of measure.</summary>
    public string UnitOfMeasure { get; set; } = "PCE";

    /// <summary>Gets or sets the price unit multiplier.</summary>
    public int PriceUnitMultiplier { get; set; } = 1;

    /// <summary>Gets or sets the list price.</summary>
    public decimal ListPrice { get; set; }

    /// <summary>Gets or sets the net price.</summary>
    public decimal NetPrice { get; set; }

    /// <summary>Gets or sets a value indicating whether is net price.</summary>
    public bool IsNetPrice { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the vat rate.</summary>
    public decimal? VatRate { get; set; }

    /// <summary>Gets or sets the discount1.</summary>
    public decimal Discount1 { get; set; }

    /// <summary>Gets or sets the discount2.</summary>
    public decimal Discount2 { get; set; }

    /// <summary>Gets or sets the discount3.</summary>
    public decimal Discount3 { get; set; }

    /// <summary>Gets or sets the discount family code.</summary>
    public string? DiscountFamilyCode { get; set; }

    /// <summary>Gets or sets the moq.</summary>
    public decimal Moq { get; set; } = 1m;

    /// <summary>Gets or sets the order multiple.</summary>
    public decimal OrderMultiple { get; set; } = 1m;

    /// <summary>Gets or sets the lead time days.</summary>
    public int? LeadTimeDays { get; set; }

    /// <summary>Gets or sets the availability status.</summary>
    public string? AvailabilityStatus { get; set; }

    /// <summary>Gets or sets the stock quantity supplier.</summary>
    public decimal? StockQuantitySupplier { get; set; }

    /// <summary>Gets or sets the image urls.</summary>
    public string? ImageUrls { get; set; }

    /// <summary>Gets or sets the datasheet urls.</summary>
    public string? DatasheetUrls { get; set; }

    /// <summary>Gets or sets the valid from.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the valid until.</summary>
    public DateOnly? ValidUntil { get; set; }

    /// <summary>Gets or sets the last imported at.</summary>
    public DateTime? LastImportedAt { get; set; }

    /// <summary>Gets or sets the promoted product id.</summary>
    public Guid? PromotedProductId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
