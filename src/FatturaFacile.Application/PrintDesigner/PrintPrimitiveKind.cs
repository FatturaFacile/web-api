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
}
