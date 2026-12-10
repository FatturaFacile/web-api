// <copyright file="BarcodeType.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Barcodes;

/// <summary>
/// The barcode symbologies the API can render.
/// </summary>
public enum BarcodeType
{
    /// <summary>
    /// EAN-13 (the check digit is added when the value has twelve digits).
    /// </summary>
    Ean13 = 0,

    /// <summary>
    /// EAN-8 (the check digit is added when the value has seven digits).
    /// </summary>
    Ean8 = 1,

    /// <summary>
    /// Code 128 (printable ASCII).
    /// </summary>
    Code128 = 2,

    /// <summary>
    /// Code 39 (digits, upper case letters and a few symbols).
    /// </summary>
    Code39 = 3,

    /// <summary>
    /// QR Code (a matrix symbology).
    /// </summary>
    QrCode = 4,
}
