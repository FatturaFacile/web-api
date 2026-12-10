// <copyright file="DownloadTenantBackupQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TenantBackups;
using MediatR;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Handles <see cref="DownloadTenantBackupQuery"/>: a backup that is not completed is a 409, one whose archive is gone a 404 with its
/// own code. The archive is encrypted at rest; the download is the plain ZIP.
/// </summary>
/// <param name="backups">The backups.</param>
/// <param name="service">The backup service.</param>
public sealed class DownloadTenantBackupQueryHandler(IRepository<TenantBackup> backups, TenantBackupService service)
    : IRequestHandler<DownloadTenantBackupQuery, BackupDownload>
{
    /// <inheritdoc/>
    public Task<BackupDownload> Handle(DownloadTenantBackupQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<BackupDownload> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var backup = await backups.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BackupErrors.Missing();
        if (!backup.IsCompleted)
        {
            throw new ConflictException(BackupErrors.NotReady, "The backup is not completed yet, so it cannot be downloaded.");
        }

        var plain = await service.ReadPlainAsync(backup, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(BackupErrors.FileMissing, "The backup archive is no longer available in storage.", parameters: null);
        var stamp = (backup.CompletedAt ?? backup.CreatedAt ?? DateTime.UnixEpoch).ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        return new BackupDownload($"backup-{stamp}.zip", plain);
    }
}
