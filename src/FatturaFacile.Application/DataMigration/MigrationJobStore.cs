// <copyright file="MigrationJobStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DataMigration;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Finds jobs of the caller and checks what may be done with them.</summary>
/// <param name="jobs">The jobs.</param>
/// <param name="company">The company scope of the caller.</param>
public sealed class MigrationJobStore(IRepository<MigrationJob> jobs, ICompanyBranchProvider company)
{
    /// <summary>Refuses to change a job that was already committed or rolled back.</summary>
    /// <param name="job">The job.</param>
    /// <exception cref="ConflictException">The job is closed.</exception>
    public static void EnsureOpen(MigrationJob job)
    {
        ArgumentNullException.ThrowIfNull(job);
        if (string.Equals(job.Status, MigrationJobStatuses.Completed, StringComparison.Ordinal) || string.Equals(job.Status, MigrationJobStatuses.RolledBack, StringComparison.Ordinal))
        {
            throw new ConflictException("data_migration_job_closed", "The migration job was already executed.");
        }
    }

    /// <summary>Gets a job; other tenants and companies see none.</summary>
    /// <param name="id">The job.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked job.</returns>
    /// <exception cref="EntityNotFoundException">No such job.</exception>
    public async Task<MigrationJob> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await jobs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
        ?? throw new EntityNotFoundException("data_migration_job_not_found", "The migration job does not exist.", parameters: null);

    /// <summary>Refuses to write or remove records from another company than the one of the job.</summary>
    /// <param name="job">The job.</param>
    /// <exception cref="ConflictException">The active company differs.</exception>
    public void EnsureCompany(MigrationJob job)
    {
        ArgumentNullException.ThrowIfNull(job);
        if (job.CompanyId != company.ActiveCompanyId)
        {
            throw new ConflictException("data_migration_company_mismatch", "Select the company the file was uploaded for.");
        }
    }
}
