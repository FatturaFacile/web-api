// <copyright file="ListMrpRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Handles <see cref="ListMrpRunsQuery"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListMrpRunsQueryHandler(IRepository<ManufacturingMrpRun> runs, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListMrpRunsQuery, GridResult<MrpRunDto>>
{
    private static readonly GridColumnMap<ManufacturingMrpRun> Columns = new GridColumnMap<ManufacturingMrpRun>()
        .Add("id", x => x.Id)
        .Add("run_number", x => x.RunNumber)
        .Add("status", x => x.Status)
        .Add("horizon_start_date", x => x.HorizonStartDate)
        .Add("horizon_end_date", x => x.HorizonEndDate)
        .Add("executed_at", x => x.ExecutedAt)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<MrpRunDto>> Handle(ListMrpRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MrpRunDto>> HandleCoreAsync(ListMrpRunsQuery request, CancellationToken cancellationToken)
    {
        var ordered = runs.Query().OrderByDescending(r => r.ExecutedAt).ThenByDescending(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<MrpRunDto>);
    }
}
