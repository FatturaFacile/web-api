// <copyright file="ListGrIrClosingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Handles <see cref="ListGrIrClosingsQuery"/>: the closings without their lines, newest period first.
/// </summary>
/// <param name="runs">The closings.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListGrIrClosingsQueryHandler(IRepository<GrIrClosingRun> runs, IGridQuery gridQuery)
    : IRequestHandler<ListGrIrClosingsQuery, GridResult<GrIrClosingRunDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<GrIrClosingRunDto>> Handle(ListGrIrClosingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<GrIrClosingRunDto>> HandleCoreAsync(ListGrIrClosingsQuery request, CancellationToken cancellationToken)
    {
        var ordered = runs.Query().OrderByDescending(r => r.PeriodKey).ThenBy(r => r.Id);
        var page = await gridQuery.ExecuteAsync(ordered, GrIrClosingListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(r => GrIrClosingPresenter.MapRun(r, lines: null));
    }
}
