// <copyright file="ListLedgerBudgetsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Handles <see cref="ListLedgerBudgetsQuery"/>: the budgets by name, the newest version first, without their lines.
/// </summary>
/// <param name="budgets">The budget repository.</param>
/// <param name="gridQuery">The grid pipeline.</param>
public sealed class ListLedgerBudgetsQueryHandler(IRepository<LedgerBudget> budgets, IGridQuery gridQuery)
    : IRequestHandler<ListLedgerBudgetsQuery, GridResult<LedgerBudgetDto>>
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and group by.
    /// </summary>
    public static GridColumnMap<LedgerBudget> Columns { get; } = new GridColumnMap<LedgerBudget>()
        .Add("id", b => b.Id)
        .Add("fiscal_year_id", b => b.FiscalYearId)
        .Add("name", b => b.Name)
        .Add("version", b => b.Version)
        .Add("status", b => b.Status)
        .Add("created_at", b => b.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<LedgerBudgetDto>> Handle(ListLedgerBudgetsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<LedgerBudgetDto>> HandleCoreAsync(ListLedgerBudgetsQuery request, CancellationToken cancellationToken)
    {
        var query = budgets.Query();
        if (request.FiscalYearId is { } yearId)
        {
            query = query.Where(b => b.FiscalYearId == yearId);
        }

        var page = await gridQuery.ExecuteAsync(query.OrderBy(b => b.Name).ThenByDescending(b => b.Version), Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(b => LedgerBudgetDto.From(b, lines: null));
    }
}
