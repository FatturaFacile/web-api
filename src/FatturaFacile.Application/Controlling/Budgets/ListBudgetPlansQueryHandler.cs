// <copyright file="ListBudgetPlansQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Handles <see cref="ListBudgetPlansQuery"/>.</summary>
/// <param name="plans">The plans.</param>
/// <param name="lines">The lines.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBudgetPlansQueryHandler(
    IRepository<ControllingBudgetPlan> plans,
    IRepository<ControllingBudgetLine> lines,
    IGridQuery gridQuery,
    IQueryExecutor executor,
    IMapper mapper)
    : IRequestHandler<ListBudgetPlansQuery, GridResult<BudgetPlanDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<BudgetPlanDto>> Handle(ListBudgetPlansQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BudgetPlanDto>> HandleCoreAsync(ListBudgetPlansQuery request, CancellationToken cancellationToken)
    {
        var selection = plans.Query();
        if (request.FiscalYear is not null)
        {
            var year = int.Parse(request.FiscalYear, CultureInfo.InvariantCulture);
            selection = selection.Where(p => p.FiscalYear == year);
        }

        if (request.PlanType is not null)
        {
            selection = selection.Where(p => p.PlanType == request.PlanType);
        }

        if (request.Status is not null)
        {
            selection = selection.Where(p => p.Status == request.Status);
        }

        var ordered = selection.OrderByDescending(p => p.FiscalYear).ThenByDescending(p => p.VersionNumber).ThenByDescending(p => p.Id);
        var result = await gridQuery.ExecuteAsync(ordered, BudgetPlanListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var ids = result.Page?.Items.Select(p => p.Id).ToList() ?? [];
        var counted = await executor.ToListAsync(lines.Query().Where(l => ids.Contains(l.PlanId)).Select(l => l.PlanId), cancellationToken).ConfigureAwait(false);
        var counts = counted.GroupBy(id => id).ToDictionary(g => g.Key, g => g.Count());
        return result.Map(p => mapper.Map<BudgetPlanDto>(p) with { LinesCount = counts.GetValueOrDefault(p.Id) });
    }
}
