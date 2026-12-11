// <copyright file="RunDueCycleCountPlansCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Handles <see cref="RunDueCycleCountPlansCommand"/> (the legacy "CycleCountPlanService::runDue"): plans that cannot run (previous
/// count still open, nothing in scope) are skipped. The result is the number of sessions opened.
/// </summary>
/// <param name="plans">The cycle count plans.</param>
/// <param name="runner">The plan runner.</param>
/// <param name="clock">The clock.</param>
public sealed class RunDueCycleCountPlansCommandHandler(IRepository<CycleCountPlan> plans, CycleCountPlanRunner runner, IDateTimeProvider clock)
    : IRequestHandler<RunDueCycleCountPlansCommand, int>
{
    /// <inheritdoc/>
    public Task<int> Handle(RunDueCycleCountPlansCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<int> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var due = await plans.ListAsync(p => p.IsActive && (p.NextRunOn == null || p.NextRunOn <= today), cancellationToken).ConfigureAwait(false);
        var opened = 0;
        foreach (var plan in due.OrderBy(p => p.Id))
        {
            if (await runner.TryRunAsync(plan, cancellationToken).ConfigureAwait(false))
            {
                opened++;
            }
        }

        return opened;
    }
}
