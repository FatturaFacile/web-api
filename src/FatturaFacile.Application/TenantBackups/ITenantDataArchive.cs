// <copyright file="ITenantDataArchive.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Exports everything that belongs to one tenant into a signed ZIP archive and replaces the tenant data with the content of one
/// (Laravel "TenantBackupService" and "TenantRestoreService").
/// </summary>
public interface ITenantDataArchive
{
    /// <summary>
    /// Builds the plain archive: "data.json" with every row of every tenant table, "manifest.json" with the row counts and the
    /// SHA-256 of the data, and "manifest.sig" with the server signature of the manifest.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ZIP.</returns>
    public Task<byte[]> CreateAsync(Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// Verifies an archive without changing anything: signature, manifest, tenant, checksum, tables and row counts.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="archive">The plain ZIP.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the archive is valid.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The archive is not valid for the tenant.</exception>
    public Task InspectAsync(Guid tenantId, ReadOnlyMemory<byte> archive, CancellationToken cancellationToken);

    /// <summary>
    /// Replaces the data of a tenant with the content of a plain archive, in one database transaction. The archive is fully verified
    /// before anything is deleted.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="archive">The plain ZIP.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was restored.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The archive is not valid for the tenant.</exception>
    public Task<TenantRestoreSummary> RestoreAsync(Guid tenantId, ReadOnlyMemory<byte> archive, CancellationToken cancellationToken);
}
