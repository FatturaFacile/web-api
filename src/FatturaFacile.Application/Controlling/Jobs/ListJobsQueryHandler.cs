// <copyright file="ListJobsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>Handles <see cref="ListJobsQuery"/>.</summary>
/// <param name="jobs">The jobs.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListJobsQueryHandler(IRepository<ControllingJob> jobs, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListJobsQuery, GridResult<JobDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<JobDto>> Handle(ListJobsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<JobDto>> HandleCoreAsync(ListJobsQuery request, CancellationToken cancellationToken)
    {
        var selection = request.Filter.Apply(jobs.Query()).OrderBy(j => j.Code);
        var result = await gridQuery.ExecuteAsync(selection, JobListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<JobDto>);
    }
}
