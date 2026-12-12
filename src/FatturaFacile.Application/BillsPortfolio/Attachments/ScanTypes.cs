// <copyright file="ScanTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Attachments;

/// <summary>The accepted kinds of scan, by extension.</summary>
public static class ScanTypes
{
    /// <summary>Gets the MIME type of a file name.</summary>
    /// <param name="fileName">The file name.</param>
    /// <returns>The MIME type, or <see langword="null"/> when the extension is not accepted.</returns>
    public static string? MimeTypeOf(string? fileName) => Extension(fileName) switch
    {
        ".pdf" => "application/pdf",
        ".png" => "image/png",
        ".jpg" or ".jpeg" => "image/jpeg",
        _ => null,
    };

    /// <summary>Gets the lowercase extension of a file name, with the dot.</summary>
    /// <param name="fileName">The file name.</param>
    /// <returns>The extension, empty when there is none.</returns>
#pragma warning disable CA1308 // Extensions are compared and stored lowercase.
    public static string Extension(string? fileName) => Path.GetExtension(fileName ?? string.Empty).ToLowerInvariant();
#pragma warning restore CA1308
}
