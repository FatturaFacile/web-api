// <copyright file="ComparisonLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>A material to compare.</summary>
public sealed class ComparisonLineInput
{
    /// <summary>Gets or sets the key.</summary>
    public string? Key { get; set; }

    /// <summary>Gets or sets the item id.</summary>
    public Guid? ItemId { get; set; }

    /// <summary>Gets or sets the ean gtin.</summary>
    public string? EanGtin { get; set; }

    /// <summary>Gets or sets the manufacturer code.</summary>
    public string? ManufacturerCode { get; set; }

    /// <summary>Gets or sets the manufacturer name.</summary>
    public string? ManufacturerName { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal? Quantity { get; set; }

    /// <summary>Gets or sets the max lead time days.</summary>
    public int? MaxLeadTimeDays { get; set; }
}
