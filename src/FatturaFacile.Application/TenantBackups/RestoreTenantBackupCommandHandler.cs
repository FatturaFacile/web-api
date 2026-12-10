// <copyright file="RestoreTenantBackupCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TenantBackups;
using MediatR;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Handles <see cref="RestoreTenantBackupCommand"/>: a backup that is not completed is a 409, an archive that is gone or cannot be
/// read a 422.
/// </summary>
/// <param name="backups">The backups.</param>
/// <param name="service">The backup service.</param>
/// <param name="restore">The restore service.</param>
/// <param name="tenant">The current company.</param>
/// <param name="user">The signed-in user.</param>
public sealed class RestoreTenantBackupCommandHandler(
    IRepository<TenantBackup> backups,
    TenantBackupService service,
    TenantRestoreService restore,
    ITenantProvider tenant,
    ICurrentUserService user) : IRequestHandler<RestoreTenantBackupCommand, TenantRestoreSummary>
{
    /// <inheritdoc/>
    public Task<TenantRestoreSummary> Handle(RestoreTenantBackupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<TenantRestoreSummary> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId ?? throw new UnauthenticatedException();
        var backup = await backups.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BackupErrors.Missing();
        if (!backup.IsCompleted)
        {
            throw new ConflictException(BackupErrors.NotRestorable, "Only a completed backup can be restored.");
        }

        var plain = await service.ReadPlainAsync(backup, cancellationToken).ConfigureAwait(false)
            ?? throw BackupErrors.Invalid(BackupErrors.FileMissing, "The backup archive is no longer available in storage.");
        return await restore.RestoreAsync(tenantId, user.UserId, plain, cancellationToken).ConfigureAwait(false);
    }
}
