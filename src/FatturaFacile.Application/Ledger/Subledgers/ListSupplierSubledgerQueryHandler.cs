// <copyright file="ListSupplierSubledgerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Subledgers;

/// <summary>
/// Handles <see cref="ListSupplierSubledgerQuery"/> (Laravel "SubledgerController@supplierLedger").
/// </summary>
/// <param name="items">The supplier subledger repository.</param>
/// <param name="gridQuery">The grid pipeline.</param>
public sealed class ListSupplierSubledgerQueryHandler(IRepository<SupplierSubledgerItem> items, IGridQuery gridQuery)
    : IRequestHandler<ListSupplierSubledgerQuery, GridResult<SupplierSubledgerItemDto>>
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and group by.
    /// </summary>
    public static GridColumnMap<SupplierSubledgerItem> Columns { get; } = new GridColumnMap<SupplierSubledgerItem>()
        .Add("id", i => i.Id)
        .Add("supplier_id", i => i.SupplierId)
        .Add("journal_entry_id", i => i.JournalEntryId)
        .Add("posting_date", i => i.PostingDate)
        .Add("due_date", i => i.DueDate)
        .Add("original_amount", i => i.OriginalAmount)
        .Add("open_amount", i => i.OpenAmount)
        .Add("currency", i => i.Currency)
        .Add("status", i => i.Status)
        .Add("created_at", i => i.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<SupplierSubledgerItemDto>> Handle(ListSupplierSubledgerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static SupplierSubledgerItemDto ToDto(SupplierSubledgerItem item) => new(
        item.Id,
        item.TenantId,
        item.CompanyId,
        item.SupplierId,
        item.JournalEntryId,
        item.PostingDate,
        item.DueDate,
        SubledgerAmounts.Format(item.OriginalAmount),
        SubledgerAmounts.Format(item.OpenAmount),
        item.Currency,
        item.Status,
        item.CreatedAt,
        item.UpdatedAt);

    private async Task<GridResult<SupplierSubledgerItemDto>> HandleCoreAsync(ListSupplierSubledgerQuery request, CancellationToken cancellationToken)
    {
        var query = items.Query();
        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(i => i.SupplierId == supplierId);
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
