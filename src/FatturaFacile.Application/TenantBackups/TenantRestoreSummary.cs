// <copyright file="TenantRestoreSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// What a restore did (Laravel "TenantRestoreService::restoreArchive" summary).
/// </summary>
/// <param name="Tables">The tables that were replaced.</param>
/// <param name="Rows">The rows that were inserted.</param>
/// <param name="SkippedRows">The rows of the archive that were not restored.</param>
/// <param name="Files">The files that were restored.</param>
/// <param name="Recalculated">The derived figures that were recalculated.</param>
/// <param name="SafetyBackupId">The safety snapshot taken before the restore.</param>
public sealed record TenantRestoreSummary(int Tables, int Rows, int SkippedRows, int Files, int Recalculated, Guid? SafetyBackupId)
{
    /// <summary>Gets a copy that names the safety snapshot taken before the restore.</summary>
    /// <param name="safetyBackupId">The snapshot.</param>
    /// <returns>The summary with the snapshot.</returns>
    public TenantRestoreSummary WithSafetyBackup(Guid safetyBackupId) => this with { SafetyBackupId = safetyBackupId };
}
