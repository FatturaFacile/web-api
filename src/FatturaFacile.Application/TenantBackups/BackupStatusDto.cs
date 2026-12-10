// <copyright file="BackupStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// The disaster recovery status of a tenant against the recovery point objective (Laravel "BackupStatusService").
/// </summary>
/// <param name="State">"never", "failing", "stale" or "ok".</param>
/// <param name="LastCompletedAt">When the last backup completed.</param>
/// <param name="LastCompletedSizeBytes">The size of the last completed backup.</param>
/// <param name="AgeHours">The hours since the last completed backup.</param>
/// <param name="LastFailedAt">When the last backup failed.</param>
/// <param name="LastError">Why the last backup failed.</param>
/// <param name="Pending">The backups waiting or being generated.</param>
/// <param name="CompletedCount">The completed backups.</param>
/// <param name="RpoHours">The recovery point objective.</param>
/// <param name="RtoMinutes">The recovery time objective.</param>
/// <param name="Retention">The completed backups kept.</param>
/// <param name="Encrypted">Whether the stored archives are encrypted.</param>
public sealed record BackupStatusDto(
    string State,
    DateTime? LastCompletedAt,
    long? LastCompletedSizeBytes,
    int? AgeHours,
    DateTime? LastFailedAt,
    string? LastError,
    int Pending,
    int CompletedCount,
    int RpoHours,
    int RtoMinutes,
    int Retention,
    bool Encrypted);
