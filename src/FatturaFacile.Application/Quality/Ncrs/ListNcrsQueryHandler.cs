// <copyright file="ListNcrsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Handles <see cref="ListNcrsQuery"/>.</summary>
/// <param name="book">The NCR book.</param>
/// <param name="records">The non-conformities.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListNcrsQueryHandler(NcrBook book, IRepository<QualityNonconformity> records, IGridQuery gridQuery) : IRequestHandler<ListNcrsQuery, GridResult<NcrDto>>
{
    /// <inheritdoc />
    public Task<GridResult<NcrDto>> Handle(ListNcrsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<NcrDto>> HandleCoreAsync(ListNcrsQuery request, CancellationToken cancellationToken)
    {
        var ordered = NcrListing.Filter(records.Query(), request)
            .OrderByDescending(x => x.DetectedAt)
            .ThenByDescending(x => x.Number);
        var page = await gridQuery.ExecuteAsync(ordered, NcrListing.Columns, request.Grid, items => items, cancellationToken).ConfigureAwait(false);
        return page.Map(book.Describe);
    }
}
