// <copyright file="ListDropshipmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Lists the dropshipments, newest first: the "status" and "sales_order_id" filters, then the grid protocol.
/// </summary>
/// <param name="dropships">The dropshipments.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListDropshipmentsQueryHandler(IRepository<PurchaseOrderDropship> dropships, IGridQuery gridQuery)
    : IRequestHandler<ListDropshipmentsQuery, GridResult<DropshipmentDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DropshipmentDto>> Handle(ListDropshipmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<PurchaseOrderDropship> Filter(IQueryable<PurchaseOrderDropship> query, ListDropshipmentsQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            query = query.Where(d => d.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.SalesOrderId))
        {
            var salesOrder = Guid.TryParse(request.SalesOrderId.Trim(), out var parsed) ? parsed : Guid.Empty;
            query = query.Where(d => d.SalesOrderId == salesOrder);
        }

        return query;
    }

    private async Task<GridResult<DropshipmentDto>> HandleCoreAsync(ListDropshipmentsQuery request, CancellationToken cancellationToken)
    {
        var ordered = Filter(dropships.Query(), request).OrderByDescending(d => d.CreatedAt).ThenBy(d => d.Id);
        var page = await gridQuery.ExecuteAsync(ordered, DropshipmentListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(d => DropshipmentPresenter.Map(d));
    }
}
