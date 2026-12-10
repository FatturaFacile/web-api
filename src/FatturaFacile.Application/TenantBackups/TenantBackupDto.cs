// <copyright file="TenantBackupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// A backup as the API returns it (Laravel "TenantBackupResource").
/// </summary>
/// <param name="Id">The backup.</param>
/// <param name="Filename">The name of the archive.</param>
/// <param name="Status">The state of the backup.</param>
/// <param name="FileSizeBytes">The size of the stored archive.</param>
/// <param name="ErrorMessage">Why the backup failed.</param>
/// <param name="RequestedBy">The user who asked for the backup.</param>
/// <param name="CompletedAt">When the backup completed.</param>
/// <param name="CreatedAt">When the backup was requested.</param>
/// <param name="DownloadUrl">Where a completed backup can be downloaded.</param>
public sealed record TenantBackupDto(
    Guid Id,
    string Filename,
    string Status,
    long? FileSizeBytes,
    string? ErrorMessage,
    Guid? RequestedBy,
    DateTime? CompletedAt,
    DateTime? CreatedAt,
    string? DownloadUrl);
