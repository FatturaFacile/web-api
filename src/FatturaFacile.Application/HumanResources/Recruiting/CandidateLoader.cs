// <copyright file="CandidateLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Loads what the views of candidate applications need besides the application itself.</summary>
/// <param name="openings">The job openings.</param>
/// <param name="events">The stage history.</param>
/// <param name="scorecards">The interview scorecards.</param>
/// <param name="offers">The job offers.</param>
/// <param name="protector">The protector the personal data were stored with.</param>
public sealed class CandidateLoader(
    IRepository<JobOpening> openings,
    IRepository<CandidateStageEvent> events,
    IRepository<InterviewScorecard> scorecards,
    IRepository<JobOffer> offers,
    ISecretProtector protector)
{
    /// <summary>Shows applications as cards with the title of their opening and their scorecard figures.</summary>
    /// <param name="applications">The applications.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cards, in the order of the applications.</returns>
    public Task<IReadOnlyList<CandidateCardDto>> CardsAsync(IReadOnlyCollection<CandidateApplication> applications, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(applications);
        return CardsCoreAsync(applications, cancellationToken);
    }

    /// <summary>Shows an application with its history, CV, consent and current offer.</summary>
    /// <param name="application">The application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<CandidateApplicationDto> DetailAsync(CandidateApplication application, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(application);
        return DetailCoreAsync(application, cancellationToken);
    }

    /// <summary>Gets the job offers of an application, latest first.</summary>
    /// <param name="applicationId">The application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The offers.</returns>
    public async Task<IReadOnlyList<JobOffer>> OffersAsync(Guid applicationId, CancellationToken cancellationToken) =>
        [
            .. (await offers.ListAsync(x => x.ApplicationId == applicationId, cancellationToken).ConfigureAwait(false))
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id),
        ];

    /// <summary>Gets the latest job offer of an application.</summary>
    /// <param name="applicationId">The application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The offer, or null.</returns>
    public async Task<JobOffer?> CurrentOfferAsync(Guid applicationId, CancellationToken cancellationToken) =>
        (await OffersAsync(applicationId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    private async Task<IReadOnlyList<CandidateCardDto>> CardsCoreAsync(IReadOnlyCollection<CandidateApplication> applications, CancellationToken cancellationToken)
    {
        if (applications.Count == 0)
        {
            return [];
        }

        var openingIds = applications.Select(x => x.JobOpeningId).Distinct().ToList();
        var ids = applications.Select(x => x.Id).ToList();
        var locale = RecruitingTexts.LocaleOf(CultureInfo.CurrentUICulture.Name);
        var titles = (await openings.ListAsync(x => openingIds.Contains(x.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(x => x.Id, x => JobOpeningTexts.Localized(x, locale).Texts.Title);
        var stats = (await scorecards.ListAsync(x => ids.Contains(x.CandidateApplicationId), cancellationToken).ConfigureAwait(false))
            .GroupBy(x => x.CandidateApplicationId)
            .ToDictionary(x => x.Key, x => (Count: x.Count(), Average: Math.Round(x.Average(card => card.OverallScore), 2, MidpointRounding.AwayFromZero)));
        return
        [
            .. applications.Select(x =>
            {
                var (count, average) = stats.GetValueOrDefault(x.Id);
                return CandidateViews.CardOf(x, titles.GetValueOrDefault(x.JobOpeningId), protector, count, count > 0 ? average : null);
            }),
        ];
    }

    private async Task<CandidateApplicationDto> DetailCoreAsync(CandidateApplication application, CancellationToken cancellationToken)
    {
        var card = (await CardsAsync([application], cancellationToken).ConfigureAwait(false))[0];
        var history = (await events.ListAsync(x => x.CandidateApplicationId == application.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .Select(x => new CandidateHistoryDto
            {
                Id = x.Id,
                FromStage = x.FromStage,
                ToStage = x.ToStage,
                ActorUserId = x.ActorUserId,
                Note = x.Note,
                CreatedAt = x.CreatedAt,
            })
            .ToList();
        var offer = await CurrentOfferAsync(application.Id, cancellationToken).ConfigureAwait(false);
        var erased = application.AnonymizedAt is not null;
        return new CandidateApplicationDto(card)
        {
            CoverLetter = CandidateViews.Plain(application.CoverLetter, erased, protector),
            Notes = CandidateViews.Plain(application.Notes, erased, protector),
            Locale = application.Locale,
            Cv = application.CvStorageKey is null
                ? null
                : new CandidateCvDto
                {
                    FileName = application.CvOriginalName ?? string.Empty,
                    MimeType = application.CvMimeType ?? string.Empty,
                    SizeBytes = application.CvSizeBytes ?? 0,
                    DownloadUrl = $"/hr/recruiting/applications/{application.Id}/cv",
                },
            Consent = new CandidateConsentDto
            {
                GivenAt = application.ConsentGivenAt,
                TextVersion = application.ConsentTextVersion,
                ExpiresAt = application.PrivacyConsentExpiresAt,
                ExtendedAt = application.ConsentExtendedAt,
            },
            Rejection = application.RejectionReasonCode is null
                ? null
                : new CandidateRejectionDto { ReasonCode = application.RejectionReasonCode, Note = CandidateViews.Plain(application.RejectionNote, erased, protector) },
            History = history,
            Offer = offer is null ? null : JobOfferViews.OfferOf(offer),
            HiredEmployeeId = application.HiredEmployeeId,
        };
    }
}
