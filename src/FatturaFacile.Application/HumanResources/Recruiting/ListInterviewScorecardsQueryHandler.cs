// <copyright file="ListInterviewScorecardsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="ListInterviewScorecardsQuery"/>.</summary>
/// <param name="finder">Finds the application.</param>
/// <param name="scorecards">The interview scorecards.</param>
public sealed class ListInterviewScorecardsQueryHandler(CandidateFinder finder, IRepository<InterviewScorecard> scorecards)
    : IRequestHandler<ListInterviewScorecardsQuery, IReadOnlyList<InterviewScorecardDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<InterviewScorecardDto>> Handle(ListInterviewScorecardsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<InterviewScorecardDto>> HandleCoreAsync(ListInterviewScorecardsQuery request, CancellationToken cancellationToken)
    {
        var application = await finder.FindAsync(request.ApplicationId, cancellationToken).ConfigureAwait(false);
        return
        [
            .. (await scorecards.ListAsync(x => x.CandidateApplicationId == application.Id, cancellationToken).ConfigureAwait(false))
                .OrderBy(x => x.CreatedAt)
                .ThenBy(x => x.Id)
                .Select(ScorecardViews.ScorecardOf),
        ];
    }
}
