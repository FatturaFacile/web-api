// <copyright file="ListRmaQueueQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.RmaEngine.Authorizations;
using FatturaFacile.Domain.RmaEngine;
using MediatR;

namespace FatturaFacile.Application.RmaEngine.Queue;

/// <summary>
/// Handles <see cref="ListRmaQueueQuery"/> (Laravel "GetRmaInspectionQueueQuery::handle").
/// </summary>
/// <param name="narrower">The filters of the queue.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="assembler">The assembler of the views.</param>
public sealed class ListRmaQueueQueryHandler(RmaQueueNarrower narrower, IGridQuery gridQuery, RmaAuthorizationAssembler assembler)
    : IRequestHandler<ListRmaQueueQuery, GridResult<RmaAuthorizationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RmaAuthorizationDto>> Handle(ListRmaQueueQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RmaAuthorizationDto>> HandleCoreAsync(ListRmaQueueQuery request, CancellationToken cancellationToken)
    {
        var source = await narrower.NarrowAsync(request.Filter, cancellationToken).ConfigureAwait(false);
        IQueryable<RmaAuthorization> ordered = request.Filter.OldestFirst
            ? source.OrderBy(r => r.RequestedAt).ThenBy(r => r.Id)
            : source.OrderByDescending(r => r.RequestedAt).ThenByDescending(r => r.RmaNumber).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, RmaQueueGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<RmaAuthorizationDto>(values);
        }

        var page = result.Page!;
        var built = await assembler.BuildAsync([.. page.Items], detailed: false, cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<RmaAuthorizationDto>([.. built], page.Total, page.CurrentPage, page.PerPage));
    }
}
