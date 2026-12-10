// <copyright file="TenantRestoreService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Replaces the data of a tenant with the content of an archive (Laravel "TenantRestoreService::restoreArchive"): the archive is
/// verified, a safety snapshot of the current state is taken, the tenant is put in maintenance and the data is replaced.
/// </summary>
/// <param name="archive">The tenant data archive.</param>
/// <param name="backups">The backup service.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TenantRestoreService(ITenantDataArchive archive, TenantBackupService backups, IRepository<Tenant> tenants, IUnitOfWork unitOfWork)
{
    /// <summary>Restores a plain archive.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="userId">The user who asked for the restore.</param>
    /// <param name="plain">The plain ZIP.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was restored.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The archive is not valid, or the safety snapshot failed.</exception>
    public Task<TenantRestoreSummary> RestoreAsync(Guid tenantId, Guid? userId, byte[] plain, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plain);
        return RestoreCoreAsync(tenantId, userId, plain, cancellationToken);
    }

    private async Task<TenantRestoreSummary> RestoreCoreAsync(Guid tenantId, Guid? userId, byte[] plain, CancellationToken cancellationToken)
    {
        await archive.InspectAsync(tenantId, plain, cancellationToken).ConfigureAwait(false);
        var snapshot = await backups.SnapshotAsync(tenantId, userId, cancellationToken).ConfigureAwait(false);
        if (!snapshot.IsCompleted)
        {
            throw BackupErrors.SnapshotRefused();
        }

        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        await SetMaintenanceAsync(tenant, enabled: true, cancellationToken).ConfigureAwait(false);
        try
        {
            var summary = await archive.RestoreAsync(tenantId, plain, cancellationToken).ConfigureAwait(false);
            return summary.WithSafetyBackup(snapshot.Id);
        }
        finally
        {
            await SetMaintenanceAsync(tenant, enabled: false, CancellationToken.None).ConfigureAwait(false);
        }
    }

    private async Task SetMaintenanceAsync(Tenant? tenant, bool enabled, CancellationToken cancellationToken)
    {
        if (tenant is null)
        {
            return;
        }

        tenant.SetMaintenance(enabled);
        tenants.Update(tenant);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
