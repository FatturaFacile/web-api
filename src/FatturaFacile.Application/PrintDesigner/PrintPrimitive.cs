// <copyright file="PrintPrimitive.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>One drawing instruction of a page; the positions are millimetres from the top left corner of the sheet.</summary>
/// <param name="Kind">The kind of primitive.</param>
/// <param name="X">The left edge.</param>
/// <param name="Y">The top edge.</param>
/// <param name="Width">The width.</param>
/// <param name="Height">The height.</param>
/// <param name="Text">The text, or the value of a barcode.</param>
/// <param name="FontSizePt">The font size in points.</param>
/// <param name="Bold">Whether the text is bold.</param>
/// <param name="Align">The alignment of the text: left, center or right.</param>
/// <param name="Symbology">The barcode symbology: code128, ean13 or qr.</param>
public sealed record PrintPrimitive(
    PrintPrimitiveKind Kind,
    double X,
    double Y,
    double Width,
    double Height,
    string Text = "",
    double FontSizePt = 10d,
    bool Bold = false,
    string Align = "left",
    string? Symbology = null)
{
    /// <summary>Gets a value indicating whether the primitive is part of the drawing of the Swiss QR-bill payment part.</summary>
    public bool InPaymentPart { get; init; }
}
