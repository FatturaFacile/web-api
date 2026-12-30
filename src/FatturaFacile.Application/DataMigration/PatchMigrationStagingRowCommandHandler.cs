// <copyright file="PatchMigrationStagingRowCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.DataMigration;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Handles <see cref="PatchMigrationStagingRowCommand"/>.</summary>
/// <param name="store">The jobs.</param>
/// <param name="rows">The staged rows.</param>
/// <param name="errors">The problems.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PatchMigrationStagingRowCommandHandler(MigrationJobStore store, IRepository<MigrationStagingRow> rows, IRepository<MigrationValidationError> errors, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<PatchMigrationStagingRowCommand, MigrationStagingRowDto>
{
    /// <inheritdoc/>
    public Task<MigrationStagingRowDto> Handle(PatchMigrationStagingRowCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MigrationStagingRowDto> HandleCoreAsync(PatchMigrationStagingRowCommand request, CancellationToken cancellationToken)
    {
        var job = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        MigrationJobStore.EnsureOpen(job);
        var jobId = job.Id;
        var row = await rows.GetByIdAsync(request.RowId, cancellationToken).ConfigureAwait(false);
        if (row is null || row.MigrationJobId != jobId)
        {
            throw new EntityNotFoundException("data_migration_row_not_found", "The staged row does not exist.", parameters: null);
        }

        var fields = MigrationSchema.Of(row.EntityType).Select(f => f.Field).ToHashSet(StringComparer.Ordinal);
        if (request.Values!.Keys.FirstOrDefault(k => !fields.Contains(k)) is { } unknown)
        {
            throw RequestValidationException.ForField("values." + unknown, "The field does not belong to the entity.");
        }

        var metadata = MigrationJson.Read<MigrationMetadata>(job.MetadataJson);
        _ = metadata.MappingsByEntity.TryGetValue(row.EntityType, out var mapping);
        var raw = MigrationJson.Read<Dictionary<string, string>>(row.RawJson);
        var mapped = MigrationJson.Read<Dictionary<string, string>>(row.MappedJson);
        foreach (var (field, value) in request.Values)
        {
            var column = mapping?.GetValueOrDefault(field)?.SourceColumn;
            raw[column is { Length: > 0 } ? column : field] = value ?? string.Empty;
            mapped[field] = value ?? string.Empty;
        }

        row.RawJson = MigrationJson.Serialize(raw);
        row.MappedJson = MigrationJson.Serialize(mapped);
        row.IsValid = false;
        var index = row.RowIndex;
        var changed = request.Values.Keys.ToList();
        foreach (var error in await errors.ListAsync(e => e.MigrationJobId == jobId && e.RowIndex == index && changed.Contains(e.FieldName), cancellationToken).ConfigureAwait(false))
        {
            error.IsResolved = true;
            errors.Update(error);
        }

        // The corrected row has to pass a new dry run.
        job.DryRunPassed = false;
        job.Status = MigrationJobStatuses.Mapped;
        job.Version++;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MigrationStagingRowDto>(row);
    }
}
