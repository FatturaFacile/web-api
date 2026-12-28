// <copyright file="CommitMigrationJobCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DataMigration;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Handles <see cref="CommitMigrationJobCommand"/>.</summary>
/// <param name="store">The jobs.</param>
/// <param name="dryRun">The validation.</param>
/// <param name="rows">The staged rows.</param>
/// <param name="masterData">The master data writer.</param>
/// <param name="documents">The document writer.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CommitMigrationJobCommandHandler(
    MigrationJobStore store,
    MigrationDryRunService dryRun,
    IRepository<MigrationStagingRow> rows,
    MigrationMasterDataWriter masterData,
    MigrationDocumentWriter documents,
    Abstractions.IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CommitMigrationJobCommand, MigrationCommitDto>
{
    /// <inheritdoc/>
    public Task<MigrationCommitDto> Handle(CommitMigrationJobCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MigrationCommitDto> HandleCoreAsync(CommitMigrationJobCommand request, CancellationToken cancellationToken)
    {
        var job = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        MigrationJobStore.EnsureOpen(job);
        store.EnsureCompany(job);

        // The stored data may have changed since the last dry run, so it is always repeated.
        if (!(await dryRun.RunAsync(job, cancellationToken).ConfigureAwait(false)).DryRunPassed)
        {
            throw new BusinessRuleViolationException("data_migration_dry_run_required", "Run a dry run and correct every error before importing.");
        }

        // Claiming first makes a concurrent commit fail on the version.
        job.Status = MigrationJobStatuses.Completed;
        job.Version++;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        unitOfWork.DiscardChanges();

        var context = new MigrationWriteContext(job);
        var jobId = job.Id;
        var staged = (await rows.ListAsync(r => r.MigrationJobId == jobId, cancellationToken).ConfigureAwait(false)).OrderBy(r => r.RowIndex).ToList();
        var byEntity = staged.ToLookup(r => r.EntityType, r => new MigrationRow(r.Id, r.RowIndex, MigrationJson.Read<Dictionary<string, string>>(r.MappedJson)), StringComparer.Ordinal);
        foreach (var entity in MigrationEntities.All)
        {
            IReadOnlyList<MigrationRow> batch = [.. byEntity[entity]];
            await masterData.WriteAsync(context, entity, batch, cancellationToken).ConfigureAwait(false);
            await documents.WriteAsync(context, entity, batch, cancellationToken).ConfigureAwait(false);
        }

        unitOfWork.DiscardChanges();
        foreach (var row in staged)
        {
            row.IsImported = context.Imported.TryGetValue(row.Id, out var record);
            row.ImportedRecordId = row.IsImported ? record : null;
            rows.Update(row);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        unitOfWork.DiscardChanges();
        job = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        job.ImportedRows = context.Imported.Count;
        job.ManifestJson = MigrationJson.Serialize(context.Manifest);
        job.CompletedAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new MigrationCommitDto(mapper.Map<MigrationJobDto>(job), job.ImportedRows, context.Manifest.CreatedRecords.Count);
    }
}
