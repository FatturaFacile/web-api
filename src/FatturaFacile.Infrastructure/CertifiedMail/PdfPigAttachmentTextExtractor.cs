// <copyright file="PdfPigAttachmentTextExtractor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography.Pkcs;
using System.Text;
using FatturaFacile.Application.CertifiedMail;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace FatturaFacile.Infrastructure.CertifiedMail;

/// <summary>
/// Reads the text of the attachments: PDF, plain text and XML, also when they are wrapped in a signed .p7m envelope.
/// </summary>
public sealed class PdfPigAttachmentTextExtractor : IAttachmentTextExtractor
{
    private const int MaxCharacters = 200_000;

    private const int MaxPages = 100;

    private const int MaxEnvelopes = 3;

    /// <inheritdoc/>
    public string? Extract(string fileName, string mimeType, byte[] content)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        ArgumentNullException.ThrowIfNull(mimeType);
        ArgumentNullException.ThrowIfNull(content);
        return Read(fileName, mimeType, content, MaxEnvelopes);
    }

    private static string? Read(string name, string mimeType, byte[] content, int envelopes)
    {
#pragma warning disable CA1031 // A damaged attachment has no text; the message is still stored.
        try
        {
            if (name.EndsWith(".p7m", StringComparison.OrdinalIgnoreCase) && envelopes > 0)
            {
                var signed = new SignedCms();
                signed.Decode(content);
                return Read(name[..^4], "application/octet-stream", signed.ContentInfo.Content, envelopes - 1);
            }

            if (content.AsSpan().StartsWith("%PDF"u8))
            {
                using var document = PdfDocument.Open(content);
                var text = new StringBuilder();
                foreach (var page in document.GetPages().Take(MaxPages))
                {
                    _ = text.AppendLine(ContentOrderTextExtractor.GetText(page));
                    if (text.Length >= MaxCharacters)
                    {
                        break;
                    }
                }

                return Limit(text.ToString());
            }

            var plain = mimeType.StartsWith("text/", StringComparison.OrdinalIgnoreCase)
                || name.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)
                || name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase);
            return plain ? Limit(Encoding.UTF8.GetString(content)) : null;
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            return null;
        }
#pragma warning restore CA1031
    }

    private static string? Limit(string text)
    {
        var trimmed = text.Trim();
        var capped = trimmed.Length > MaxCharacters ? trimmed[..MaxCharacters] : trimmed;
        return capped.Length == 0 ? null : capped;
    }
}
