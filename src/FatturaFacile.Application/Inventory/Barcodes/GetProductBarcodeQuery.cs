// <copyright file="GetProductBarcodeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Barcodes;

/// <summary>
/// Renders the barcode of a product as an image: it encodes the barcode of the product or, when it has none, its SKU.
/// </summary>
/// <param name="ProductId">The product.</param>
public sealed record GetProductBarcodeQuery(Guid ProductId) : IQuery<BarcodeImage>
{
    /// <summary>
    /// Gets the barcode type name ("ean13", "ean8", "code128", "code39" or "qrcode"); Code 128 when absent.
    /// </summary>
    public string? Type { get; init; }

    /// <summary>
    /// Gets the image format ("svg" or "png"); SVG when absent.
    /// </summary>
    public string? Format { get; init; }

    /// <summary>
    /// Gets the width of a module in pixels as sent (an integer from 1 to 10); 2 when absent.
    /// </summary>
    public string? Scale { get; init; }

    /// <summary>
    /// Gets the height in pixels as sent (an integer from 10 to 300); 40 when absent.
    /// </summary>
    public string? Height { get; init; }
}
