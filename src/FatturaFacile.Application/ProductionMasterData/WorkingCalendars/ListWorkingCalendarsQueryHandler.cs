// <copyright file="ListWorkingCalendarsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Lists the working calendars.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="store">The calendar parts.</param>
public sealed class ListWorkingCalendarsQueryHandler(IRepository<ManufacturingWorkingCalendar> calendars, IGridQuery gridQuery, WorkingCalendarStore store)
    : IRequestHandler<ListWorkingCalendarsQuery, GridResult<WorkingCalendarDto>>
{
    private static readonly GridColumnMap<ManufacturingWorkingCalendar> Columns = new GridColumnMap<ManufacturingWorkingCalendar>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("country_code", x => x.CountryCode)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<WorkingCalendarDto>> Handle(ListWorkingCalendarsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<WorkingCalendarDto>> HandleCoreAsync(ListWorkingCalendarsQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(calendars.Query().OrderBy(c => c.Code), Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<ManufacturingWorkingCalendar> rows = result.IsValues ? [] : [.. result.Page!.Items];
        var views = (await store.DescribeAsync(rows, cancellationToken).ConfigureAwait(false)).ToDictionary(v => v.Id);
        return result.Map(calendar => views[calendar.Id]);
    }
}
