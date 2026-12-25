// <copyright file="ArtifactVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Verifies stored documents against the hash and size recorded when they were produced.</summary>
public static class ArtifactVerifier
{
    /// <summary>The media type of the PDF documents.</summary>
    public const string PdfMimeType = "application/pdf";

    /// <summary>The media type of the XBRL instances.</summary>
    public const string XmlMimeType = "application/xml";

    /// <summary>Computes the hash of a content.</summary>
    /// <param name="content">The content.</param>
    /// <returns>The SHA-256 in lower case hexadecimal.</returns>
    public static string Hash(ReadOnlySpan<byte> content) => Convert.ToHexStringLower(SHA256.HashData(content));

    /// <summary>Verifies a content.</summary>
    /// <param name="content">The stored bytes.</param>
    /// <param name="mimeType">The media type.</param>
    /// <param name="sha256">The recorded hash.</param>
    /// <param name="sizeBytes">The recorded size.</param>
    /// <returns>The verification.</returns>
    public static ArtifactVerificationDto Verify(byte[] content, string mimeType, string sha256, long sizeBytes)
    {
        ArgumentNullException.ThrowIfNull(content);
        var actual = Hash(content);
        List<ArtifactCheckDto> checks =
        [
            new("content_hash", string.Equals(actual, sha256, StringComparison.Ordinal), "SHA-256 " + actual),
            new("content_size", content.LongLength == sizeBytes, content.LongLength.ToString(CultureInfo.InvariantCulture) + " bytes"),
            string.Equals(mimeType, PdfMimeType, StringComparison.Ordinal)
                ? new("pdf_structure", IsPdf(content), "header, cross-reference table and end-of-file marker")
                : new("xml_well_formed", IsXml(content), "well-formed XML"),
        ];
        return new ArtifactVerificationDto("integrity", checks.TrueForAll(c => c.Passed), checks, "sha256");
    }

    private static bool IsPdf(byte[] content)
    {
        var text = Encoding.Latin1.GetString(content);
        var marker = text.LastIndexOf("startxref", StringComparison.Ordinal);
        var framed = text.StartsWith("%PDF-1.", StringComparison.Ordinal) && text.TrimEnd().EndsWith("%%EOF", StringComparison.Ordinal);
        if (!framed || marker < 0)
        {
            return false;
        }

        var tail = text[(marker + "startxref".Length)..].Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var offset = 0;
        var parsed = tail.Length > 0 && int.TryParse(tail[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out offset);
        return parsed && offset >= 0 && offset < text.Length && text.AsSpan(offset).StartsWith("xref", StringComparison.Ordinal);
    }

    private static bool IsXml(byte[] content)
    {
        using var stream = new MemoryStream(content, writable: false);
        using var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        try
        {
            _ = XDocument.Load(reader);
            return true;
        }
        catch (XmlException)
        {
            return false;
        }
    }
}
