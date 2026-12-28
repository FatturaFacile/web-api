// <copyright file="ListMigrationJobsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DataMigration;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Handles <see cref="ListMigrationJobsQuery"/>.</summary>
/// <param name="jobs">The jobs.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListMigrationJobsQueryHandler(IRepository<MigrationJob> jobs, IGridQuery grid, IMapper mapper) : IRequestHandler<ListMigrationJobsQuery, GridResult<MigrationJobDto>>
{
    private static readonly GridColumnMap<MigrationJob> Columns = new GridColumnMap<MigrationJob>()
        .Add("id", j => j.Id)
        .Add("status", j => j.Status)
        .Add("source_system", j => j.SourceSystem)
        .Add("total_rows", j => j.TotalRows)
        .Add("imported_rows", j => j.ImportedRows)
        .Add("error_rows", j => j.ErrorRows)
        .Add("created_at", j => j.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<MigrationJobDto>> Handle(ListMigrationJobsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MigrationJobDto>> HandleCoreAsync(ListMigrationJobsQuery request, CancellationToken cancellationToken)
    {
        var source = jobs.Query();
        if (request.Status is { } status)
        {
            source = source.Where(j => j.Status == status);
        }

        if (request.SourceSystem is { } system)
        {
            source = source.Where(j => j.SourceSystem == system);
        }

        if (request.LegalEntityId is { } company)
        {
            source = source.Where(j => j.CompanyId == company);
        }

        var result = await grid.ExecuteAsync(source.OrderByDescending(j => j.CreatedAt).ThenByDescending(j => j.Id), Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<MigrationJobDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<MigrationJobDto>([.. page.Items.Select(mapper.Map<MigrationJobDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
