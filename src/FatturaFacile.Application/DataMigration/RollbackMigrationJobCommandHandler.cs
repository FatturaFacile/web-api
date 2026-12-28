// <copyright file="RollbackMigrationJobCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DataMigration;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Handles <see cref="RollbackMigrationJobCommand"/>.</summary>
/// <param name="store">The jobs.</param>
/// <param name="rows">The staged rows.</param>
/// <param name="rollback">The removal.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RollbackMigrationJobCommandHandler(
    MigrationJobStore store,
    IRepository<MigrationStagingRow> rows,
    MigrationRollbackService rollback,
    Abstractions.IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<RollbackMigrationJobCommand, MigrationRollbackDto>
{
    /// <inheritdoc/>
    public Task<MigrationRollbackDto> Handle(RollbackMigrationJobCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MigrationRollbackDto> HandleCoreAsync(RollbackMigrationJobCommand request, CancellationToken cancellationToken)
    {
        var job = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(job.Status, MigrationJobStatuses.Completed, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException("data_migration_rollback_only_completed", "Only a completed migration can be rolled back.");
        }

        store.EnsureCompany(job);
        var manifest = MigrationJson.Read<MigrationManifest>(job.ManifestJson);
        job.Status = MigrationJobStatuses.RolledBack;
        job.RolledBackAt = clock.UtcNow;
        job.ImportedRows = 0;
        job.Version++;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        unitOfWork.DiscardChanges();

        var reverted = await rollback.RevertAsync(manifest, cancellationToken).ConfigureAwait(false);
        var jobId = job.Id;
        foreach (var row in await rows.ListAsync(r => r.MigrationJobId == jobId && r.IsImported, cancellationToken).ConfigureAwait(false))
        {
            row.IsImported = false;
            row.ImportedRecordId = null;
            rows.Update(row);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new MigrationRollbackDto(mapper.Map<MigrationJobDto>(job), reverted);
    }
}
