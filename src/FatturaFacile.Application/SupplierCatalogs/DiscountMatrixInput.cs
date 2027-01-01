// <copyright file="DiscountMatrixInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The fields of a discount rule.</summary>
public sealed class DiscountMatrixInput
{
    /// <summary>Gets or sets the supplier id.</summary>
    public Guid? SupplierId { get; set; }

    /// <summary>Gets or sets the rule type.</summary>
    public string? RuleType { get; set; }

    /// <summary>Gets or sets the code.</summary>
    public string? Code { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the discount1.</summary>
    [JsonPropertyName("discount_1")]
    public decimal? Discount1 { get; set; }

    /// <summary>Gets or sets the discount2.</summary>
    [JsonPropertyName("discount_2")]
    public decimal? Discount2 { get; set; }

    /// <summary>Gets or sets the discount3.</summary>
    [JsonPropertyName("discount_3")]
    public decimal? Discount3 { get; set; }

    /// <summary>Gets or sets the net override price.</summary>
    public decimal? NetOverridePrice { get; set; }

    /// <summary>Gets or sets the multiplier override.</summary>
    public int? MultiplierOverride { get; set; }

    /// <summary>Gets or sets the valid from.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the valid until.</summary>
    public DateOnly? ValidUntil { get; set; }

    /// <summary>Gets or sets a value indicating whether is active.</summary>
    public bool? IsActive { get; set; }
}
