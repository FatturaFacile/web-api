// <copyright file="PrintFieldDataTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>The data types of a binding field: they decide how the render engine formats the value.</summary>
public static class PrintFieldDataTypes
{
    /// <summary>Text.</summary>
    public const string Text = "string";

    /// <summary>An amount of money.</summary>
    public const string Currency = "currency";

    /// <summary>A date.</summary>
    public const string Date = "date";

    /// <summary>A number.</summary>
    public const string Number = "number";

    /// <summary>A QR code.</summary>
    public const string QrCode = "qr_code";

    /// <summary>A barcode.</summary>
    public const string Barcode = "barcode";

    /// <summary>An image.</summary>
    public const string Image = "image";

    /// <summary>Rich text.</summary>
    public const string HtmlRichText = "html_rich_text";

    /// <summary>A yes or no.</summary>
    public const string Boolean = "boolean";
}
