// <copyright file="ListReceivableItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Lists the receivable items after synchronizing them with the invoices.
/// </summary>
/// <param name="items">The receivable item repository.</param>
/// <param name="sync">The item synchronization.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListReceivableItemsQueryHandler(
    IRepository<ReceivableOpenItem> items,
    ReceivablesSync sync,
    ITenantCalendar calendar,
    IGridQuery gridQuery)
    : IRequestHandler<ListReceivableItemsQuery, GridResult<ReceivableItemDto>>
{
    /// <inheritdoc />
    public Task<GridResult<ReceivableItemDto>> Handle(ListReceivableItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ReceivableItemDto>> HandleCoreAsync(ListReceivableItemsQuery request, CancellationToken cancellationToken)
    {

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        await sync.EnsureAsync(request.Filter.CustomerId, cancellationToken).ConfigureAwait(false);
        var query = ReceivableItemFilters.Apply(items.Query(), request.Filter, today);
        var result = await gridQuery.ExecuteAsync(
            query.OrderBy(i => i.DueDate).ThenBy(i => i.DocumentNumber).ThenBy(i => i.Id),
            ReceivableItemListing.Columns,
            request.Grid,
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        return result.Map(item => ReceivableProjection.ToDto(item, today, allocations: null));
    }
}
