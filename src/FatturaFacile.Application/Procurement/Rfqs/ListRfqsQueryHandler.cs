// <copyright file="ListRfqsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="ListRfqsQuery"/>.
/// </summary>
/// <param name="rfqs">The RFQ repository.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="assembler">The RFQ assembler.</param>
public sealed class ListRfqsQueryHandler(IRepository<Rfq> rfqs, IGridQuery gridQuery, RfqAssembler assembler)
    : IRequestHandler<ListRfqsQuery, GridResult<RfqDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RfqDto>> Handle(ListRfqsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<Rfq> Filter(IQueryable<Rfq> query, ListRfqsQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            query = query.Where(r => r.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.BuyerUserId))
        {
            var buyer = Guid.TryParse(request.BuyerUserId.Trim(), out var parsed) ? parsed : Guid.Empty;
            query = query.Where(r => r.BuyerUserId == buyer);
        }

        if (ProcurementInputs.LooseDay(request.DateFrom) is { } from)
        {
            query = query.Where(r => r.ResponseDeadline >= from);
        }

        if (ProcurementInputs.LooseDay(request.DateTo) is { } to)
        {
            query = query.Where(r => r.ResponseDeadline <= to);
        }

        return string.IsNullOrWhiteSpace(request.Search) ? query : Search(query, request.Search.Trim().ToLowerInvariant());
    }

    private static IQueryable<Rfq> Search(IQueryable<Rfq> query, string term) =>
        query.Where(r =>
            r.Title.ToLowerInvariant().Contains(term, StringComparison.Ordinal)
            || r.RfqNumber.ToLowerInvariant().Contains(term, StringComparison.Ordinal)
            || (r.Description != null && r.Description.ToLowerInvariant().Contains(term, StringComparison.Ordinal)));

    private async Task<GridResult<RfqDto>> HandleCoreAsync(ListRfqsQuery request, CancellationToken cancellationToken)
    {
        var ordered = Filter(rfqs.Query(), request).OrderByDescending(r => r.CreatedAt).ThenBy(r => r.Id);
        var page = await gridQuery.ExecuteAsync(ordered, RfqListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var items = page.Page?.Items ?? [];
        var dtos = items.Count == 0
            ? []
            : (await assembler.AssembleManyAsync(items, RfqInclude.Listing, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        return page.Map(r => dtos[r.Id]);
    }
}
