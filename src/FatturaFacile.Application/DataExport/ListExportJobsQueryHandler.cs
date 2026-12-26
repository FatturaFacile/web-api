// <copyright file="ListExportJobsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Lists the export history.</summary>
/// <param name="jobs">The exports.</param>
/// <param name="grid">The grid.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListExportJobsQueryHandler(IRepository<DataExportJob> jobs, IGridQuery grid, ExportJobPresenter presenter)
    : IRequestHandler<ListExportJobsQuery, GridResult<ExportJobDto>>
{
    private static readonly GridColumnMap<DataExportJob> Columns = new GridColumnMap<DataExportJob>()
        .Add("id", j => j.Id)
        .Add("dataset", j => j.Dataset)
        .Add("status", j => j.Status)
        .Add("file_name", j => j.FileName)
        .Add("created_at", j => j.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<ExportJobDto>> Handle(ListExportJobsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ExportJobDto>> HandleCoreAsync(ListExportJobsQuery request, CancellationToken cancellationToken)
    {
        var source = jobs.Query();
        if (request.Status is { } status)
        {
            source = source.Where(j => j.Status == status);
        }

        if (request.Dataset is { } dataset)
        {
            source = source.Where(j => j.Dataset == dataset);
        }

        var result = await grid.ExecuteAsync(source.OrderByDescending(j => j.CreatedAt).ThenByDescending(j => j.Id), Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<ExportJobDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<ExportJobDto>([.. page.Items.Select(presenter.Present)], page.Total, page.CurrentPage, page.PerPage));
    }
}
