// <copyright file="AuditExport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AuditLedger;

/// <summary>
/// A signed export package of the audit ledger (table "audit_exports"): a zip with the entries as CSV and JSON and a manifest that
/// carries the hashes of the exported chain, its verification and the signature of the package.
/// </summary>
public sealed class AuditExport : IEntity, ITenantEntity
{
    /// <summary>The export waits to be built.</summary>
    public const string StatusQueued = "queued";

    /// <summary>The export is being built.</summary>
    public const string StatusRunning = "running";

    /// <summary>The package is ready.</summary>
    public const string StatusCompleted = "completed";

    /// <summary>The package could not be built.</summary>
    public const string StatusFailed = "failed";

    /// <summary>
    /// The longest window an export may cover, in days.
    /// </summary>
    public const int MaxWindowDays = 366;

    private AuditExport()
    {
        Status = StatusQueued;
    }

    /// <inheritdoc/>
    public Guid Id { get; private set; }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the user that requested the export.
    /// </summary>
    public Guid? RequestedBy { get; private set; }

    /// <summary>
    /// Gets the idempotency key of the request.
    /// </summary>
    public string? IdempotencyKey { get; private set; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; }

    /// <summary>
    /// Gets the first day of the window.
    /// </summary>
    public DateOnly FromDate { get; private set; }

    /// <summary>
    /// Gets the last day of the window.
    /// </summary>
    public DateOnly ToDate { get; private set; }

    /// <summary>
    /// Gets the JSON of the filters of the export.
    /// </summary>
    public string? FiltersJson { get; private set; }

    /// <summary>
    /// Gets the first exported sequence.
    /// </summary>
    public long? FromSequence { get; private set; }

    /// <summary>
    /// Gets the last exported sequence.
    /// </summary>
    public long? ToSequence { get; private set; }

    /// <summary>
    /// Gets the hash that precedes the first exported entry.
    /// </summary>
    public string? StartHash { get; private set; }

    /// <summary>
    /// Gets the hash of the last exported entry.
    /// </summary>
    public string? EndHash { get; private set; }

    /// <summary>
    /// Gets the number of exported entries.
    /// </summary>
    public long? EntriesCount { get; private set; }

    /// <summary>
    /// Gets the outcome of the verification of the exported chain.
    /// </summary>
    public string? VerificationOutcome { get; private set; }

    /// <summary>
    /// Gets the storage path of the package.
    /// </summary>
    public string? Path { get; private set; }

    /// <summary>
    /// Gets the SHA-256 of the package.
    /// </summary>
    public string? Sha256 { get; private set; }

    /// <summary>
    /// Gets the signature of the package.
    /// </summary>
    public string? Signature { get; private set; }

    /// <summary>
    /// Gets the error of a failed export.
    /// </summary>
    public string? Error { get; private set; }

    /// <summary>
    /// Gets the instant the package was completed (UTC).
    /// </summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>
    /// Gets the instant the export was requested (UTC).
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Queues an export.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="requestedBy">The requesting user.</param>
    /// <param name="idempotencyKey">The idempotency key.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="filtersJson">The JSON of the filters.</param>
    /// <param name="createdAt">The instant (UTC).</param>
    /// <returns>The export.</returns>
    public static AuditExport Queue(Guid tenantId, Guid? requestedBy, string? idempotencyKey, DateOnly from, DateOnly to, string? filtersJson, DateTime createdAt) =>
        new()
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            RequestedBy = requestedBy,
            IdempotencyKey = idempotencyKey,
            Status = StatusQueued,
            FromDate = from,
            ToDate = to,
            FiltersJson = filtersJson,
            CreatedAt = createdAt,
        };

    /// <summary>
    /// Starts building the package.
    /// </summary>
    public void Start() => Status = StatusRunning;

    /// <summary>
    /// Completes the export.
    /// </summary>
    /// <param name="package">What the package records.</param>
    /// <param name="at">The instant (UTC).</param>
    public void Complete(AuditPackageResult package, DateTime at)
    {
        ArgumentNullException.ThrowIfNull(package);

        Status = StatusCompleted;
        Path = package.Path;
        Sha256 = package.Sha256;
        Signature = package.Signature;
        EntriesCount = package.EntriesCount;
        FromSequence = package.FromSequence;
        ToSequence = package.ToSequence;
        StartHash = package.StartHash;
        EndHash = package.EndHash;
        VerificationOutcome = package.VerificationOutcome;
        CompletedAt = at;
    }

    /// <summary>
    /// Fails the export.
    /// </summary>
    /// <param name="error">The error.</param>
    /// <param name="at">The instant (UTC).</param>
    public void Fail(string error, DateTime at)
    {
        Status = StatusFailed;
        Error = error is { Length: > 1000 } ? error[..1000] : error;
        CompletedAt = at;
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
