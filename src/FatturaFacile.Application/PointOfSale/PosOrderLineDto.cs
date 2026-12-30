// <copyright file="PosOrderLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A line of an order as returned by the API.</summary>
public sealed record PosOrderLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the variant.</summary>
    public Guid? VariantId { get; init; }

    /// <summary>Gets the lot or serial number.</summary>
    public Guid? LotOrSerialId { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the barcode scanned.</summary>
    public string? BarcodeScanned { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the unit price without VAT.</summary>
    public decimal UnitPriceNet { get; init; }

    /// <summary>Gets the discount in percent.</summary>
    public decimal DiscountPercent { get; init; }

    /// <summary>Gets the VAT code.</summary>
    public Guid? VatRateId { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal VatRate { get; init; }

    /// <summary>Gets the amount without VAT.</summary>
    public decimal NetAmount { get; init; }

    /// <summary>Gets the promotion discount already taken off the net amount.</summary>
    public decimal PromotionDiscount { get; init; }

    /// <summary>Gets the VAT amount.</summary>
    public decimal VatAmount { get; init; }

    /// <summary>Gets the amount with VAT.</summary>
    public decimal LineTotalGross { get; init; }
}
