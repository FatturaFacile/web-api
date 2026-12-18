// <copyright file="ListMealBookingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeClockDetails;

/// <summary>Handles <see cref="ListMealBookingsQuery"/>: everyone sees the own meals, the owners and administrators those of the others.</summary>
/// <param name="actors">The actors.</param>
/// <param name="meals">The meal bookings.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListMealBookingsQueryHandler(TimeActors actors, IRepository<MealBooking> meals, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListMealBookingsQuery, GridResult<MealBookingDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<MealBookingDto>> Handle(ListMealBookingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MealBookingDto>> HandleCoreAsync(ListMealBookingsQuery request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId ?? actors.RequireUserId();
        await actors.EnsureCanReachAsync(employeeId, cancellationToken).ConfigureAwait(false);
        var from = request.From!.Value;
        var to = request.To!.Value;
        var query = meals.Query().Where(x => x.UserId == employeeId && x.MealDate >= from && x.MealDate <= to).OrderBy(x => x.MealDate).ThenBy(x => x.OccurredAt).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(query, TimeReportListing.Meals, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<MealBookingDto>);
    }
}
