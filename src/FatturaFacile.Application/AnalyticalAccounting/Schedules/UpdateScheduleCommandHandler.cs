// <copyright file="UpdateScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>Handles <see cref="UpdateScheduleCommand"/>.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="scheduleSteps">The steps of the schedules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateScheduleCommandHandler(IRepository<ApportionmentSchedule> schedules, IRepository<ApportionmentScheduleStep> scheduleSteps, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateScheduleCommand, ScheduleDto>
{
    /// <inheritdoc/>
    public Task<ScheduleDto> Handle(UpdateScheduleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScheduleDto> HandleCoreAsync(UpdateScheduleCommand request, CancellationToken cancellationToken)
    {
        var schedule = await schedules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.ScheduleNotFound();
        ScheduleRules.Apply(schedule, request);
        var previous = await scheduleSteps.ListAsync(s => s.ApportionmentScheduleId == schedule.Id, cancellationToken).ConfigureAwait(false);
        foreach (var step in previous)
        {
            scheduleSteps.Remove(step);
        }

        var steps = ScheduleRules.BuildSteps(schedule, request);
        foreach (var step in steps)
        {
            await scheduleSteps.AddAsync(step, cancellationToken).ConfigureAwait(false);
        }

        schedules.Update(schedule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ScheduleDtoFactory.Create(mapper, schedule, steps);
    }
}
