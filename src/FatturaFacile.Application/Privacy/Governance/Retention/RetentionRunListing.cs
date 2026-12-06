// <copyright file="RetentionRunListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Application.Privacy.Governance.Retention;

/// <summary>
/// Listing rules of the retention run logs: the grid columns.
/// </summary>
public static class RetentionRunListing
{
    /// <summary>
    /// Gets the grid columns (the stored attributes).
    /// </summary>
    public static GridColumnMap<RetentionRunLog> Columns { get; } = new GridColumnMap<RetentionRunLog>()
        .Add("id", r => r.Id)
        .Add("dry_run", r => r.DryRun)
        .Add("evaluated_count", r => r.EvaluatedCount)
        .Add("purged_count", r => r.PurgedCount)
        .Add("anonymized_count", r => r.AnonymizedCount)
        .Add("statutory_skipped_count", r => r.StatutorySkippedCount)
        .Add("started_at", r => r.StartedAt)
        .Add("finished_at", r => r.FinishedAt)
        .Add("created_at", r => r.CreatedAt);
}
