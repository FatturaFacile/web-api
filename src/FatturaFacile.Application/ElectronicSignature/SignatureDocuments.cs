// <copyright file="SignatureDocuments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Helpers on the documents of the envelopes: format, extension, hash and verification code.</summary>
public static class SignatureDocuments
{
    /// <summary>The format of a PDF document.</summary>
    public const string Pades = "pades";

    /// <summary>The format of an XML document.</summary>
    public const string Xades = "xades";

    /// <summary>The format of any other document.</summary>
    public const string Cades = "cades";

    private const string CodeAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int CodeLength = 20;
    private const int CodeGroup = 5;

    /// <summary>Tells how a file is signed: PDF as PAdES, XML as XAdES, anything else as CAdES.</summary>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="content">The content of the file.</param>
    /// <returns>The format.</returns>
    public static string FormatOf(string fileName, ReadOnlySpan<byte> content)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        if (content.StartsWith("%PDF-"u8))
        {
            return Pades;
        }

        var head = Encoding.UTF8.GetString(content[..Math.Min(content.Length, 200)]).TrimStart();
        return head.StartsWith("<?xml", StringComparison.Ordinal) || fileName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) ? Xades : Cades;
    }

    /// <summary>Gets the extension of the signed document of a format.</summary>
    /// <param name="format">The format.</param>
    /// <returns>The extension without the dot.</returns>
    public static string Extension(string format) => format switch
    {
        Cades => "p7m",
        Xades => "xml",
        _ => "pdf",
    };

    /// <summary>Gets the extension of the original document of a format.</summary>
    /// <param name="format">The format.</param>
    /// <returns>The extension without the dot.</returns>
    public static string OriginalExtension(string format) => format switch
    {
        Cades => "bin",
        Xades => "xml",
        _ => "pdf",
    };

    /// <summary>Gets the media type of a document of a format.</summary>
    /// <param name="format">The format.</param>
    /// <returns>The media type.</returns>
    public static string ContentType(string format) => string.Equals(format, Pades, StringComparison.Ordinal) ? "application/pdf" : "application/octet-stream";

    /// <summary>Computes the SHA-256 of a document.</summary>
    /// <param name="content">The content.</param>
    /// <returns>The lowercase hexadecimal hash.</returns>
    public static string Sha256(ReadOnlySpan<byte> content) => Convert.ToHexStringLower(SHA256.HashData(content));

    /// <summary>Creates a verification code: 20 characters in four groups (XXXXX-XXXXX-XXXXX-XXXXX).</summary>
    /// <returns>The code.</returns>
    public static string NewVerificationCode()
    {
        var characters = new char[CodeLength + (CodeLength / CodeGroup) - 1];
        var position = 0;
        for (var index = 0; index < CodeLength; index++)
        {
            if (index > 0 && index % CodeGroup == 0)
            {
                characters[position++] = '-';
            }

            characters[position++] = CodeAlphabet[RandomNumberGenerator.GetInt32(CodeAlphabet.Length)];
        }

        return new string(characters);
    }

    /// <summary>Brings a verification code typed by a person to its canonical form.</summary>
    /// <param name="code">The code as typed, with any separators.</param>
    /// <returns>The canonical code, or <see langword="null"/> when it does not have 20 letters and digits.</returns>
    public static string? NormalizeCode(string? code)
    {
        var letters = string.Concat((code ?? string.Empty).Where(char.IsAsciiLetterOrDigit).Select(char.ToUpperInvariant));
        return letters.Length != CodeLength ? null : string.Join('-', Enumerable.Range(0, CodeLength / CodeGroup).Select(group => letters.Substring(group * CodeGroup, CodeGroup)));
    }

    /// <summary>Makes a file name from a title: lowercase letters and digits separated by dashes.</summary>
    /// <param name="title">The title.</param>
    /// <returns>The slug, "document" when nothing is left.</returns>
    public static string Slug(string title)
    {
        var builder = new StringBuilder();
        foreach (var character in (title ?? string.Empty).Normalize(NormalizationForm.FormD))
        {
            if (char.IsAsciiLetterOrDigit(character))
            {
                _ = builder.Append(char.ToLowerInvariant(character));
            }
            else if (char.GetUnicodeCategory(character) != System.Globalization.UnicodeCategory.NonSpacingMark && builder.Length > 0 && builder[^1] != '-')
            {
                _ = builder.Append('-');
            }
        }

        var slug = builder.ToString().Trim('-');
        return slug.Length == 0 ? "document" : slug;
    }
}
