// <copyright file="ListReceivableCollectionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Collections;

/// <summary>Lists the collections.</summary>
/// <param name="collections">The collections.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListReceivableCollectionsQueryHandler(IRepository<ReceivableCollection> collections, IGridQuery gridQuery)
    : IRequestHandler<ListReceivableCollectionsQuery, GridResult<ReceivableCollectionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ReceivableCollectionDto>> Handle(ListReceivableCollectionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ReceivableCollectionDto>> HandleCoreAsync(ListReceivableCollectionsQuery request, CancellationToken cancellationToken)
    {
        var source = collections.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status;
            source = source.Where(c => c.Status == status);
        }

        if (request.CustomerId is { } customer)
        {
            source = source.Where(c => c.CustomerId == customer);
        }

        var ordered = source.OrderByDescending(c => c.DueDate).ThenByDescending(c => c.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ReceivableCollectionGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ReceivableCollectionDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(CollectionRules.Present).ToList();
        return GridResult.FromPage(new GridPagedResult<ReceivableCollectionDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
