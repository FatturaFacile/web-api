// <copyright file="ListWorkflowHolidaysQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Handles <see cref="ListWorkflowHolidaysQuery"/>.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="holidays">The holidays.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListWorkflowHolidaysQueryHandler(
    IRepository<WorkflowBusinessCalendar> calendars,
    IRepository<WorkflowCalendarHoliday> holidays,
    IMapper mapper)
    : IRequestHandler<ListWorkflowHolidaysQuery, IReadOnlyList<WorkflowHolidayDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<WorkflowHolidayDto>> Handle(ListWorkflowHolidaysQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<WorkflowHolidayDto>> HandleCoreAsync(ListWorkflowHolidaysQuery request, CancellationToken cancellationToken)
    {
        var id = request.CalendarId;
        if (!await calendars.AnyAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw WorkflowErrors.CalendarNotFound();
        }

        var rows = await holidays.ListAsync(h => h.CalendarId == id, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Where(h => request.Year is not { } year || h.HolidayDate.Year == year)
                .OrderBy(h => h.HolidayDate)
                .Select(mapper.Map<WorkflowHolidayDto>),
        ];
    }
}
