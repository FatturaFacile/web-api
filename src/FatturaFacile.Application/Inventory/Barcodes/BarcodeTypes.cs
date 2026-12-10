// <copyright file="BarcodeTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Barcodes;

/// <summary>
/// The wire names of the <see cref="BarcodeType"/> values ("ean13", "ean8", "code128", "code39", "qrcode").
/// </summary>
public static class BarcodeTypes
{
    /// <summary>
    /// Gets the wire name of every type, in declaration order.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = ["ean13", "ean8", "code128", "code39", "qrcode"];

    /// <summary>
    /// Parses a wire name (case-insensitive, surrounding blanks ignored).
    /// </summary>
    /// <param name="value">The wire name.</param>
    /// <param name="type">The type, when the name is known.</param>
    /// <returns>Whether the name is known.</returns>
    public static bool TryParse(string? value, out BarcodeType type)
    {
        switch (value?.Trim().ToLowerInvariant())
        {
            case "ean13":
                type = BarcodeType.Ean13;
                return true;
            case "ean8":
                type = BarcodeType.Ean8;
                return true;
            case "code128":
                type = BarcodeType.Code128;
                return true;
            case "code39":
                type = BarcodeType.Code39;
                return true;
            case "qrcode":
                type = BarcodeType.QrCode;
                return true;
            default:
                type = default;
                return false;
        }
    }

    /// <summary>
    /// Parses a wire name.
    /// </summary>
    /// <param name="value">The wire name.</param>
    /// <returns>The type.</returns>
    /// <exception cref="BarcodeGenerationException">The name is not a supported type.</exception>
    public static BarcodeType Parse(string? value) =>
        TryParse(value, out var type) ? type : throw BarcodeGenerationException.Because(BarcodeFailure.UnsupportedType, value);

    /// <summary>
    /// Gets the wire name of a type.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>The wire name.</returns>
    public static string NameOf(BarcodeType type) => All[(int)type];

    /// <summary>
    /// Whether the symbology is a two-dimensional matrix instead of a row of bars.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> for QR Code.</returns>
    public static bool IsMatrix(BarcodeType type) => type == BarcodeType.QrCode;
}
