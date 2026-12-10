// <copyright file="AuditPackageResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AuditLedger;

/// <summary>
/// What a completed export package records.
/// </summary>
/// <param name="Path">The storage path of the package.</param>
/// <param name="Sha256">The SHA-256 of the package.</param>
/// <param name="Signature">The signature of the package.</param>
/// <param name="EntriesCount">The number of exported entries.</param>
/// <param name="FromSequence">The first exported sequence.</param>
/// <param name="ToSequence">The last exported sequence.</param>
/// <param name="StartHash">The hash that precedes the first exported entry.</param>
/// <param name="EndHash">The hash of the last exported entry.</param>
/// <param name="VerificationOutcome">The outcome of the verification of the exported chain.</param>
public sealed record AuditPackageResult(
    string Path,
    string Sha256,
    string Signature,
    long EntriesCount,
    long? FromSequence,
    long? ToSequence,
    string? StartHash,
    string? EndHash,
    string VerificationOutcome);
