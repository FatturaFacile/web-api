// <copyright file="BillingPlanAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Builds the representation of a billing plan with its items, earliest target date first (Laravel "BillingPlanResource").
/// </summary>
/// <param name="items">The billing plan item repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class BillingPlanAssembler(IRepository<BillingScheduleItem> items, IMapper mapper)
{
    /// <summary>
    /// Assembles a plan, reading its items.
    /// </summary>
    /// <param name="plan">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan with its items.</returns>
    public Task<BillingPlanDto> AssembleAsync(BillingSchedule plan, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return AssembleCoreAsync(plan, cancellationToken);
    }

    /// <summary>
    /// Assembles a plan from items already read.
    /// </summary>
    /// <param name="plan">The plan.</param>
    /// <param name="rows">The items of the plan.</param>
    /// <returns>The plan with its items.</returns>
    public BillingPlanDto Assemble(BillingSchedule plan, IEnumerable<BillingScheduleItem> rows)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(rows);
        return mapper.Map<BillingPlanDto>(plan) with
        {
            Items = [.. rows.OrderBy(r => r.TargetDate).ThenBy(r => r.Id).Select(mapper.Map<BillingPlanItemDto>)],
        };
    }

    private async Task<BillingPlanDto> AssembleCoreAsync(BillingSchedule plan, CancellationToken cancellationToken)
    {
        var rows = await items.ListAsync(i => i.BillingScheduleId == plan.Id, cancellationToken).ConfigureAwait(false);
        return Assemble(plan, rows);
    }
}
