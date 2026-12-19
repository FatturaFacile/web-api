// <copyright file="SignedDocumentFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The formats of signed document the validator reads.</summary>
public static class SignedDocumentFormats
{
    /// <summary>A PDF with embedded signatures (PAdES).</summary>
    public const string Pades = "pades";

    /// <summary>A CMS signed message: p7m, p7s or p7 (CAdES).</summary>
    public const string Cades = "cades";

    /// <summary>An XML document with enveloped signatures (XAdES).</summary>
    public const string Xades = "xades";

    /// <summary>Gets the file extensions the validator accepts.</summary>
    public static IReadOnlyList<string> Extensions { get; } = [".pdf", ".p7m", ".p7s", ".p7", ".xml"];

    /// <summary>Finds the format of a file from its extension.</summary>
    /// <param name="fileName">The name of the file.</param>
    /// <returns>The format, or <see langword="null"/> when the extension is not accepted.</returns>
    public static string? FromFileName(string? fileName)
    {
        return Path.GetExtension(fileName)?.ToLowerInvariant() switch
        {
            ".pdf" => Pades,
            ".p7m" or ".p7s" or ".p7" => Cades,
            ".xml" => Xades,
            _ => null,
        };
    }
}
