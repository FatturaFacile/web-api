// <copyright file="ListDuplicateCandidatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.MasterData;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Handles <see cref="ListDuplicateCandidatesQuery"/>.</summary>
/// <param name="candidates">The queue.</param>
/// <param name="partners">The partners.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListDuplicateCandidatesQueryHandler(
    IRepository<DuplicateCandidate> candidates,
    PartnerDirectory partners,
    IGridQuery gridQuery)
    : IRequestHandler<ListDuplicateCandidatesQuery, GridPagedResult<DuplicateCandidateDto>>
{
    private static readonly GridColumnMap<DuplicateCandidate> Columns = new GridColumnMap<DuplicateCandidate>()
        .Add("similarity_score_percentage", c => c.SimilarityScore)
        .Add("source", c => c.Source)
        .Add("resolution_action", c => c.ResolutionAction);

    /// <inheritdoc/>
    public Task<GridPagedResult<DuplicateCandidateDto>> Handle(ListDuplicateCandidatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<DuplicateCandidateDto>> HandleCoreAsync(ListDuplicateCandidatesQuery request, CancellationToken cancellationToken)
    {
        var query = candidates.Query();
        if (request.ResolutionAction is { } action)
        {
            query = query.Where(c => c.ResolutionAction == action);
        }

        if (request.Source is { } source)
        {
            query = query.Where(c => c.Source == source);
        }

        if (request.MinScore is { } score)
        {
            query = query.Where(c => c.SimilarityScore >= score);
        }

        if (request.PartnerId is { } partner)
        {
            query = query.Where(c => c.ExistingPartnerId == partner || c.OtherPartnerId == partner);
        }

        var ordered = query.OrderByDescending(c => c.SimilarityScore).ThenByDescending(c => c.Id);
        var grid = request.Grid with { ValuesColumn = null };
        var result = await gridQuery.ExecuteAsync(ordered, Columns, grid, q => q, cancellationToken).ConfigureAwait(false);
        var page = result.Page!;
        var items = await partners.CandidatesAsync(page.Items, cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<DuplicateCandidateDto>(items, page.Total, page.CurrentPage, page.PerPage);
    }
}
