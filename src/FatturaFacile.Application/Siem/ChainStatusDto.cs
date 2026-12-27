// <copyright file="ChainStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>The verification of one hash chain.</summary>
public sealed record ChainStatusDto
{
    /// <summary>Gets "valid", "broken" or "empty".</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the verified records.</summary>
    public long Checked { get; init; }

    /// <summary>Gets the hash of the tail.</summary>
    public string? HeadHash { get; init; }

    /// <summary>Gets the first broken position.</summary>
    public long? BrokenAtSequence { get; init; }

    /// <summary>Gets "missing_record", "previous_hash_mismatch" or "hash_mismatch".</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the verification instant.</summary>
    public DateTime VerifiedAt { get; init; }
}
