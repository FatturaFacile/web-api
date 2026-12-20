// <copyright file="PrintPrimitiveKind.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The drawing primitives every output format understands.</summary>
public enum PrintPrimitiveKind
{
    /// <summary>A line of text.</summary>
    Text = 0,

    /// <summary>A horizontal rule.</summary>
    Line = 1,

    /// <summary>A rectangle frame.</summary>
    Box = 2,

    /// <summary>A barcode or a QR code.</summary>
    Barcode = 3,

    /// <summary>A picture of the letterhead; the text is the data path of the picture (Brand.Logo).</summary>
    Image = 4,

    /// <summary>A rectangle filled in black.</summary>
    FilledBox = 5,

    /// <summary>A rectangle filled in white, painted over what is under it.</summary>
    WhiteBox = 6,

    /// <summary>The scissors glyph of a perforation line; the box is the area of the glyph and the text is "up" for scissors pointing up, otherwise they point right.</summary>
    Scissors = 7,
}
