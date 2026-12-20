// <copyright file="IDocumentSignatureEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Makes and checks detached CMS (CAdES) signatures with the certificate of a company.</summary>
public interface IDocumentSignatureEngine
{
    /// <summary>Reads a certificate and checks that the private key belongs to it.</summary>
    /// <param name="certificatePem">The certificate, as PEM.</param>
    /// <param name="privateKeyPem">The private key, as PEM.</param>
    /// <param name="passphrase">The passphrase of the key, when it is encrypted.</param>
    /// <returns>The certificate.</returns>
    /// <exception cref="DocumentSigningException">The certificate or the key cannot be read, or they do not belong together.</exception>
    public SigningCertificateInfo Inspect(string certificatePem, string privateKeyPem, string? passphrase);

    /// <summary>Signs a content with a detached signature.</summary>
    /// <param name="content">The content.</param>
    /// <param name="certificatePem">The certificate, as PEM.</param>
    /// <param name="privateKeyPem">The private key, as PEM.</param>
    /// <param name="passphrase">The passphrase of the key, when it is encrypted.</param>
    /// <returns>The signature (DER) in base 64.</returns>
    /// <exception cref="DocumentSigningException">The certificate or the key cannot sign.</exception>
    public string SignDetached(ReadOnlyMemory<byte> content, string certificatePem, string privateKeyPem, string? passphrase);

    /// <summary>Checks a detached signature against a content.</summary>
    /// <param name="content">The content.</param>
    /// <param name="signature">The signature (DER) in base 64.</param>
    /// <returns>The result; an unreadable signature is not valid.</returns>
    public DetachedSignatureCheck VerifyDetached(ReadOnlyMemory<byte> content, string signature);
}
