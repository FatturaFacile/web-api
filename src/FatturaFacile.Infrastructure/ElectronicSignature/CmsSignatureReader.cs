// <copyright file="CmsSignatureReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Text;
using FatturaFacile.Application.ElectronicSignature;

namespace FatturaFacile.Infrastructure.ElectronicSignature;

/// <summary>Reads and checks the signers of a CMS signed message (CAdES, p7m, p7s, or the signature inside a PDF).</summary>
public static class CmsSignatureReader
{
    private const byte DerSequence = 0x30;
    private const int MaxLengthOctets = 4;

    /// <summary>Reads a CMS message. A message that has no content of its own (p7s) can only be described.</summary>
    /// <param name="message">The DER or base 64 text of the message.</param>
    /// <param name="detachedContent">The content the signature covers, when it is not inside the message.</param>
    /// <param name="anchors">The trust anchors.</param>
    /// <param name="now">The current time.</param>
    /// <returns>The signatures.</returns>
    /// <exception cref="CryptographicException">The bytes are not a CMS signed message.</exception>
    public static IReadOnlyList<InspectedSignature> Read(ReadOnlySpan<byte> message, byte[]? detachedContent, TrustAnchorSet anchors, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(anchors);
        var der = Normalize(message);
        var cms = detachedContent is null ? new SignedCms() : new SignedCms(new ContentInfo(detachedContent), detached: true);
        cms.Decode(der);
        var hasContent = detachedContent is not null || cms.ContentInfo.Content.Length > 0;
        var signatures = new List<InspectedSignature>();
        foreach (var signer in cms.SignerInfos)
        {
            var (integrity, text) = Check(signer, hasContent);
            signatures.Add(anchors.Describe(signer.Certificate, cms.Certificates, SigningTime(signer), now, integrity, text));
        }

        return signatures;
    }

    /// <summary>Cuts the zero padding that follows a DER structure (the reserved room of a PDF signature).</summary>
    /// <param name="bytes">The bytes.</param>
    /// <returns>The structure alone; the bytes themselves when they do not start with a DER sequence.</returns>
    public static ReadOnlySpan<byte> TrimDer(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length < 2 || bytes[0] != DerSequence)
        {
            return bytes;
        }

        long length = bytes[1];
        var header = 2;
        if (length >= 0x80)
        {
            var octets = bytes[1] & 0x7f;
            if (octets is 0 or > MaxLengthOctets || bytes.Length < 2 + octets)
            {
                return bytes;
            }

            length = 0;
            for (var i = 0; i < octets; i++)
            {
                length = (length << 8) | bytes[2 + i];
            }

            header += octets;
        }

        var total = header + length;
        return total <= bytes.Length ? bytes[..(int)total] : bytes;
    }

    private static (string Integrity, string? Message) Check(SignerInfo signer, bool hasContent)
    {
        if (!hasContent)
        {
            return (SignatureIntegrity.Unverifiable, "The signed content is not in the file (detached signature).");
        }

        try
        {
            signer.CheckSignature(verifySignatureOnly: true);
            return (SignatureIntegrity.Valid, null);
        }
        catch (CryptographicException exception)
        {
            return (SignatureIntegrity.Invalid, exception.Message);
        }
    }

    private static DateTime? SigningTime(SignerInfo signer)
    {
        foreach (var attribute in signer.SignedAttributes)
        {
            foreach (var value in attribute.Values)
            {
                if (value is Pkcs9SigningTime time)
                {
                    var stated = time.SigningTime;
                    return stated.Kind == DateTimeKind.Local ? stated.ToUniversalTime() : DateTime.SpecifyKind(stated, DateTimeKind.Utc);
                }
            }
        }

        return null;
    }

    private static byte[] Normalize(ReadOnlySpan<byte> message)
    {
        if (message.Length > 0 && message[0] == DerSequence)
        {
            return message.ToArray();
        }

        var text = Encoding.ASCII.GetString(message);
        var body = string.Concat(text.ReplaceLineEndings("\n").Split('\n').Where(line => !line.StartsWith("-----", StringComparison.Ordinal)).SelectMany(line => line.Where(c => !char.IsWhiteSpace(c))));
        Span<byte> buffer = new byte[body.Length];
        return Convert.TryFromBase64String(body, buffer, out var written) && written > 0
            ? buffer[..written].ToArray()
            : throw new CryptographicException("The file is not a CMS signed message.");
    }
}
