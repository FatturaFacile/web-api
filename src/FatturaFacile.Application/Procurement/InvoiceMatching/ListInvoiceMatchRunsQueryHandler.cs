// <copyright file="ListInvoiceMatchRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Handles <see cref="ListInvoiceMatchRunsQuery"/>.
/// </summary>
/// <param name="runs">The matching runs.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="reader">The run reader.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListInvoiceMatchRunsQueryHandler(
    IRepository<InvoiceMatchingRun> runs,
    IRepository<PassiveInvoice> invoices,
    IRepository<PurchaseOrder> orders,
    InvoiceMatchReader reader,
    IGridQuery gridQuery)
    : IRequestHandler<ListInvoiceMatchRunsQuery, GridResult<InvoiceMatchRunDto>>
{
    /// <summary>
    /// The value of the queue filter that lists the blocked runs.
    /// </summary>
    public const string BlockedQueue = "blocked";

    /// <inheritdoc/>
    public Task<GridResult<InvoiceMatchRunDto>> Handle(ListInvoiceMatchRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private IQueryable<InvoiceMatchingRun> Filter(ListInvoiceMatchRunsQuery request)
    {
        var query = runs.Query().Where(r => r.IsCurrent);
        if (string.Equals(request.Queue, BlockedQueue, StringComparison.Ordinal))
        {
            var blocking = InvoiceMatchStatuses.Blocking;
            query = query.Where(r => blocking.Contains(r.Status));
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            query = query.Where(r => r.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.MatchType))
        {
            var type = request.MatchType.Trim();
            query = query.Where(r => r.MatchType == type);
        }

        if (!string.IsNullOrWhiteSpace(request.SupplierId))
        {
            var supplier = Guid.TryParse(request.SupplierId.Trim(), out var parsed) ? parsed : Guid.Empty;
            query = query.Where(r => r.SupplierId == supplier);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLowerInvariant();
            query = query.Where(r =>
                invoices.Query().Any(i => i.Id == r.PassiveInvoiceId && i.InvoiceNumber.ToLowerInvariant().Contains(term))
                || orders.Query().Any(o => o.Id == r.PurchaseOrderId && o.PoNumber != null && o.PoNumber.ToLowerInvariant().Contains(term)));
        }

        return query;
    }

    private async Task<GridResult<InvoiceMatchRunDto>> HandleCoreAsync(ListInvoiceMatchRunsQuery request, CancellationToken cancellationToken)
    {
        var ordered = Filter(request).OrderByDescending(r => r.EvaluatedAt).ThenBy(r => r.Id);
        var page = await gridQuery.ExecuteAsync(ordered, InvoiceMatchRunListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var presented = page.Page is { } rowsOfPage
            ? (await reader.PresentAsync(rowsOfPage.Items, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id)
            : [];
        return page.Map(r => presented[r.Id]);
    }
}
