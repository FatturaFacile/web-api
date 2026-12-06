// <copyright file="RetentionRunLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The log of one retention purge run (table "privacy_retention_run_logs").
/// </summary>
/// <param name="startedAt">The start of the run (UTC).</param>
/// <param name="dryRun">Whether the run only counts what it would do.</param>
public sealed class RetentionRunLog(DateTime startedAt, bool dryRun) : BaseEnterpriseEntity, ITenantEntity
{
    private readonly List<RetentionRunDetail> _details = [];

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the run only counted.
    /// </summary>
    public bool DryRun { get; } = dryRun;

    /// <summary>
    /// Gets the rows evaluated.
    /// </summary>
    public int EvaluatedCount { get; private set; }

    /// <summary>
    /// Gets the rows deleted by hard-delete rules.
    /// </summary>
    public int PurgedCount { get; private set; }

    /// <summary>
    /// Gets the rows anonymized.
    /// </summary>
    public int AnonymizedCount { get; private set; }

    /// <summary>
    /// Gets the rows kept because of a statutory retention duty.
    /// </summary>
    public int StatutorySkippedCount { get; private set; }

    /// <summary>
    /// Gets the outcome per rule.
    /// </summary>
    public IReadOnlyList<RetentionRunDetail> Details => _details.AsReadOnly();

    /// <summary>
    /// Gets the start of the run.
    /// </summary>
    public DateTime StartedAt { get; } = startedAt;

    /// <summary>
    /// Gets the end of the run.
    /// </summary>
    public DateTime? FinishedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Closes the run with its totals.
    /// </summary>
    /// <param name="finishedAt">The end of the run (UTC).</param>
    /// <param name="purged">The rows deleted.</param>
    /// <param name="anonymized">The rows anonymized.</param>
    /// <param name="details">The outcome per rule; the evaluated and skipped totals are summed from it.</param>
    public void Complete(DateTime finishedAt, int purged, int anonymized, IEnumerable<RetentionRunDetail> details)
    {
        ArgumentNullException.ThrowIfNull(details);
        _details.Clear();
        _details.AddRange(details);
        EvaluatedCount = _details.Sum(d => d.Evaluated);
        StatutorySkippedCount = _details.Sum(d => d.StatutorySkipped);
        PurgedCount = purged;
        AnonymizedCount = anonymized;
        FinishedAt = finishedAt;
    }
}
