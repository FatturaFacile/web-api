// <copyright file="CreateCandidateOfferCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>
/// Handles <see cref="CreateCandidateOfferCommand"/>: one active offer per application, the application moves to the offer stage when the company uses it, and
/// sending records the offer as sent with a manual signature (no e-signature provider, no e-mail to the candidate).
/// </summary>
/// <param name="finder">Finds the application.</param>
/// <param name="applications">The candidate applications.</param>
/// <param name="offers">The job offers.</param>
/// <param name="openings">The job openings.</param>
/// <param name="stages">Moves the application.</param>
/// <param name="reader">Reads the recruiting settings.</param>
/// <param name="loader">Loads the offers of the application.</param>
/// <param name="protector">Reveals the personal data.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCandidateOfferCommandHandler(
    CandidateFinder finder,
    IRepository<CandidateApplication> applications,
    IRepository<JobOffer> offers,
    IRepository<JobOpening> openings,
    CandidateStages stages,
    RecruitingConfigurationReader reader,
    CandidateLoader loader,
    ISecretProtector protector,
    TimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateCandidateOfferCommand, JobOfferDto>
{
    private const string ManualProvider = "manual";
    private const decimal StandardWeeklyHours = 40m;
    private const int StandardProbationMonths = 3;

    private static readonly string[] ActiveStatuses = [OfferStatuses.Draft, OfferStatuses.Sent, OfferStatuses.SignedByCandidate];

    /// <inheritdoc/>
    public Task<JobOfferDto> Handle(CreateCandidateOfferCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobOfferDto> HandleCoreAsync(CreateCandidateOfferCommand request, CancellationToken cancellationToken)
    {
        var application = await finder.FindEditableAsync(request.ApplicationId, cancellationToken).ConfigureAwait(false);
        if ((await loader.OffersAsync(application.Id, cancellationToken).ConfigureAwait(false)).Any(x => ActiveStatuses.Contains(x.Status, StringComparer.Ordinal)))
        {
            throw CandidateErrors.OfferAlreadyExists();
        }

        var from = application.Stage;
        var moving = !string.Equals(from, ApplicationStages.OfferExtended, StringComparison.Ordinal);
        if (moving && !CandidateStageRules.CanMove(from, ApplicationStages.OfferExtended))
        {
            throw CandidateErrors.InvalidTransition(from, ApplicationStages.OfferExtended);
        }

        var opening = await openings.GetByIdAsync(application.JobOpeningId, cancellationToken).ConfigureAwait(false) ?? throw RecruitingOpeningErrors.OpeningNotFound();
        var now = clock.GetUtcNow().UtcDateTime;
        var offer = new JobOffer
        {
            ApplicationId = application.Id,
            ProposedSalary = Math.Round(request.ProposedSalary.Value!.Value, 2, MidpointRounding.AwayFromZero),
            Currency = request.Currency.Or(fallback: null) ?? (string.IsNullOrEmpty(opening.SalaryCurrency) ? "EUR" : opening.SalaryCurrency.ToUpperInvariant()),
            StartDate = request.StartDate.Value!.Value,
            EmploymentType = request.EmploymentType.Or(fallback: null) ?? opening.EmploymentType,
            ContractType = request.ContractType.Or(fallback: null) ?? "permanent",
            WeeklyHours = request.WeeklyHours.Or(fallback: null) ?? StandardWeeklyHours,
            ProbationMonths = request.ProbationMonths.Or(fallback: null) ?? StandardProbationMonths,
            ValidUntil = request.ValidUntil.Or(fallback: null),
            Status = OfferStatuses.Draft,
            SignatureStatus = SignatureStatuses.NotRequested,
            SignatureProvider = ManualProvider,
            Locale = application.Locale,
        };
        var name = $"{protector.Unprotect(application.FirstName)} {protector.Unprotect(application.LastName)}".Trim();
        offer.RenderedBody = JobOfferLetter.Render(offer, name, JobOpeningTexts.Localized(opening, application.Locale).Texts.Title ?? string.Empty);
        if (request.Send.Or(fallback: null) ?? true)
        {
            offer.Status = OfferStatuses.Sent;
            offer.SignatureStatus = SignatureStatuses.Pending;
            offer.SentAt = now;
        }

        await offers.AddAsync(offer, cancellationToken).ConfigureAwait(false);
        if (moving && RecruitingStageSwitches.IsEnabled((await reader.RowAsync(cancellationToken).ConfigureAwait(false))?.Pipeline, ApplicationStages.OfferExtended))
        {
            await stages.EnterAsync(application, ApplicationStages.OfferExtended, note: null, cancellationToken).ConfigureAwait(false);
            applications.Update(application);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return JobOfferViews.OfferOf(offer);
    }
}
