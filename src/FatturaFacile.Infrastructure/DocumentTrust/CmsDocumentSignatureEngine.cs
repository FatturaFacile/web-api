// <copyright file="CmsDocumentSignatureEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using FatturaFacile.Application.DocumentTrust;

namespace FatturaFacile.Infrastructure.DocumentTrust;

/// <summary>
/// Makes and checks detached CMS signatures (SHA-256, RSA or ECDSA) with the certificate of a company. The signature is a plain detached CMS
/// message with the signing time; it carries no ESS attribute and no time stamp, so it is not a CAdES-B-B profile. A check proves the
/// signature belongs to the content and to the certificate it carries, not that the certificate is trusted.
/// </summary>
public sealed class CmsDocumentSignatureEngine : IDocumentSignatureEngine
{
    private const string Sha256Oid = "2.16.840.1.101.3.4.2.1";

    /// <inheritdoc/>
    public SigningCertificateInfo Inspect(string certificatePem, string privateKeyPem, string? passphrase)
    {
        using var certificate = Load(certificatePem, privateKeyPem, passphrase);
        return new SigningCertificateInfo(certificate.Subject, certificate.NotBefore.ToUniversalTime(), certificate.NotAfter.ToUniversalTime());
    }

    /// <inheritdoc/>
    public string SignDetached(ReadOnlyMemory<byte> content, string certificatePem, string privateKeyPem, string? passphrase)
    {
        using var certificate = Load(certificatePem, privateKeyPem, passphrase);
        try
        {
            var cms = new SignedCms(new ContentInfo(content.ToArray()), detached: true);
            var signer = new CmsSigner(SubjectIdentifierType.IssuerAndSerialNumber, certificate)
            {
                DigestAlgorithm = new Oid(Sha256Oid),
                IncludeOption = X509IncludeOption.EndCertOnly,
            };
            _ = signer.SignedAttributes.Add(new Pkcs9SigningTime());
            cms.ComputeSignature(signer);
            return Convert.ToBase64String(cms.Encode());
        }
        catch (CryptographicException exception)
        {
            throw new DocumentSigningException("The certificate cannot sign.", exception);
        }
    }

    /// <inheritdoc/>
    public DetachedSignatureCheck VerifyDetached(ReadOnlyMemory<byte> content, string signature)
    {
        ArgumentNullException.ThrowIfNull(signature);
        try
        {
            var cms = new SignedCms(new ContentInfo(content.ToArray()), detached: true);
            cms.Decode(Convert.FromBase64String(signature));
            cms.CheckSignature(verifySignatureOnly: true);
            return new DetachedSignatureCheck(Valid: true, cms.SignerInfos.Count > 0 ? cms.SignerInfos[0].Certificate?.Subject : null);
        }
        catch (Exception exception) when (exception is CryptographicException or FormatException)
        {
            return new DetachedSignatureCheck(Valid: false, Signer: null);
        }
    }

    private static X509Certificate2 Load(string certificatePem, string privateKeyPem, string? passphrase)
    {
        try
        {
            return string.IsNullOrEmpty(passphrase)
                ? X509Certificate2.CreateFromPem(certificatePem, privateKeyPem)
                : X509Certificate2.CreateFromEncryptedPem(certificatePem, privateKeyPem, passphrase);
        }
        catch (Exception exception) when (exception is CryptographicException or ArgumentException)
        {
            throw new DocumentSigningException("The certificate and the private key cannot be read or do not belong together.", exception);
        }
    }
}
