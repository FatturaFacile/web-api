// <copyright file="EbillPayloadSigner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.SwissEbill.Gateways;

namespace FatturaFacile.Infrastructure.SwissEbill;

/// <summary>
/// Signs a payload with the private key of the company (SHA-256, RSA or elliptic curve, as OpenSSL does).
/// </summary>
public static class EbillPayloadSigner
{
    /// <summary>
    /// Signs the payload.
    /// </summary>
    /// <param name="privateKeyPem">The unencrypted private key, empty when none is configured.</param>
    /// <param name="xml">The payload.</param>
    /// <returns>The Base64 signature, empty without a key.</returns>
    /// <exception cref="EbillGatewayException">The key cannot sign.</exception>
    public static string Sign(string privateKeyPem, string xml)
    {
        ArgumentNullException.ThrowIfNull(privateKeyPem);
        ArgumentNullException.ThrowIfNull(xml);
        if (privateKeyPem.Length == 0)
        {
            return string.Empty;
        }

        var data = Encoding.UTF8.GetBytes(xml);
        return Convert.ToBase64String(WithRsa(privateKeyPem, data)
            ?? WithEllipticCurve(privateKeyPem, data)
            ?? throw new EbillGatewayException("The private key of the company cannot sign the payload.", gatewayStatus: null, "signing_failed"));
    }

    [SuppressMessage("Security", "S5542:Encryption algorithms should be used with secure mode and padding scheme", Justification = "The gateway verifies RSASSA-PKCS1-v1_5 with SHA-256 (OpenSSL_ALGO_SHA256); this signs, it does not encrypt.")]
    private static byte[]? WithRsa(string pem, byte[] data)
    {
        using var key = RSA.Create();
        try
        {
            key.ImportFromPem(pem);
            return key.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        }
        catch (Exception exception) when (exception is ArgumentException or CryptographicException)
        {
            return null;
        }
    }

    private static byte[]? WithEllipticCurve(string pem, byte[] data)
    {
        using var key = ECDsa.Create();
        try
        {
            key.ImportFromPem(pem);
            return key.SignData(data, HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence);
        }
        catch (Exception exception) when (exception is ArgumentException or CryptographicException)
        {
            return null;
        }
    }
}
