// <copyright file="ListProcurementOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Lists the purchase orders: the "status", "supplier_id", "search" and legacy "sort" filters, then the grid protocol.
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="loader">The loader of the supplier and lines.</param>
public sealed class ListProcurementOrdersQueryHandler(IRepository<PurchaseOrder> orders, IGridQuery gridQuery, PurchaseOrderLoader loader)
    : IRequestHandler<ListProcurementOrdersQuery, GridResult<PurchaseOrderDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PurchaseOrderDto>> Handle(ListProcurementOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "One translatable predicate over three nullable columns.")]
    private static IQueryable<PurchaseOrder> Filter(IQueryable<PurchaseOrder> query, ListProcurementOrdersQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            query = query.Where(o => o.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.SupplierId))
        {
            var supplier = Guid.TryParse(request.SupplierId.Trim(), out var parsed) ? parsed : Guid.Empty;
            query = query.Where(o => o.SupplierId == supplier);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLowerInvariant();
            query = query.Where(o =>
                (o.PoNumber != null && o.PoNumber.ToLowerInvariant().Contains(term, StringComparison.Ordinal))
                || o.OrderNumber.ToLowerInvariant().Contains(term, StringComparison.Ordinal)
                || (o.Notes != null && o.Notes.ToLowerInvariant().Contains(term, StringComparison.Ordinal)));
        }

        return query;
    }

    private static IOrderedQueryable<PurchaseOrder> Order(IQueryable<PurchaseOrder> query, string? sort)
    {
        var requested = string.IsNullOrWhiteSpace(sort) ? "-created_at" : sort.Trim();
        var descending = requested.StartsWith('-', StringComparison.Ordinal);
        return requested.TrimStart('-') switch
        {
            "po_number" => descending ? query.OrderByDescending(o => o.PoNumber) : query.OrderBy(o => o.PoNumber),
            "total_amount" => descending ? query.OrderByDescending(o => (double)o.TotalAmount) : query.OrderBy(o => (double)o.TotalAmount),
            "date" => descending ? query.OrderByDescending(o => o.Date) : query.OrderBy(o => o.Date),
            "expected_delivery_date" => descending ? query.OrderByDescending(o => o.ExpectedDeliveryDate) : query.OrderBy(o => o.ExpectedDeliveryDate),
            "created_at" => descending ? query.OrderByDescending(o => o.CreatedAt) : query.OrderBy(o => o.CreatedAt),
            _ => query.OrderByDescending(o => o.CreatedAt),
        };
    }

    private async Task<GridResult<PurchaseOrderDto>> HandleCoreAsync(ListProcurementOrdersQuery request, CancellationToken cancellationToken)
    {
        var ordered = Order(Filter(orders.Query(), request), request.Sort).ThenBy(o => o.Id);
        var page = await gridQuery.ExecuteAsync(ordered, ProcurementOrderListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return await loader.PresentPageAsync(page, cancellationToken).ConfigureAwait(false);
    }
}
