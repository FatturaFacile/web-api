// <copyright file="CmsP7mReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Text;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Infrastructure.Sdi;

/// <summary>
/// Opens plain XML files and CAdES (CMS "signed data") envelopes, in DER or base64 form. The signature is checked
/// against the certificate inside the envelope; the certificate chain is not.
/// </summary>
public sealed class CmsP7mReader : IP7mReader
{
    private const string RootElement = "FatturaElettronica";
    private const string Latin1Declaration = "ISO-8859-1";
    private const int DeclarationLength = 200;
    private const char ByteOrderMark = '\uFEFF';

    /// <inheritdoc/>
    public P7mContent Open(ReadOnlyMemory<byte> content)
    {
        var plain = Decode(content.Span);
        if (plain.TrimStart(ByteOrderMark, ' ', '\t', '\r', '\n') is ['<', ..])
        {
            return new P7mContent(Checked(plain), SignatureVerified: null);
        }

        var cms = Envelope(content.ToArray()) ?? Envelope(FromBase64(plain)) ?? throw Invalid();
        return new P7mContent(Checked(Decode(cms.ContentInfo.Content)), Verify(cms));
    }

    private static SignedCms? Envelope(byte[]? der)
    {
        if (der is null || der.Length == 0)
        {
            return null;
        }

        try
        {
            var cms = new SignedCms();
            cms.Decode(der);
            return cms;
        }
        catch (CryptographicException)
        {
            return null;
        }
    }

    private static byte[]? FromBase64(string text)
    {
        var body = string.Concat(text.Split('\n').Where(line => !line.StartsWith("-----", StringComparison.Ordinal)));
        var buffer = new byte[body.Length];
        return Convert.TryFromBase64String(body, buffer, out var written) ? buffer[..written] : null;
    }

    private static bool Verify(SignedCms cms)
    {
        try
        {
            cms.CheckSignature(verifySignatureOnly: true);
            return cms.SignerInfos.Count > 0;
        }
        catch (CryptographicException)
        {
            return false;
        }
    }

    private static string Decode(ReadOnlySpan<byte> bytes)
    {
        var head = Encoding.Latin1.GetString(bytes[..Math.Min(bytes.Length, DeclarationLength)]);
        var encoding = head.Contains(Latin1Declaration, StringComparison.OrdinalIgnoreCase) ? Encoding.Latin1 : Encoding.UTF8;
        return encoding.GetString(bytes);
    }

    private static string Checked(string xml) => xml.Contains(RootElement, StringComparison.Ordinal) ? xml : throw Invalid();

    private static BusinessRuleViolationException Invalid() =>
        new(FatturaPaReader.InvalidFileCode, "The file is not a FatturaPA document or a readable signed envelope.");
}
