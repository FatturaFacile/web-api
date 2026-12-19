// <copyright file="SignatureValidationSignerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>One signature of a validated file.</summary>
public sealed class SignatureValidationSignerDto
{
    /// <summary>Gets the subject of the signer certificate.</summary>
    public string? Subject { get; init; }

    /// <summary>Gets the issuer of the signer certificate.</summary>
    public string? Issuer { get; init; }

    /// <summary>Gets the serial number of the signer certificate.</summary>
    public string? SerialNumber { get; init; }

    /// <summary>Gets the SHA-256 thumbprint of the signer certificate.</summary>
    public string? Thumbprint { get; init; }

    /// <summary>Gets when the signer certificate becomes valid.</summary>
    public DateTime? NotBefore { get; init; }

    /// <summary>Gets when the signer certificate expires.</summary>
    public DateTime? NotAfter { get; init; }

    /// <summary>Gets the time the signature states.</summary>
    public DateTime? SigningTime { get; init; }

    /// <summary>Gets the integrity: valid, invalid or unverifiable.</summary>
    public string Integrity { get; init; } = string.Empty;

    /// <summary>Gets what is wrong with the integrity, if anything.</summary>
    public string? IntegrityMessage { get; init; }

    /// <summary>Gets a value indicating whether the signer chain ends at an anchor of the trusted lists.</summary>
    public bool Trusted { get; init; }

    /// <summary>Gets the subject of the anchor the chain ends at.</summary>
    public string? TrustedBy { get; init; }

    /// <summary>Gets a value indicating whether the signer certificate was valid when the signature was made.</summary>
    public bool CertificateValidAtSigning { get; init; }
}
