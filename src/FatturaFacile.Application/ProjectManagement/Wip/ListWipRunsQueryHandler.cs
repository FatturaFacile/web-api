// <copyright file="ListWipRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.ProjectManagement.Recognition;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Wip;

/// <summary>Handles <see cref="ListWipRunsQuery"/>.</summary>
/// <param name="runs">The valuation runs.</param>
/// <param name="gridQuery">The grid runner.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListWipRunsQueryHandler(IRepository<PrjWipValuationRun> runs, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListWipRunsQuery, GridResult<WipRunDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<WipRunDto>> Handle(ListWipRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<WipRunDto>> HandleCoreAsync(ListWipRunsQuery request, CancellationToken cancellationToken)
    {
        var query = runs.Query();
        if (!string.IsNullOrEmpty(request.PeriodEndDate))
        {
            var day = DateOnly.ParseExact(request.PeriodEndDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            query = query.Where(r => r.PeriodEndDate == day);
        }

        if (!string.IsNullOrEmpty(request.ProjectId))
        {
            var project = Guid.Parse(request.ProjectId);
            query = query.Where(r => r.ProjectId == project);
        }

        var ordered = query.OrderByDescending(r => r.PeriodEndDate).ThenBy(r => r.ProjectId);
        var result = await gridQuery.ExecuteAsync(ordered, RecognitionListing.Runs, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<WipRunDto>);
    }
}
