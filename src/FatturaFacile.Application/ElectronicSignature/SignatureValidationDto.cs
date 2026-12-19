// <copyright file="SignatureValidationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// The outcome of the validation of a signed file against the trusted lists. Revocation (CRL, OCSP) and the qualified status of the
/// certificate are not checked, so even "valid" is not a qualified validation report.
/// </summary>
public sealed class SignatureValidationDto
{
    /// <summary>Gets the name of the file.</summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>Gets the SHA-256 of the file.</summary>
    public string Sha256 { get; init; } = string.Empty;

    /// <summary>Gets the format: pades, cades or xades.</summary>
    public string Format { get; init; } = string.Empty;

    /// <summary>Gets the verdict, see <see cref="SignatureValidationStatuses"/>.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets why the file is unreadable, if it is.</summary>
    public string? Error { get; init; }

    /// <summary>Gets the number of trust anchors the check could rely on.</summary>
    public int TrustAnchors { get; init; }

    /// <summary>Gets the signatures that were found.</summary>
    public IReadOnlyList<SignatureValidationSignerDto> Signatures { get; init; } = [];
}
