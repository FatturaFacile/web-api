// <copyright file="CatalogRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>One article read from a supplier file.</summary>
public sealed class CatalogRecord
{
    /// <summary>Gets or sets the sku.</summary>
    public string Sku { get; set; } = string.Empty;

    /// <summary>Gets or sets the manufacturer code.</summary>
    public string? ManufacturerCode { get; set; }

    /// <summary>Gets or sets the manufacturer name.</summary>
    public string? ManufacturerName { get; set; }

    /// <summary>Gets or sets the ean.</summary>
    public string? Ean { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the long description.</summary>
    public string? LongDescription { get; set; }

    /// <summary>Gets or sets the unit.</summary>
    public string? Unit { get; set; }

    /// <summary>Gets or sets the moq.</summary>
    public decimal? Moq { get; set; }

    /// <summary>Gets or sets the order multiple.</summary>
    public decimal? OrderMultiple { get; set; }

    /// <summary>Gets or sets the multiplier.</summary>
    public int Multiplier { get; set; } = 1;

    /// <summary>Gets or sets the list price.</summary>
    public decimal ListPrice { get; set; }

    /// <summary>Gets or sets a value indicating whether is net price.</summary>
    public bool IsNetPrice { get; set; }

    /// <summary>Gets or sets the discount family.</summary>
    public string? DiscountFamily { get; set; }

    /// <summary>Gets or sets the merchandise group.</summary>
    public string? MerchandiseGroup { get; set; }

    /// <summary>Gets or sets the etim class.</summary>
    public string? EtimClass { get; set; }

    /// <summary>Gets or sets the etim version.</summary>
    public string? EtimVersion { get; set; }

    /// <summary>Gets or sets the lead time days.</summary>
    public int? LeadTimeDays { get; set; }

    /// <summary>Gets or sets the availability.</summary>
    public string? Availability { get; set; }

    /// <summary>Gets or sets the vat rate.</summary>
    public decimal? VatRate { get; set; }

    /// <summary>Gets or sets the image url.</summary>
    public string? ImageUrl { get; set; }

    /// <summary>Gets or sets the datasheet url.</summary>
    public string? DatasheetUrl { get; set; }
}
