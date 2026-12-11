// <copyright file="ListBillingRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.BillingRuns;

/// <summary>
/// Handles <see cref="ListBillingRunsQuery"/> (Laravel "UsageBillingController::listBillingRuns").
/// </summary>
/// <param name="runs">The billing runs.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListBillingRunsQueryHandler(IRepository<SubscriptionBillingRun> runs, IGridQuery gridQuery)
    : IRequestHandler<ListBillingRunsQuery, GridResult<BillingRunDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<BillingRunDto>> Handle(ListBillingRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BillingRunDto>> HandleCoreAsync(ListBillingRunsQuery request, CancellationToken cancellationToken)
    {
        var source = runs.Query().OrderByDescending(r => r.CreatedAt).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(source, BillingRunGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<BillingRunDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<BillingRunDto>([.. page.Items.Select(BillingRunDto.From)], page.Total, page.CurrentPage, page.PerPage));
    }
}
