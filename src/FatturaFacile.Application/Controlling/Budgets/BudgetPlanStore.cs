// <copyright file="BudgetPlanStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Reads and creates budget plans and their lines. The repositories only see the rows of the tenant.</summary>
/// <param name="plans">The plans.</param>
/// <param name="lines">The lines.</param>
/// <param name="mapper">The mapper.</param>
public sealed class BudgetPlanStore(IRepository<ControllingBudgetPlan> plans, IRepository<ControllingBudgetLine> lines, IMapper mapper)
{
    /// <summary>Gets a plan.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored plan.</returns>
    /// <exception cref="EntityNotFoundException">The plan does not exist in the tenant.</exception>
    public async Task<ControllingBudgetPlan> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await plans.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ControllingErrors.BudgetPlanNotFound();

    /// <summary>Gets the lines of a plan in creation order.</summary>
    /// <param name="planId">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<ControllingBudgetLine>> LinesAsync(Guid planId, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(l => l.PlanId == planId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(l => l.Id)];
    }

    /// <summary>Tells whether another plan already has the code.</summary>
    /// <param name="code">The code.</param>
    /// <param name="exceptId">The plan being changed, which may keep its own code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the code is taken.</returns>
    public Task<bool> CodeTakenAsync(string code, Guid? exceptId, CancellationToken cancellationToken) =>
        plans.AnyAsync(p => p.Code == code && (exceptId == null || p.Id != exceptId), cancellationToken);

    /// <summary>Adds a draft plan with the next version of its year and type; nothing is saved yet.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the plan is added.</returns>
    public Task AddAsync(ControllingBudgetPlan plan, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return AddCoreAsync(plan, cancellationToken);
    }

    /// <summary>Adds a line; nothing is saved yet.</summary>
    /// <param name="line">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the line is added.</returns>
    public Task AddLineAsync(ControllingBudgetLine line, CancellationToken cancellationToken) =>
        lines.AddAsync(line, cancellationToken);

    /// <summary>Gives a plan with its number of lines.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan with the count.</returns>
    public Task<BudgetPlanDto> CountedAsync(ControllingBudgetPlan plan, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return CountedCoreAsync(plan, cancellationToken);
    }

    /// <summary>Gives a plan with its lines.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan with its lines.</returns>
    public Task<BudgetPlanDto> DetailAsync(ControllingBudgetPlan plan, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return DetailCoreAsync(plan, cancellationToken);
    }

    private async Task<BudgetPlanDto> CountedCoreAsync(ControllingBudgetPlan plan, CancellationToken cancellationToken)
    {
        var count = await lines.CountAsync(l => l.PlanId == plan.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<BudgetPlanDto>(plan) with { LinesCount = count };
    }

    private async Task<BudgetPlanDto> DetailCoreAsync(ControllingBudgetPlan plan, CancellationToken cancellationToken)
    {
        var rows = await LinesAsync(plan.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<BudgetPlanDto>(plan) with { Lines = [.. rows.Select(mapper.Map<BudgetLineDto>)] };
    }

    private async Task AddCoreAsync(ControllingBudgetPlan plan, CancellationToken cancellationToken)
    {
        var siblings = await plans.ListAsync(p => p.FiscalYear == plan.FiscalYear && p.PlanType == plan.PlanType, cancellationToken).ConfigureAwait(false);
        plan.VersionNumber = 1 + siblings.Select(p => p.VersionNumber).DefaultIfEmpty(0).Max();
        await plans.AddAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
