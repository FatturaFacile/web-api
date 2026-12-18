// <copyright file="ListRpLocalHolidaysQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="ListRpLocalHolidaysQuery"/>.</summary>
/// <param name="holidays">The holidays.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRpLocalHolidaysQueryHandler(
    IRepository<RpLocalHoliday> holidays,
    IGridQuery gridQuery,
    IMapper mapper) : IRequestHandler<ListRpLocalHolidaysQuery, GridResult<RpLocalHolidayDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RpLocalHolidayDto>> Handle(ListRpLocalHolidaysQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RpLocalHolidayDto>> HandleCoreAsync(ListRpLocalHolidaysQuery request, CancellationToken cancellationToken)
    {
        var ordered = holidays.Query()
            .OrderBy(h => h.Country).ThenBy(h => h.RegionCode).ThenBy(h => h.Month).ThenBy(h => h.Day).ThenBy(h => h.Id);
        var result = await gridQuery.ExecuteAsync(ordered, RpLocalHolidayColumns.Map, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<RpLocalHolidayDto>);
    }
}
