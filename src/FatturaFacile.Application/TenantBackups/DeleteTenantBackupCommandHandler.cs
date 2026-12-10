// <copyright file="DeleteTenantBackupCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TenantBackups;
using MediatR;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Handles <see cref="DeleteTenantBackupCommand"/>.
/// </summary>
/// <param name="backups">The backups.</param>
/// <param name="service">The backup service.</param>
public sealed class DeleteTenantBackupCommandHandler(IRepository<TenantBackup> backups, TenantBackupService service)
    : IRequestHandler<DeleteTenantBackupCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteTenantBackupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var backup = await backups.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BackupErrors.Missing();
        if (string.Equals(backup.Status, TenantBackupStatuses.Processing, StringComparison.Ordinal))
        {
            throw new ConflictException(BackupErrors.InProgress, "The backup is being generated and cannot be deleted yet.");
        }

        await service.DeleteAsync(backup, cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
