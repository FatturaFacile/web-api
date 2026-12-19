// <copyright file="ListReportsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="ListReportsQuery"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="actors">The actors.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListReportsQueryHandler(IRepository<ExpenseReport> reports, ExpenseActors actors, ExpenseReportPresenter presenter, IGridQuery gridQuery)
    : IRequestHandler<ListReportsQuery, GridResult<ExpenseClaimDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ExpenseClaimDto>> Handle(ListReportsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ExpenseClaimDto>> HandleCoreAsync(ListReportsQuery request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var query = reports.Query();
        if (!viewer.IsManager)
        {
            var userId = viewer.UserId;
            query = query.Where(x => x.UserId == userId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(x => x.Status == status);
        }

        if (request.EmployeeId is { } employeeId)
        {
            query = query.Where(x => x.EmployeeId == employeeId || x.UserId == employeeId);
        }

        if (request.PeriodFrom is { } from)
        {
            query = query.Where(x => x.PeriodEnd >= from);
        }

        if (request.PeriodTo is { } to)
        {
            query = query.Where(x => x.PeriodStart <= to);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var text = request.Search;
            query = query.Where(x => x.ReportNumber.Contains(text) || (x.Title != null && x.Title.Contains(text)));
        }

        var ordered = query.OrderByDescending(x => x.PeriodStart).ThenByDescending(x => x.ReportNumber).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ExpenseListing.Reports, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var context = result.Page is { } page
            ? await presenter.LoadAsync(page.Items, viewer, cancellationToken).ConfigureAwait(false)
            : null;
        return context is null
            ? result.Map(row => ExpenseReportPresenter.Summary(row, new ExpenseReportListContext(viewer, new Dictionary<Guid, string>(), new Dictionary<Guid, (int, int)>())))
            : result.Map(row => ExpenseReportPresenter.Summary(row, context));
    }
}
