// <copyright file="ListMrpRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.MrpPlanning.Common;
using FatturaFacile.Domain.MrpPlanning;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MrpPlanning.Runs;

/// <summary>Lists the runs, newest first.</summary>
/// <param name="runs">The runs.</param>
/// <param name="gridQuery">The gridQuery.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListMrpRunsQueryHandler(
    IRepository<MrpRunExecution> runs,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListMrpRunsQuery, GridResult<MrpRunDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<MrpRunDto>> Handle(ListMrpRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MrpRunDto>> HandleCoreAsync(ListMrpRunsQuery request, CancellationToken cancellationToken)
    {
        var selection = runs.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            selection = selection.Where(r => r.Status == request.Status);
        }

        var result = await gridQuery.ExecuteAsync(selection.OrderByDescending(r => r.StartedAt).ThenByDescending(r => r.Id), MrpRunListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<MrpRunDto>);
    }
}
