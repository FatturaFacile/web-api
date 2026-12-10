// <copyright file="TenantBackupPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TenantBackups;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Builds the views of the backups.
/// </summary>
public static class TenantBackupPresenter
{
    /// <summary>The route of the download of a backup, with the placeholder of the identifier.</summary>
    public const string DownloadRoute = "/api/v1/system/backups/{0}/download";

    /// <summary>Builds the view of a backup.</summary>
    /// <param name="backup">The backup.</param>
    /// <returns>The view.</returns>
    public static TenantBackupDto Present(TenantBackup backup)
    {
        ArgumentNullException.ThrowIfNull(backup);
        return new TenantBackupDto(
            backup.Id,
            backup.Filename,
            backup.Status,
            backup.FileSizeBytes,
            backup.ErrorMessage,
            backup.UserId,
            backup.CompletedAt,
            backup.CreatedAt,
            backup.IsCompleted ? string.Format(System.Globalization.CultureInfo.InvariantCulture, DownloadRoute, backup.Id) : null);
    }
}
