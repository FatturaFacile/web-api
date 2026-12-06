// <copyright file="ListCustomerSubledgerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Subledgers;

/// <summary>
/// Handles <see cref="ListCustomerSubledgerQuery"/> (Laravel "SubledgerController@customerLedger").
/// </summary>
/// <param name="items">The customer subledger repository.</param>
/// <param name="gridQuery">The grid pipeline.</param>
public sealed class ListCustomerSubledgerQueryHandler(IRepository<CustomerSubledgerItem> items, IGridQuery gridQuery)
    : IRequestHandler<ListCustomerSubledgerQuery, GridResult<CustomerSubledgerItemDto>>
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and group by.
    /// </summary>
    public static GridColumnMap<CustomerSubledgerItem> Columns { get; } = new GridColumnMap<CustomerSubledgerItem>()
        .Add("id", i => i.Id)
        .Add("customer_id", i => i.CustomerId)
        .Add("journal_entry_id", i => i.JournalEntryId)
        .Add("posting_date", i => i.PostingDate)
        .Add("due_date", i => i.DueDate)
        .Add("original_amount", i => i.OriginalAmount)
        .Add("open_amount", i => i.OpenAmount)
        .Add("currency", i => i.Currency)
        .Add("status", i => i.Status)
        .Add("dunning_level", i => i.DunningLevel)
        .Add("last_dunning_date", i => i.LastDunningDate)
        .Add("created_at", i => i.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<CustomerSubledgerItemDto>> Handle(ListCustomerSubledgerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static CustomerSubledgerItemDto ToDto(CustomerSubledgerItem item) => new(
        item.Id,
        item.TenantId,
        item.CompanyId,
        item.CustomerId,
        item.JournalEntryId,
        item.PostingDate,
        item.DueDate,
        SubledgerAmounts.Format(item.OriginalAmount),
        SubledgerAmounts.Format(item.OpenAmount),
        item.Currency,
        item.Status,
        item.DunningLevel,
        item.LastDunningDate,
        item.CreatedAt,
        item.UpdatedAt);

    private async Task<GridResult<CustomerSubledgerItemDto>> HandleCoreAsync(ListCustomerSubledgerQuery request, CancellationToken cancellationToken)
    {
        var query = items.Query();
        if (request.CustomerId is { } customerId)
        {
            query = query.Where(i => i.CustomerId == customerId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(i => i.Status == status);
        }

        var page = await gridQuery.ExecuteAsync(query.OrderBy(i => i.DueDate), Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(ToDto);
    }
}
