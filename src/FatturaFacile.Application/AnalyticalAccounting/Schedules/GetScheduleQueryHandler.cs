// <copyright file="GetScheduleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>Handles <see cref="GetScheduleQuery"/>.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="scheduleSteps">The steps of the schedules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetScheduleQueryHandler(IRepository<ApportionmentSchedule> schedules, IRepository<ApportionmentScheduleStep> scheduleSteps, IMapper mapper)
    : IRequestHandler<GetScheduleQuery, ScheduleDto>
{
    /// <inheritdoc/>
    public Task<ScheduleDto> Handle(GetScheduleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScheduleDto> HandleCoreAsync(GetScheduleQuery request, CancellationToken cancellationToken)
    {
        var schedule = await schedules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.ScheduleNotFound();
        var steps = await scheduleSteps.ListAsync(s => s.ApportionmentScheduleId == schedule.Id, cancellationToken).ConfigureAwait(false);
        return ScheduleDtoFactory.Create(mapper, schedule, steps);
    }
}
