// <copyright file="ListHolidayCalendarsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="ListHolidayCalendarsQuery"/>.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListHolidayCalendarsQueryHandler(IRepository<LmHolidayCalendar> calendars, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListHolidayCalendarsQuery, GridResult<LmHolidayCalendarDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<LmHolidayCalendarDto>> Handle(ListHolidayCalendarsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<LmHolidayCalendarDto>> HandleCoreAsync(ListHolidayCalendarsQuery request, CancellationToken cancellationToken)
    {
        var query = calendars.Query();
        if (!string.IsNullOrEmpty(request.Country))
        {
            var country = request.Country.ToUpperInvariant();
            query = query.Where(x => x.Country == country);
        }

        if (request.Year is { } year)
        {
            query = query.Where(x => x.Year == year);
        }

        if (!string.IsNullOrEmpty(request.CantonOrProvinceCode))
        {
            var canton = request.CantonOrProvinceCode.ToUpperInvariant();
            query = query.Where(x => x.CantonOrProvinceCode == canton);
        }

        var ordered = query.OrderByDescending(x => x.Year).ThenBy(x => x.Country).ThenBy(x => x.Code);
        var result = await gridQuery.ExecuteAsync(ordered, LmListing.HolidayCalendars, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<LmHolidayCalendarDto>);
    }
}
