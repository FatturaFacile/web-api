// <copyright file="CreateScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>Handles <see cref="CreateScheduleCommand"/>.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="scheduleSteps">The steps of the schedules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateScheduleCommandHandler(IRepository<ApportionmentSchedule> schedules, IRepository<ApportionmentScheduleStep> scheduleSteps, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateScheduleCommand, ScheduleDto>
{
    /// <inheritdoc/>
    public Task<ScheduleDto> Handle(CreateScheduleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScheduleDto> HandleCoreAsync(CreateScheduleCommand request, CancellationToken cancellationToken)
    {
        var schedule = new ApportionmentSchedule();
        ScheduleRules.Apply(schedule, request);
        var steps = ScheduleRules.BuildSteps(schedule, request);
        await schedules.AddAsync(schedule, cancellationToken).ConfigureAwait(false);
        foreach (var step in steps)
        {
            await scheduleSteps.AddAsync(step, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ScheduleDtoFactory.Create(mapper, schedule, steps);
    }
}
