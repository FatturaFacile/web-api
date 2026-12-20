// <copyright file="PreservationBatchVerificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentTrust;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The outcome of an integrity check of a batch.</summary>
/// <param name="BatchId">The batch.</param>
/// <param name="Result">The result: passed or failed.</param>
/// <param name="ManifestOk">Whether the manifest still matches its hash and the files.</param>
/// <param name="MerkleOk">Whether the Merkle root of the files still matches the sealed one.</param>
/// <param name="CheckedItems">How many files were checked.</param>
/// <param name="FailedItems">How many files failed.</param>
/// <param name="Failures">What failed.</param>
/// <param name="VerifiedAt">When the check ran.</param>
public sealed record PreservationBatchVerificationDto(
    Guid BatchId,
    string Result,
    bool ManifestOk,
    bool MerkleOk,
    int CheckedItems,
    int FailedItems,
    IReadOnlyList<PreservationFailureDto> Failures,
    DateTime VerifiedAt);
