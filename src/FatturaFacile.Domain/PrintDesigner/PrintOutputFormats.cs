// <copyright file="PrintOutputFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>The output formats of the render engine: a PDF document, a ZPL label and an ESC/POS receipt.</summary>
public static class PrintOutputFormats
{
    /// <summary>A PDF document.</summary>
    public const string Pdf = "pdf";

    /// <summary>A ZPL II label for Zebra printers.</summary>
    public const string Zpl = "zpl";

    /// <summary>An ESC/POS byte stream for thermal receipt printers.</summary>
    public const string EscPos = "escpos";

    /// <summary>Gets every format.</summary>
    public static IReadOnlyList<string> All { get; } = [Pdf, Zpl, EscPos];

    /// <summary>Gets the media type of a format.</summary>
    /// <param name="format">The format.</param>
    /// <returns>The media type.</returns>
    public static string MimeType(string format) => format switch
    {
        Pdf => "application/pdf",
        Zpl => "application/x-zpl",
        _ => "application/octet-stream",
    };

    /// <summary>Gets the file extension of a format.</summary>
    /// <param name="format">The format.</param>
    /// <returns>The extension, without the dot.</returns>
    public static string Extension(string format) => format switch
    {
        Pdf => "pdf",
        Zpl => "zpl",
        _ => "bin",
    };

    /// <summary>Gets a value indicating whether the content of a format is binary and travels base 64 encoded.</summary>
    /// <param name="format">The format.</param>
    /// <returns><see langword="true"/> for PDF and ESC/POS.</returns>
    public static bool IsBinary(string format) => !string.Equals(format, Zpl, StringComparison.Ordinal);
}
