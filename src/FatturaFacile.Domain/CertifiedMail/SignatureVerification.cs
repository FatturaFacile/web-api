// <copyright file="SignatureVerification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// Verdict of an S/MIME signature and the certificate of the signer.
/// </summary>
/// <param name="Status">The verdict code.</param>
/// <param name="VerifiedAt">When it was checked.</param>
/// <param name="SignerDn">Signer distinguished name.</param>
/// <param name="IssuerDn">Issuer distinguished name.</param>
/// <param name="SerialNumber">Certificate serial.</param>
/// <param name="ValidFrom">Certificate start.</param>
/// <param name="ValidTo">Certificate end.</param>
/// <param name="Error">Why it failed.</param>
public sealed record SignatureVerification(
    string Status,
    DateTime VerifiedAt,
    string? SignerDn = null,
    string? IssuerDn = null,
    string? SerialNumber = null,
    DateTime? ValidFrom = null,
    DateTime? ValidTo = null,
    string? Error = null);
