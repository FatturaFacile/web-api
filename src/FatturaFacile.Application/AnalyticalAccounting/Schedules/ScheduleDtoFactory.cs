// <copyright file="ScheduleDtoFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>Builds the representation of a schedule together with its steps.</summary>
public static class ScheduleDtoFactory
{
    /// <summary>Maps a schedule and its steps.</summary>
    /// <param name="mapper">The mapper.</param>
    /// <param name="schedule">The schedule.</param>
    /// <param name="steps">The steps of the schedule, in any order.</param>
    /// <returns>The schedule with its steps by position.</returns>
    public static ScheduleDto Create(IMapper mapper, ApportionmentSchedule schedule, IEnumerable<ApportionmentScheduleStep> steps)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        ArgumentNullException.ThrowIfNull(schedule);
        ArgumentNullException.ThrowIfNull(steps);
        return mapper.Map<ScheduleDto>(schedule) with
        {
            Steps = [.. steps.OrderBy(s => s.StepOrder).Select(mapper.Map<ScheduleStepDto>)],
        };
    }
}
