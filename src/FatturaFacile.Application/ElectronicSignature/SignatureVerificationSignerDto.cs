// <copyright file="SignatureVerificationSignerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>A signer as the public verification shows them: no e-mail address, phone, network address or identity data.</summary>
/// <param name="Name">The full name.</param>
/// <param name="Role">The role.</param>
/// <param name="Status">The status.</param>
/// <param name="SignedAt">When the signer signed.</param>
/// <param name="CertificateSerial">The serial of the certificate.</param>
/// <param name="Method">How the signer signed.</param>
public sealed record SignatureVerificationSignerDto(string Name, string Role, string Status, DateTime? SignedAt, string? CertificateSerial, string? Method);
