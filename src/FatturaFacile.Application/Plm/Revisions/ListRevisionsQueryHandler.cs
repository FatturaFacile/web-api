// <copyright file="ListRevisionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Lists the revisions.</summary>
/// <param name="revisions">The revisions.</param>
/// <param name="reader">The reader.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListRevisionsQueryHandler(IRepository<ItemRevision> revisions, RevisionReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListRevisionsQuery, GridResult<RevisionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RevisionDto>> Handle(ListRevisionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RevisionDto>> HandleCoreAsync(ListRevisionsQuery request, CancellationToken cancellationToken)
    {
        var selection = revisions.Query();
        if (Guid.TryParse(request.MfgItemId, out var itemId))
        {
            selection = selection.Where(r => r.ItemId == itemId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            selection = selection.Where(r => r.Status == request.Status);
        }

        var ordered = selection.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, RevisionListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(_ => new RevisionDto());
        }

        var described = await reader.DescribeAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        var byId = described.ToDictionary(d => d.Id);
        return result.Map(r => byId[r.Id]);
    }
}
