// <copyright file="LabelContentOptionsInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// The content options of a label as sent (or stored in a preset): every option is optional.
/// </summary>
/// <param name="ShowName">Whether the product name is printed.</param>
/// <param name="ShowSku">Whether the SKU is printed.</param>
/// <param name="ShowPrice">Whether the price is printed.</param>
/// <param name="PriceIncludesTax">Whether the printed price includes tax.</param>
/// <param name="ShowBarcode">Whether the barcode is printed.</param>
/// <param name="BarcodeType">The barcode type: "ean13", "code128" or "qrcode".</param>
/// <param name="FontSizePt">The base font size in points (4 to 48).</param>
public sealed record LabelContentOptionsInput(
    bool? ShowName = null,
    bool? ShowSku = null,
    bool? ShowPrice = null,
    bool? PriceIncludesTax = null,
    bool? ShowBarcode = null,
    string? BarcodeType = null,
    decimal? FontSizePt = null);
