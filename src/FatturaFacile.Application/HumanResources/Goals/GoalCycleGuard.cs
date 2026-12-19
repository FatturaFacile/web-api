// <copyright file="GoalCycleGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Finds the cycle of a goal and refuses to touch the goals of a closed cycle.</summary>
/// <param name="cycles">The goal cycles.</param>
public sealed class GoalCycleGuard(IRepository<GoalCycle> cycles)
{
    /// <summary>Gets the cycle and checks that it is not closed.</summary>
    /// <param name="cycleId">The cycle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open cycle.</returns>
    public Task<GoalCycle> RequireOpenAsync(Guid cycleId, CancellationToken cancellationToken) => RequireOpenCoreAsync(cycleId, cancellationToken);

    private async Task<GoalCycle> RequireOpenCoreAsync(Guid cycleId, CancellationToken cancellationToken)
    {
        var cycle = await cycles.GetByIdAsync(cycleId, cancellationToken).ConfigureAwait(false) ?? throw GoalErrors.CycleNotFound();
        return string.Equals(cycle.Status, GoalCycleStatuses.Closed, StringComparison.Ordinal) ? throw GoalErrors.CycleClosed() : cycle;
    }
}
