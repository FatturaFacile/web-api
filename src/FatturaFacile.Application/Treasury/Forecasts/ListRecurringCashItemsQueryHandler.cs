// <copyright file="ListRecurringCashItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Handles <see cref="ListRecurringCashItemsQuery"/>.
/// </summary>
/// <param name="items">The recurring items.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListRecurringCashItemsQueryHandler(IRepository<RecurringCashItem> items, IGridQuery gridQuery)
    : IRequestHandler<ListRecurringCashItemsQuery, GridResult<RecurringCashItemDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RecurringCashItemDto>> Handle(ListRecurringCashItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RecurringCashItemDto>> HandleCoreAsync(ListRecurringCashItemsQuery request, CancellationToken cancellationToken)
    {
        var source = items.Query().OrderBy(i => i.NextDate).ThenBy(i => i.Id);
        var result = await gridQuery.ExecuteAsync(source, ForecastGridColumns.RecurringItems, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<RecurringCashItemDto>(values);
        }

        var page = result.Page!;
        var rows = page.Items.Select(ForecastPresenter.Present).ToList();
        return GridResult.FromPage(new GridPagedResult<RecurringCashItemDto>(rows, page.Total, page.CurrentPage, page.PerPage));
    }
}
