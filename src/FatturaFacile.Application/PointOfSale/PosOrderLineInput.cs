// <copyright file="PosOrderLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>One line of a cart.</summary>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="VariantId">The variant.</param>
/// <param name="LotOrSerialId">The lot or serial number picked.</param>
/// <param name="Description">The description, the product name when omitted.</param>
/// <param name="BarcodeScanned">The barcode scanned.</param>
/// <param name="UnitPriceNet">A price stated by the till; resolved from the price lists when omitted.</param>
/// <param name="DiscountPercent">The discount.</param>
/// <param name="VatRateId">The VAT code; the rate of the product when omitted.</param>
public sealed record PosOrderLineInput(
    Guid? ProductId,
    decimal? Quantity,
    Guid? VariantId = null,
    Guid? LotOrSerialId = null,
    string? Description = null,
    string? BarcodeScanned = null,
    decimal? UnitPriceNet = null,
    decimal? DiscountPercent = null,
    Guid? VatRateId = null)
{
    /// <summary>Gets the VAT rate of a retail ticket line (set by the server, never by the till API).</summary>
    [JsonIgnore]
    public decimal? TaxRateOverride { get; init; }
}
