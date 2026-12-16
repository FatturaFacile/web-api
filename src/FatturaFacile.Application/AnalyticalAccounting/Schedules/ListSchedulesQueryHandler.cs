// <copyright file="ListSchedulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>Handles <see cref="ListSchedulesQuery"/>.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="scheduleSteps">The steps of the schedules.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSchedulesQueryHandler(IRepository<ApportionmentSchedule> schedules, IRepository<ApportionmentScheduleStep> scheduleSteps, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListSchedulesQuery, GridResult<ScheduleDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ScheduleDto>> Handle(ListSchedulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ScheduleDto>> HandleCoreAsync(ListSchedulesQuery request, CancellationToken cancellationToken)
    {
        var selection = schedules.Query().OrderBy(s => s.Name);
        var result = await gridQuery.ExecuteAsync(selection, ScheduleListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } paged)
        {
            return result.Map(schedule => ScheduleDtoFactory.Create(mapper, schedule, []));
        }

        var ids = paged.Items.Select(s => s.Id).ToList();
        var steps = await scheduleSteps.ListAsync(s => ids.Contains(s.ApportionmentScheduleId), cancellationToken).ConfigureAwait(false);
        var byScheduleId = steps.ToLookup(s => s.ApportionmentScheduleId);
        return result.Map(schedule => ScheduleDtoFactory.Create(mapper, schedule, byScheduleId[schedule.Id]));
    }
}
