// <copyright file="ListBudgetSpendRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Handles <see cref="ListBudgetSpendRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBudgetSpendRulesQueryHandler(IRepository<BudgetSpendRule> rules, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListBudgetSpendRulesQuery, GridResult<BudgetSpendRuleDto>>
{
    private static readonly GridColumnMap<BudgetSpendRule> Columns = new GridColumnMap<BudgetSpendRule>()
        .Add("name", r => r.Name)
        .Add("priority", r => r.Priority);

    /// <inheritdoc/>
    public Task<GridResult<BudgetSpendRuleDto>> Handle(ListBudgetSpendRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BudgetSpendRuleDto>> HandleCoreAsync(ListBudgetSpendRulesQuery request, CancellationToken cancellationToken)
    {
        var ordered = rules.Query().OrderByDescending(r => r.Priority).ThenBy(r => r.Name).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<BudgetSpendRuleDto>);
    }
}
