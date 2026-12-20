// <copyright file="DocumentSigningSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>How a company signs documents; the certificate, the key and the passphrase never leave the server.</summary>
public sealed record DocumentSigningSettingsDto
{
    /// <summary>Gets the driver, local or cades.</summary>
    public string Driver { get; init; } = string.Empty;

    /// <summary>Gets the drivers that can be chosen.</summary>
    public required IReadOnlyList<string> Drivers { get; init; }

    /// <summary>Gets a value indicating whether a certificate is stored.</summary>
    public bool HasCertificate { get; init; }

    /// <summary>Gets a value indicating whether a private key is stored.</summary>
    public bool HasPrivateKey { get; init; }

    /// <summary>Gets a value indicating whether a passphrase is stored.</summary>
    public bool HasPassphrase { get; init; }

    /// <summary>Gets when the certificate expires.</summary>
    public DateTime? CertificateExpiresAt { get; init; }

    /// <summary>Gets a value indicating whether the certificate has expired.</summary>
    public bool CertificateExpired { get; init; }
}
