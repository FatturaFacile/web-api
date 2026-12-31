// <copyright file="SmimeSignatureVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.Application.CertifiedMail;
using FatturaFacile.Domain.CertifiedMail;

namespace FatturaFacile.Infrastructure.CertifiedMail;

/// <summary>
/// Verifies the S/MIME signature of a provider envelope, detached or opaque, at the date of delivery. Revocation is not
/// checked, so no network is used.
/// </summary>
public sealed class SmimeSignatureVerifier : ISignatureVerifier
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(2);

    /// <inheritdoc/>
    public SignatureVerification Verify(ReadOnlyMemory<byte> rawMessage, DateTime at)
    {
        var now = DateTime.UtcNow;
#pragma warning disable CA1031 // Any unreadable signature is an invalid one.
        try
        {
            var cms = Decode(Encoding.Latin1.GetString(rawMessage.Span));
            if (cms is null)
            {
                return new SignatureVerification(CertifiedMailVocabulary.SignatureMissing, now);
            }

            cms.CheckSignature(verifySignatureOnly: true);
            var certificate = cms.SignerInfos[0].Certificate;
            return certificate is null
                ? new SignatureVerification(CertifiedMailVocabulary.SignatureInvalid, now, Error: "signer_certificate_missing")
                : Judge(certificate, cms.Certificates, at, now);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            return new SignatureVerification(CertifiedMailVocabulary.SignatureInvalid, now, Error: "signature_mismatch");
        }
#pragma warning restore CA1031
    }

    private static SignatureVerification Judge(X509Certificate2 certificate, X509Certificate2Collection others, DateTime at, DateTime now)
    {
        var moment = DateTime.SpecifyKind(at, DateTimeKind.Utc);
        var from = certificate.NotBefore.ToUniversalTime();
        var until = certificate.NotAfter.ToUniversalTime();
        string status;
        if (moment < from || moment > until)
        {
            status = CertifiedMailVocabulary.SignatureExpiredCert;
        }
        else
        {
            using var chain = new X509Chain();
            chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
            chain.ChainPolicy.DisableCertificateDownloads = true;
            chain.ChainPolicy.VerificationTime = moment.ToLocalTime();
            chain.ChainPolicy.ExtraStore.AddRange(others);
            status = chain.Build(certificate) ? CertifiedMailVocabulary.SignatureValid : CertifiedMailVocabulary.SignatureUntrustedCa;
        }

        return new SignatureVerification(status, now, certificate.Subject, certificate.Issuer, certificate.SerialNumber, from, until);
    }

    private static SignedCms? Decode(string raw)
    {
        var text = raw.ReplaceLineEndings("\r\n");
        var split = text.IndexOf("\r\n\r\n", StringComparison.Ordinal);
        if (split < 0)
        {
            return null;
        }

        var headers = text[..split];
        var body = text[(split + 4)..];
        var boundary = Regex.Match(headers, "multipart/signed[\\s\\S]*?boundary=\"?(?<b>[^\";\\r\\n]+)", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, Timeout);
        if (!boundary.Success)
        {
            if (!headers.Contains("pkcs7-mime", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var opaque = new SignedCms();
            opaque.Decode(FromBase64(body));
            return opaque;
        }

        // The signed bytes are the first part exactly as sent, without the line break that precedes the next boundary.
        var delimiter = "--" + boundary.Groups["b"].Value;
        var parts = ("\r\n" + body).Split("\r\n" + delimiter);
        if (parts.Length < 3)
        {
            throw new CryptographicException("The signed message is truncated.");
        }

        var content = AfterLine(parts[1]);
        var envelope = AfterLine(parts[2]);
        var signatureAt = envelope.IndexOf("\r\n\r\n", StringComparison.Ordinal);
        var cms = new SignedCms(new ContentInfo(Encoding.Latin1.GetBytes(content)), detached: true);
        cms.Decode(FromBase64(envelope[(signatureAt + 4)..]));
        return cms;
    }

    private static string AfterLine(string part)
    {
        var end = part.IndexOf("\r\n", StringComparison.Ordinal);
        return end < 0 ? string.Empty : part[(end + 2)..];
    }

    private static byte[] FromBase64(string text) => Convert.FromBase64String(Regex.Replace(text, "\\s+", string.Empty, RegexOptions.None, Timeout));
}
