// <copyright file="ListCandidateApplicationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="ListCandidateApplicationsQuery"/>: the names are protected, so a search is matched after reading them.</summary>
/// <param name="applications">The candidate applications.</param>
/// <param name="loader">Shows the applications as cards.</param>
/// <param name="protector">The protector the personal data were stored with.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="clock">The clock.</param>
public sealed class ListCandidateApplicationsQueryHandler(
    IRepository<CandidateApplication> applications,
    CandidateLoader loader,
    ISecretProtector protector,
    IGridQuery gridQuery,
    TimeProvider clock) : IRequestHandler<ListCandidateApplicationsQuery, GridResult<CandidateCardDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CandidateCardDto>> Handle(ListCandidateApplicationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Matches(CandidateApplication application, string term, ISecretProtector protector)
    {
        if (application.Reference.Contains(term, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        var erased = application.AnonymizedAt is not null;
        return new[] { application.FirstName, application.LastName, application.Email }
            .Any(x => CandidateViews.Plain(x, erased, protector) is { } text && text.Contains(term, StringComparison.OrdinalIgnoreCase));
    }

    private async Task<GridResult<CandidateCardDto>> HandleCoreAsync(ListCandidateApplicationsQuery request, CancellationToken cancellationToken)
    {
        var query = applications.Query();
        if (request.JobOpeningId is { } opening)
        {
            query = query.Where(x => x.JobOpeningId == opening);
        }

        if (!string.IsNullOrEmpty(request.Stage))
        {
            var stage = request.Stage;
            query = query.Where(x => x.Stage == stage);
        }

        if (request.ConsentExpiringWithinDays is { } days)
        {
            var from = clock.GetUtcNow().UtcDateTime;
            var until = from.AddDays(Math.Max(0, days));
            query = query.Where(x => x.AnonymizedAt == null && x.PrivacyConsentExpiresAt != null && x.PrivacyConsentExpiresAt >= from && x.PrivacyConsentExpiresAt <= until);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            var ids = (await applications.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).Where(x => Matches(x, term, protector)).Select(x => x.Id).ToList();
            query = query.Where(x => ids.Contains(x.Id));
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id), RecruitingListing.Candidates, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(x => CandidateViews.CardOf(x, openingTitle: null, protector));
        }

        var cards = (await loader.CardsAsync([.. page.Items], cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => cards[x.Id]);
    }
}
