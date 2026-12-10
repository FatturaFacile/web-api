// <copyright file="BarcodeFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Barcodes;

/// <summary>
/// The image formats a barcode can be rendered in.
/// </summary>
public static class BarcodeFormats
{
    /// <summary>
    /// Scalable vector graphics.
    /// </summary>
    public const string Svg = "svg";

    /// <summary>
    /// Portable network graphics.
    /// </summary>
    public const string Png = "png";

    /// <summary>
    /// Gets the supported formats.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Svg, Png];
}
