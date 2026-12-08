// <copyright file="IItalianVatSignatureVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Verifies the detached signature of a telematic file. The signing happens outside the ERP with the certificate of the
/// declarant or the intermediary.
/// </summary>
public interface IItalianVatSignatureVerifier
{
    /// <summary>Checks a SHA-256 signature against the certificate and the exact content of the file.</summary>
    /// <param name="content">The signed content.</param>
    /// <param name="signature">The detached signature, base64 encoded.</param>
    /// <param name="certificate">The certificate of the signer, PEM encoded.</param>
    /// <param name="now">The instant (UTC) at which the certificate must be valid.</param>
    /// <returns><see langword="true"/> when the signature belongs to the content.</returns>
    public bool Verify(ReadOnlySpan<byte> content, string signature, string certificate, DateTime now);

    /// <summary>Gets the SHA-256 fingerprint of a certificate, as lowercase hexadecimal.</summary>
    /// <param name="certificate">The certificate, PEM encoded.</param>
    /// <returns>The fingerprint, or <see langword="null"/> when the certificate cannot be read.</returns>
    public string? Fingerprint(string certificate);
}
