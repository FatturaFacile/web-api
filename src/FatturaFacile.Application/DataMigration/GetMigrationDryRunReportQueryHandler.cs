// <copyright file="GetMigrationDryRunReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DataMigration;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Handles <see cref="GetMigrationDryRunReportQuery"/>.</summary>
/// <param name="store">The jobs.</param>
/// <param name="errors">The problems.</param>
/// <param name="rows">The staged rows.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetMigrationDryRunReportQueryHandler(
    MigrationJobStore store,
    IRepository<MigrationValidationError> errors,
    IRepository<MigrationStagingRow> rows,
    Abstractions.IQueryExecutor executor,
    IMapper mapper) : IRequestHandler<GetMigrationDryRunReportQuery, MigrationDryRunReportDto>
{
    private const int Limit = 250;

    /// <inheritdoc/>
    public Task<MigrationDryRunReportDto> Handle(GetMigrationDryRunReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MigrationDryRunReportDto> HandleCoreAsync(GetMigrationDryRunReportQuery request, CancellationToken cancellationToken)
    {
        var job = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var jobId = job.Id;
        var problems = errors.Query().Where(e => e.MigrationJobId == jobId);
        var staged = rows.Query().Where(r => r.MigrationJobId == jobId);
        if (request.EntityType is { } entity)
        {
            problems = problems.Where(e => e.EntityType == entity);
            staged = staged.Where(r => r.EntityType == entity);
        }

        if (request.UnresolvedOnly)
        {
            problems = problems.Where(e => !e.IsResolved);
        }

        var found = await executor.ToListAsync(problems.OrderBy(e => e.RowIndex).ThenBy(e => e.Id).Take(Limit), cancellationToken).ConfigureAwait(false);
        var sample = await executor.ToListAsync(staged.OrderBy(r => r.RowIndex).Take(Limit), cancellationToken).ConfigureAwait(false);
        return new MigrationDryRunReportDto(
            mapper.Map<MigrationJobDto>(job),
            MigrationJson.Element(job.DryRunSummaryJson),
            [.. found.Select(mapper.Map<MigrationValidationErrorDto>)],
            [.. sample.Select(mapper.Map<MigrationStagingRowDto>)]);
    }
}
