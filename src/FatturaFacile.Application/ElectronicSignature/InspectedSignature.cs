// <copyright file="InspectedSignature.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>One signature found in a document, as the inspector read and checked it.</summary>
/// <param name="Subject">The subject of the signer certificate.</param>
/// <param name="Issuer">The issuer of the signer certificate.</param>
/// <param name="SerialNumber">The serial number of the signer certificate.</param>
/// <param name="Thumbprint">The SHA-256 thumbprint of the signer certificate.</param>
/// <param name="NotBefore">When the signer certificate becomes valid.</param>
/// <param name="NotAfter">When the signer certificate expires.</param>
/// <param name="SigningTime">The time the signer claims, if the signature states one.</param>
/// <param name="Integrity">The integrity, see <see cref="SignatureIntegrity"/>.</param>
/// <param name="IntegrityMessage">What is wrong, if the integrity is not valid.</param>
/// <param name="TrustedBy">The subject of the trust anchor the signer chain ends at, or <see langword="null"/> when it ends at none.</param>
/// <param name="CertificateValidAtSigning">Whether the signer certificate was in its validity period when the signature was made (or now, if no time is stated).</param>
public sealed record InspectedSignature(
    string? Subject,
    string? Issuer,
    string? SerialNumber,
    string? Thumbprint,
    DateTime? NotBefore,
    DateTime? NotAfter,
    DateTime? SigningTime,
    string Integrity,
    string? IntegrityMessage,
    string? TrustedBy,
    bool CertificateValidAtSigning);
