// <copyright file="AuditIntegrityRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AuditLedger;

/// <summary>
/// A verification of the whole audit chain of a tenant (table "audit_integrity_runs").
/// </summary>
public sealed class AuditIntegrityRun : IEntity, ITenantEntity
{
    /// <summary>The run was requested by a user.</summary>
    public const string TriggerManual = "manual";

    /// <summary>The run was scheduled.</summary>
    public const string TriggerScheduled = "scheduled";

    /// <summary>The run waits to be executed.</summary>
    public const string StatusQueued = "queued";

    /// <summary>The run is executing.</summary>
    public const string StatusRunning = "running";

    /// <summary>The run finished.</summary>
    public const string StatusCompleted = "completed";

    /// <summary>The run failed.</summary>
    public const string StatusFailed = "failed";

    /// <summary>The chain is intact.</summary>
    public const string OutcomeValid = "valid";

    /// <summary>An entry was altered or does not link to its predecessor.</summary>
    public const string OutcomeBrokenAt = "broken_at";

    /// <summary>Entries are missing.</summary>
    public const string OutcomeMissingRange = "missing_range";

    private AuditIntegrityRun()
    {
        Trigger = TriggerManual;
        Status = StatusQueued;
    }

    /// <inheritdoc/>
    public Guid Id { get; private set; }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets what started the run.
    /// </summary>
    public string Trigger { get; private set; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; }

    /// <summary>
    /// Gets the outcome of a completed run.
    /// </summary>
    public string? Outcome { get; private set; }

    /// <summary>
    /// Gets the sequence of the first entry that does not verify.
    /// </summary>
    public long? BrokenAtSequence { get; private set; }

    /// <summary>
    /// Gets the first missing sequence.
    /// </summary>
    public long? MissingFromSequence { get; private set; }

    /// <summary>
    /// Gets the last missing sequence.
    /// </summary>
    public long? MissingToSequence { get; private set; }

    /// <summary>
    /// Gets the number of entries that verified.
    /// </summary>
    public long VerifiedEntries { get; private set; }

    /// <summary>
    /// Gets the last sequence of the chain.
    /// </summary>
    public long? LastSequence { get; private set; }

    /// <summary>
    /// Gets the user that requested the run.
    /// </summary>
    public Guid? RequestedBy { get; private set; }

    /// <summary>
    /// Gets the error of a failed run.
    /// </summary>
    public string? Error { get; private set; }

    /// <summary>
    /// Gets the instant the run started (UTC).
    /// </summary>
    public DateTime? StartedAt { get; private set; }

    /// <summary>
    /// Gets the instant the run finished (UTC).
    /// </summary>
    public DateTime? FinishedAt { get; private set; }

    /// <summary>
    /// Gets the instant the run was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Queues a run.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="trigger">What starts the run.</param>
    /// <param name="requestedBy">The requesting user.</param>
    /// <param name="createdAt">The instant (UTC).</param>
    /// <returns>The run.</returns>
    public static AuditIntegrityRun Queue(Guid tenantId, string trigger, Guid? requestedBy, DateTime createdAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(trigger);
        return new AuditIntegrityRun
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            Trigger = trigger,
            Status = StatusQueued,
            RequestedBy = requestedBy,
            CreatedAt = createdAt,
        };
    }

    /// <summary>
    /// Starts the run.
    /// </summary>
    /// <param name="at">The instant (UTC).</param>
    public void Start(DateTime at)
    {
        Status = StatusRunning;
        StartedAt = at;
    }

    /// <summary>
    /// Completes the run with the result of the verification.
    /// </summary>
    /// <param name="outcome">The outcome.</param>
    /// <param name="verifiedEntries">The number of verified entries.</param>
    /// <param name="brokenAtSequence">The broken sequence.</param>
    /// <param name="missingFrom">The first missing sequence.</param>
    /// <param name="missingTo">The last missing sequence.</param>
    /// <param name="lastSequence">The last sequence.</param>
    /// <param name="at">The instant (UTC).</param>
    public void Complete(string outcome, long verifiedEntries, long? brokenAtSequence, long? missingFrom, long? missingTo, long? lastSequence, DateTime at)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outcome);
        Status = StatusCompleted;
        Outcome = outcome;
        VerifiedEntries = verifiedEntries;
        BrokenAtSequence = brokenAtSequence;
        MissingFromSequence = missingFrom;
        MissingToSequence = missingTo;
        LastSequence = lastSequence;
        FinishedAt = at;
    }

    /// <summary>
    /// Fails the run.
    /// </summary>
    /// <param name="error">The error.</param>
    /// <param name="at">The instant (UTC).</param>
    public void Fail(string error, DateTime at)
    {
        Status = StatusFailed;
        Error = error is { Length: > 1000 } ? error[..1000] : error;
        FinishedAt = at;
    }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
