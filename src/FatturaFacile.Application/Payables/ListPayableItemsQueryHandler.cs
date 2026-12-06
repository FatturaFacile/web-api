// <copyright file="ListPayableItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Lists the supplier open items after synchronizing them with the received documents (Laravel "OpenItemService::paginate").
/// </summary>
/// <param name="items">The open items.</param>
/// <param name="reader">The item reader.</param>
/// <param name="synchronizer">The synchronization with the received documents.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListPayableItemsQueryHandler(
    IRepository<PayableOpenItem> items,
    PayableItemReader reader,
    PayableOpenItemSynchronizer synchronizer,
    ITenantCalendar calendar,
    IGridQuery gridQuery)
    : IRequestHandler<ListPayableItemsQuery, GridResult<PayableItemDto>>
{
    /// <inheritdoc />
    public Task<GridResult<PayableItemDto>> Handle(ListPayableItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PayableItemDto>> HandleCoreAsync(ListPayableItemsQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        await synchronizer.EnsureAsync(PayableInputs.Id(request.Filter.SupplierId), cancellationToken).ConfigureAwait(false);
        var query = PayableItemFilters.Apply(items.Query(), request.Filter);
        if (PayableItemFilters.SkontoOnly(request.Filter))
        {
            var eligible = await EligibleAsync(query, today, cancellationToken).ConfigureAwait(false);
            query = query.Where(i => eligible.Contains(i.Id));
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderBy(i => i.DueDate).ThenBy(i => i.DocumentNumber).ThenBy(i => i.Id),
            PayableItemListing.Columns,
            request.Grid,
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PayableItemDto>(values);
        }

        var page = result.Page!;
        var decorated = await reader.DecorateAsync(page.Items, today, cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<PayableItemDto>([.. decorated.Select(PayableItemPresenter.Map)], page.Total, page.CurrentPage, page.PerPage));
    }

    private async Task<List<Guid>> EligibleAsync(IQueryable<PayableOpenItem> query, DateOnly today, CancellationToken cancellationToken)
    {
        var ids = query.Select(i => i.Id);
        var candidates = await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        var rows = await reader.DecorateAsync(candidates, today, cancellationToken).ConfigureAwait(false);
        return [.. rows.Where(r => r.Skonto.Eligible).Select(r => r.Item.Id)];
    }
}
