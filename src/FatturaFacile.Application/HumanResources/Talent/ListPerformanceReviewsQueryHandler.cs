// <copyright file="ListPerformanceReviewsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Handles <see cref="ListPerformanceReviewsQuery"/>.</summary>
/// <param name="reviews">The reviews.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListPerformanceReviewsQueryHandler(IRepository<PerformanceReview> reviews, IGridQuery gridQuery) : IRequestHandler<ListPerformanceReviewsQuery, GridResult<PerformanceReviewDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PerformanceReviewDto>> Handle(ListPerformanceReviewsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PerformanceReviewDto>> HandleCoreAsync(ListPerformanceReviewsQuery request, CancellationToken cancellationToken)
    {
        var query = reviews.Query().OrderByDescending(x => x.ReviewDate).ThenByDescending(x => x.Id);
        var result = await gridQuery.ExecuteAsync(query, TalentListing.Reviews, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(TalentViews.ReviewOf);
    }
}
