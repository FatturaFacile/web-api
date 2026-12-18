// <copyright file="ListExpenseReportsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Handles <see cref="ListExpenseReportsQuery"/>.</summary>
/// <param name="book">The reports.</param>
/// <param name="access">The rights.</param>
/// <param name="reports">The report repository.</param>
/// <param name="gridQuery">The grid runner.</param>
public sealed class ListExpenseReportsQueryHandler(ExpenseReportBook book, ExpenseReportAccess access, IRepository<PrjExpenseReport> reports, IGridQuery gridQuery)
    : IRequestHandler<ListExpenseReportsQuery, GridResult<ExpenseReportDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ExpenseReportDto>> Handle(ListExpenseReportsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ExpenseReportDto>> HandleCoreAsync(ListExpenseReportsQuery request, CancellationToken cancellationToken)
    {
        var me = access.Me();
        var query = reports.Query();
        if (request.Mine || !await access.IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            query = query.Where(r => r.EmployeeUserId == me);
        }

        if (request.Status is { } status)
        {
            query = query.Where(r => r.Status == status);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(r => r.PeriodEnd).ThenByDescending(r => r.Id), ExpenseListing.Reports, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return GridResult.FromValues<ExpenseReportDto>(result.Values!);
        }

        var described = await book.DescribeManyAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<ExpenseReportDto>(described, page.Total, page.CurrentPage, page.PerPage));
    }
}
