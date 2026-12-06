// <copyright file="ListOpenItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Lists the supplier open items after synchronizing them with the received documents (Laravel "OpenItemController::index").
/// </summary>
/// <param name="items">The open items.</param>
/// <param name="reader">The item reader.</param>
/// <param name="presenter">The open item presenter.</param>
/// <param name="synchronizer">The synchronization with the received documents.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListOpenItemsQueryHandler(
    IRepository<PayableOpenItem> items,
    PayableItemReader reader,
    OpenItemPresenter presenter,
    PayableOpenItemSynchronizer synchronizer,
    ITenantCalendar calendar,
    IGridQuery gridQuery)
    : IRequestHandler<ListOpenItemsQuery, GridResult<OpenItemDto>>
{
    /// <inheritdoc />
    public Task<GridResult<OpenItemDto>> Handle(ListOpenItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OpenItemDto>> HandleCoreAsync(ListOpenItemsQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var asOf = PayableInputs.Day(request.Filter.AsOf) ?? today;
        await synchronizer.EnsureAsync(PayableInputs.Id(request.Filter.SupplierId), cancellationToken).ConfigureAwait(false);
        var query = OpenItemFilters.Apply(items.Query(), request.Filter);
        if (OpenItemFilters.SkontoEligible(request.Filter))
        {
            var eligible = await EligibleAsync(query, asOf, cancellationToken).ConfigureAwait(false);
            query = query.Where(i => eligible.Contains(i.Id));
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderBy(i => i.DueDate).ThenBy(i => i.DocumentNumber).ThenBy(i => i.Id),
            OpenItemListing.Columns,
            request.Grid,
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<OpenItemDto>(values);
        }

        var page = result.Page!;
        var decorated = await reader.DecorateAsync(page.Items, asOf, cancellationToken).ConfigureAwait(false);
        var mapped = await presenter.MapAsync(decorated, today, cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<OpenItemDto>([.. mapped], page.Total, page.CurrentPage, page.PerPage));
    }

    private async Task<List<Guid>> EligibleAsync(IQueryable<PayableOpenItem> query, DateOnly asOf, CancellationToken cancellationToken)
    {
        var ids = query.Select(i => i.Id);
        var candidates = await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        var rows = await reader.DecorateAsync(candidates, asOf, cancellationToken).ConfigureAwait(false);
        return [.. rows.Where(r => r.Skonto.Eligible).Select(r => r.Item.Id)];
    }
}
