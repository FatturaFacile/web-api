// <copyright file="ListTimesheetsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Timesheets;

/// <summary>Handles <see cref="ListTimesheetsQuery"/>.</summary>
/// <param name="timesheets">The timesheets.</param>
/// <param name="views">The views.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListTimesheetsQueryHandler(IRepository<Timesheet> timesheets, TimesheetViews views, IGridQuery gridQuery)
    : IRequestHandler<ListTimesheetsQuery, GridResult<TimesheetDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TimesheetDto>> Handle(ListTimesheetsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TimesheetDto>> HandleCoreAsync(ListTimesheetsQuery request, CancellationToken cancellationToken)
    {
        var ordered = timesheets.Query().OrderByDescending(x => x.WorkDate).ThenByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, TimesheetListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var shown = await views.ViewAsync([.. result.Page?.Items ?? []], cancellationToken).ConfigureAwait(false);
        return result.Map(x => shown[x.Id]);
    }
}
