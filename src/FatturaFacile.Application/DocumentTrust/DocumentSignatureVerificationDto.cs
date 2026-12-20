// <copyright file="DocumentSignatureVerificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The result of checking a signature against the current file of its document.</summary>
public sealed record DocumentSignatureVerificationDto
{
    /// <summary>Gets the signature.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the document.</summary>
    public Guid DocumentId { get; init; }

    /// <summary>Gets the driver that signed.</summary>
    public string Driver { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the signature is intact and the document did not change since it was signed.</summary>
    public bool Valid { get; init; }

    /// <summary>Gets a value indicating whether the signature itself is intact.</summary>
    public bool SignatureValid { get; init; }

    /// <summary>Gets a value indicating whether the current file is the file that was signed.</summary>
    public bool ContentMatches { get; init; }

    /// <summary>Gets the SHA-256 of the signed content.</summary>
    public string SignedSha256 { get; init; } = string.Empty;

    /// <summary>Gets the SHA-256 of the current file.</summary>
    public string CurrentSha256 { get; init; } = string.Empty;

    /// <summary>Gets the signer, when the signature names one.</summary>
    public string? Signer { get; init; }

    /// <summary>Gets when the signature was made.</summary>
    public DateTime? SignedAt { get; init; }

    /// <summary>Gets when the check ran.</summary>
    public DateTime VerifiedAt { get; init; }
}
