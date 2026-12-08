// <copyright file="X509ItalianVatSignatureVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using FatturaFacile.Application.ItalianVat.Lipe;

namespace FatturaFacile.Infrastructure.ItalianVat;

/// <summary>
/// Checks a detached SHA-256 signature (RSA PKCS#1 or ECDSA) against the public key of the signer certificate, which must be
/// within its validity period. The chain of trust is not checked.
/// </summary>
public sealed class X509ItalianVatSignatureVerifier : IItalianVatSignatureVerifier
{
    /// <inheritdoc />
    public bool Verify(ReadOnlySpan<byte> content, string signature, string certificate, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(signature);
        ArgumentNullException.ThrowIfNull(certificate);
        var buffer = new byte[signature.Length];
        if (!Convert.TryFromBase64String(signature, buffer, out var length) || length == 0)
        {
            return false;
        }

        try
        {
            using var parsed = X509Certificate2.CreateFromPem(certificate);
            if (now < parsed.NotBefore.ToUniversalTime() || now > parsed.NotAfter.ToUniversalTime())
            {
                return false;
            }

            var signed = buffer.AsSpan(0, length);
            using var rsa = parsed.GetRSAPublicKey();
            if (rsa is not null)
            {
                return rsa.VerifyData(content, signed, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }

            using var ecdsa = parsed.GetECDsaPublicKey();
            return ecdsa?.VerifyData(content, signed, HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence) == true;
        }
        catch (CryptographicException)
        {
            return false;
        }
    }

    /// <inheritdoc />
    public string? Fingerprint(string certificate)
    {
        ArgumentNullException.ThrowIfNull(certificate);
        try
        {
            using var parsed = X509Certificate2.CreateFromPem(certificate);
            return Convert.ToHexStringLower(SHA256.HashData(parsed.RawData));
        }
        catch (CryptographicException)
        {
            return null;
        }
    }
}
