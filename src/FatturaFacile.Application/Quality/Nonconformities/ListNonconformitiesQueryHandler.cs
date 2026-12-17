// <copyright file="ListNonconformitiesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Lists the non-conformities, newest detection first.</summary>
/// <param name="book">The non-conformities.</param>
/// <param name="records">The non-conformity records.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListNonconformitiesQueryHandler(NonconformityBook book, IRepository<QualityNonconformity> records, IGridQuery gridQuery) : IRequestHandler<ListNonconformitiesQuery, GridResult<NonconformityDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<NonconformityDto>> Handle(ListNonconformitiesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<NonconformityDto>> HandleCoreAsync(ListNonconformitiesQuery request, CancellationToken cancellationToken)
    {
        var today = await book.TodayAsync(cancellationToken).ConfigureAwait(false);
        var ordered = NonconformitySelection.Apply(records.Query(), request.Filters, today)
            .OrderByDescending(r => r.DetectedAt)
            .ThenByDescending(r => r.Number);
        var result = await gridQuery.ExecuteAsync(ordered, NonconformityListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(r => book.Describe(r, today));
    }
}
