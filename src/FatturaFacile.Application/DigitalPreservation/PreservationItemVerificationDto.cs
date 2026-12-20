// <copyright file="PreservationItemVerificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The outcome of an integrity check of one document of a sealed batch.</summary>
/// <param name="ItemId">The document.</param>
/// <param name="BatchId">The batch.</param>
/// <param name="Result">The result: passed or failed.</param>
/// <param name="FileOk">Whether the file is in the vault and still has the sealed hash.</param>
/// <param name="MerkleOk">Whether the sealed hash still folds into the sealed Merkle root of the batch.</param>
/// <param name="Failure">Why the file failed (missing or hash_mismatch); <see langword="null"/> when it is intact.</param>
/// <param name="VerifiedAt">When the check ran.</param>
public sealed record PreservationItemVerificationDto(
    Guid ItemId,
    Guid BatchId,
    string Result,
    bool FileOk,
    bool MerkleOk,
    string? Failure,
    DateTime VerifiedAt);
