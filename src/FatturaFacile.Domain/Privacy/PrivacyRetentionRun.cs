// <copyright file="PrivacyRetentionRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The execution of a retention policy, dry or real (table "privacy_retention_runs").
/// </summary>
/// <param name="entryKey">The key of the registered table.</param>
/// <param name="dryRun">Whether the rows were only counted.</param>
/// <param name="startedAt">When the run started (UTC).</param>
public sealed class PrivacyRetentionRun(string entryKey, bool dryRun, DateTime startedAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the policy that ran.
    /// </summary>
    public Guid? PolicyId { get; private set; }

    /// <summary>
    /// Gets the key of the registered table.
    /// </summary>
    public string EntryKey { get; } = entryKey;

    /// <summary>
    /// Gets a value indicating whether the rows were only counted.
    /// </summary>
    public bool DryRun { get; } = dryRun;

    /// <summary>
    /// Gets the rows older than the cutoff.
    /// </summary>
    public int MatchedCount { get; private set; }

    /// <summary>
    /// Gets the rows anonymised.
    /// </summary>
    public int ProcessedCount { get; private set; }

    /// <summary>
    /// Gets the outcome, one of <see cref="PrivacyRetentionRunStatuses"/>.
    /// </summary>
    public string Status { get; private set; } = PrivacyRetentionRunStatuses.Completed;

    /// <summary>
    /// Gets when the run started.
    /// </summary>
    public DateTime StartedAt { get; } = startedAt;

    /// <summary>
    /// Gets when the run finished.
    /// </summary>
    public DateTime? FinishedAt { get; private set; }

    /// <summary>
    /// Gets the details of the run (a JSON object).
    /// </summary>
    public JsonElement? Details { get; private set; }

    /// <summary>
    /// Gets the user that triggered the run.
    /// </summary>
    public Guid? TriggeredBy { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the outcome of the run.
    /// </summary>
    /// <param name="policyId">The policy.</param>
    /// <param name="matched">The rows older than the cutoff.</param>
    /// <param name="processed">The rows anonymised.</param>
    /// <param name="status">The outcome.</param>
    /// <param name="finishedAt">When the run finished (UTC).</param>
    /// <param name="details">The details.</param>
    /// <param name="triggeredBy">The triggering user.</param>
    public void Finish(Guid policyId, int matched, int processed, string status, DateTime finishedAt, JsonElement details, Guid? triggeredBy)
    {
        PolicyId = policyId;
        MatchedCount = matched;
        ProcessedCount = processed;
        Status = status;
        FinishedAt = finishedAt;
        Details = details;
        TriggeredBy = triggeredBy;
    }
}
