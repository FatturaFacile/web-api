// <copyright file="ListBillingRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// Handles <see cref="ListBillingRunsQuery"/>: the grid engine pages, sorts and filters the runs, newest first.
/// </summary>
/// <param name="runs">The billing runs.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="presenter">The billing run presenter.</param>
public sealed class ListBillingRunsQueryHandler(
    IRepository<BillingRun> runs,
    IGridQuery gridQuery,
    BillingRunPresenter presenter) : IRequestHandler<ListBillingRunsQuery, GridResult<BillingRunDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<BillingRunDto>> Handle(ListBillingRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BillingRunDto>> HandleCoreAsync(ListBillingRunsQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(runs.Query().OrderByDescending(r => r.CreatedAt), BillingRunGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<BillingRunDto>(values);
        }

        var page = result.Page!;
        var views = await presenter.PresentManyAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<BillingRunDto>([.. views], page.Total, page.CurrentPage, page.PerPage));
    }
}
