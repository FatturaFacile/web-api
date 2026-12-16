// <copyright file="RunDtoFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>Builds the representation of a run together with its trace.</summary>
public static class RunDtoFactory
{
    /// <summary>Maps a run with its steps and allocations.</summary>
    /// <param name="mapper">The mapper.</param>
    /// <param name="snapshot">The run with its trace.</param>
    /// <returns>The run with its steps by position and its allocations by step.</returns>
    public static RunDto Create(IMapper mapper, RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        ArgumentNullException.ThrowIfNull(snapshot);
        return mapper.Map<RunDto>(snapshot.Run) with
        {
            Steps = [.. snapshot.Steps.OrderBy(s => s.StepOrder).Select(mapper.Map<RunStepDto>)],
            Allocations = [.. snapshot.Allocations.OrderBy(a => a.StepOrder).ThenBy(a => a.Id).Select(mapper.Map<RunAllocationDto>)],
        };
    }
}
