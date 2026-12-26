// <copyright file="ListWorkflowCalendarsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Handles <see cref="ListWorkflowCalendarsQuery"/>.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="holidays">The holidays.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListWorkflowCalendarsQueryHandler(
    IRepository<WorkflowBusinessCalendar> calendars,
    IRepository<WorkflowCalendarHoliday> holidays,
    IGridQuery grid,
    IQueryExecutor executor,
    IMapper mapper)
    : IRequestHandler<ListWorkflowCalendarsQuery, GridResult<WorkflowCalendarDto>>
{
    private static readonly GridColumnMap<WorkflowBusinessCalendar> _columns = new GridColumnMap<WorkflowBusinessCalendar>()
        .Add("id", c => c.Id)
        .Add("name", c => c.Name)
        .Add("timezone", c => c.Timezone)
        .Add("is_default", c => c.IsDefault)
        .Add("created_at", c => c.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<WorkflowCalendarDto>> Handle(ListWorkflowCalendarsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<WorkflowCalendarDto>> HandleCoreAsync(ListWorkflowCalendarsQuery request, CancellationToken cancellationToken)
    {
        var ordered = calendars.Query().OrderByDescending(c => c.IsDefault).ThenBy(c => c.Name).ThenBy(c => c.Id);
        var result = await grid.ExecuteAsync(ordered, _columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);

        var counts = await executor
            .ToListAsync(holidays.Query().GroupBy(h => h.CalendarId).Select(g => new { Id = g.Key, Count = g.Count() }), cancellationToken)
            .ConfigureAwait(false);
        var byId = counts.ToDictionary(c => c.Id, c => c.Count);
        return result.Map(c => mapper.Map<WorkflowCalendarDto>(c) with { HolidaysCount = byId.GetValueOrDefault(c.Id) });
    }
}
