// <copyright file="GetTenantBackupQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TenantBackups;
using MediatR;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Handles <see cref="GetTenantBackupQuery"/>: a backup of another tenant is a 404.
/// </summary>
/// <param name="backups">The backups.</param>
public sealed class GetTenantBackupQueryHandler(IRepository<TenantBackup> backups) : IRequestHandler<GetTenantBackupQuery, TenantBackupDto>
{
    /// <inheritdoc/>
    public Task<TenantBackupDto> Handle(GetTenantBackupQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<TenantBackupDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var backup = await backups.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BackupErrors.Missing();
        return TenantBackupPresenter.Present(backup);
    }
}
