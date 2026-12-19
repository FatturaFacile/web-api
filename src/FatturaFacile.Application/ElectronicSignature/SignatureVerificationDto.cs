// <copyright file="SignatureVerificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>What the platform recorded about a document that is verified. Nothing personal beyond the names of the signers is disclosed.</summary>
public sealed class SignatureVerificationDto
{
    /// <summary>Gets a value indicating whether the platform knows the document.</summary>
    public bool Found { get; init; }

    /// <summary>Gets what matched: code, signed or original.</summary>
    public string? Matched { get; init; }

    /// <summary>Gets the verification code.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the status of the envelope.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the tier.</summary>
    public string? Level { get; init; }

    /// <summary>Gets the legal framework.</summary>
    public string? Jurisdiction { get; init; }

    /// <summary>Gets the engine.</summary>
    public string? Provider { get; init; }

    /// <summary>Gets when the envelope was completed.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets the SHA-256 of the document that matched.</summary>
    public string? DocumentSha256 { get; init; }

    /// <summary>Gets the SHA-256 of the signed document.</summary>
    public string? SignedSha256 { get; init; }

    /// <summary>Gets the SHA-256 of the original document.</summary>
    public string? OriginalSha256 { get; init; }

    /// <summary>Gets a value indicating whether the hash chain of the audit trail is intact.</summary>
    public bool? AuditChainValid { get; init; }

    /// <summary>Gets what a verifier can rely on: qualified, advanced, simple, sandbox, invalid, incomplete or unknown.</summary>
    public string Assurance { get; init; } = "unknown";

    /// <summary>Gets the trusted time stamp.</summary>
    public SignatureVerificationTimestampDto? Timestamp { get; init; }

    /// <summary>Gets the signers.</summary>
    public IReadOnlyList<SignatureVerificationSignerDto> Signers { get; init; } = [];

    /// <summary>Gets the SHA-256 of a file that was handed in and is unknown.</summary>
    public string? UploadedSha256 { get; init; }
}
