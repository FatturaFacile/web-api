// <copyright file="ListPayrollRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ListPayrollRunsQuery"/>.</summary>
/// <param name="runs">The payroll runs.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="presenter">The presenter of the runs.</param>
public sealed class ListPayrollRunsQueryHandler(IRepository<PayrollRunRecord> runs, IGridQuery gridQuery, PayrollRunPresenter presenter)
    : IRequestHandler<ListPayrollRunsQuery, GridResult<PayrollRunDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PayrollRunDto>> Handle(ListPayrollRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PayrollRunDto>> HandleCoreAsync(ListPayrollRunsQuery request, CancellationToken cancellationToken)
    {
        var query = runs.Query();
        if (request.Year is { } year)
        {
            query = query.Where(r => r.Year == year);
        }

        var ordered = query.OrderByDescending(r => r.Year).ThenByDescending(r => r.Month).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, PayrollListing.Runs, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var presented = await presenter.PresentAsync([.. result.Page?.Items ?? []], detail: false, cancellationToken).ConfigureAwait(false);
        return result.Map(r => presented[r.Id]);
    }
}
