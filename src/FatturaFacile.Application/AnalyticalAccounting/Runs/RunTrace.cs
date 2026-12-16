// <copyright file="RunTrace.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>Loads the trace (steps and allocations) of a run.</summary>
/// <param name="runSteps">The steps of the runs.</param>
/// <param name="runAllocations">The allocations of the runs.</param>
public sealed class RunTrace(IRepository<ApportionmentRunStep> runSteps, IRepository<ApportionmentRunAllocation> runAllocations)
{
    /// <summary>Loads a run with its steps and allocations.</summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run with its trace.</returns>
    public Task<RunSnapshot> LoadAsync(ApportionmentRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return LoadCoreAsync(run, cancellationToken);
    }

    private async Task<RunSnapshot> LoadCoreAsync(ApportionmentRun run, CancellationToken cancellationToken)
    {
        var steps = await runSteps.ListAsync(s => s.ApportionmentRunId == run.Id, cancellationToken).ConfigureAwait(false);
        var allocations = await runAllocations.ListAsync(a => a.ApportionmentRunId == run.Id, cancellationToken).ConfigureAwait(false);
        return new RunSnapshot(run, steps, allocations);
    }
}
