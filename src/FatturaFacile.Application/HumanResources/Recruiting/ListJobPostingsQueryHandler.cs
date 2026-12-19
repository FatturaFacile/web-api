// <copyright file="ListJobPostingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="ListJobPostingsQuery"/>.</summary>
/// <param name="postings">The postings.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListJobPostingsQueryHandler(IRepository<JobPosting> postings, IGridQuery gridQuery) : IRequestHandler<ListJobPostingsQuery, GridResult<JobPostingDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<JobPostingDto>> Handle(ListJobPostingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<JobPostingDto>> HandleCoreAsync(ListJobPostingsQuery request, CancellationToken cancellationToken)
    {
        var query = postings.Query().OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id);
        var result = await gridQuery.ExecuteAsync(query, RecruitingListing.Postings, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(RecruitingViews.PostingOf);
    }
}
