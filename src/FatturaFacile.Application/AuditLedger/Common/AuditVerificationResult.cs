// <copyright file="AuditVerificationResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AuditLedger;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// The result of the verification of a chain of the audit ledger.
/// </summary>
/// <param name="Outcome">"valid", "broken_at" or "missing_range".</param>
/// <param name="VerifiedEntries">The number of entries that verified before the first problem.</param>
/// <param name="BrokenAtSequence">The sequence of the first entry that does not verify.</param>
/// <param name="MissingFromSequence">The first missing sequence.</param>
/// <param name="MissingToSequence">The last missing sequence.</param>
/// <param name="LastSequence">The last sequence of a valid chain.</param>
/// <param name="LastHash">The hash of the last entry of a valid chain.</param>
/// <param name="Message">What is wrong.</param>
public sealed record AuditVerificationResult(
    string Outcome,
    long VerifiedEntries,
    long? BrokenAtSequence = null,
    long? MissingFromSequence = null,
    long? MissingToSequence = null,
    long? LastSequence = null,
    string? LastHash = null,
    string? Message = null)
{
    /// <summary>
    /// Gets a value indicating whether the chain is intact.
    /// </summary>
    public bool IsValid => string.Equals(Outcome, AuditIntegrityRun.OutcomeValid, StringComparison.Ordinal);

    /// <summary>
    /// A chain that verifies.
    /// </summary>
    /// <param name="verified">The number of entries.</param>
    /// <param name="lastSequence">The last sequence.</param>
    /// <param name="lastHash">The last hash.</param>
    /// <returns>The result.</returns>
    public static AuditVerificationResult Valid(long verified, long? lastSequence, string? lastHash) =>
        new(AuditIntegrityRun.OutcomeValid, verified, LastSequence: lastSequence, LastHash: lastHash);

    /// <summary>
    /// An entry that was altered or does not link to its predecessor.
    /// </summary>
    /// <param name="sequence">The sequence of the entry.</param>
    /// <param name="verified">The entries that verified before it.</param>
    /// <param name="message">What is wrong.</param>
    /// <returns>The result.</returns>
    public static AuditVerificationResult BrokenAt(long sequence, long verified, string message) =>
        new(AuditIntegrityRun.OutcomeBrokenAt, verified, BrokenAtSequence: sequence, Message: message);

    /// <summary>
    /// A range of entries that is missing.
    /// </summary>
    /// <param name="from">The first missing sequence.</param>
    /// <param name="to">The last missing sequence.</param>
    /// <param name="verified">The entries that verified before it.</param>
    /// <param name="message">What is wrong.</param>
    /// <returns>The result.</returns>
    public static AuditVerificationResult MissingRange(long from, long to, long verified, string message) =>
        new(AuditIntegrityRun.OutcomeMissingRange, verified, MissingFromSequence: from, MissingToSequence: to, Message: message);
}
