// <copyright file="AnonymizeCandidateApplicationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>
/// Handles <see cref="AnonymizeCandidateApplicationCommand"/>: the identity, contact data, notes and CV are removed, the scorecard and history notes are cleared,
/// and an application that is anonymized already is returned as it is. The audit ledger entry and the domain event are not ported.
/// </summary>
/// <param name="finder">Finds the application.</param>
/// <param name="applications">The candidate applications.</param>
/// <param name="scorecards">The interview scorecards.</param>
/// <param name="events">The stage history.</param>
/// <param name="files">Stores the CV.</param>
/// <param name="loader">Shows the application.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AnonymizeCandidateApplicationCommandHandler(
    CandidateFinder finder,
    IRepository<CandidateApplication> applications,
    IRepository<InterviewScorecard> scorecards,
    IRepository<CandidateStageEvent> events,
    IHrDocumentFileStore files,
    CandidateLoader loader,
    TimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<AnonymizeCandidateApplicationCommand, CandidateApplicationDto>
{
    /// <summary>The first name left after the erasure.</summary>
    public const string AnonymizedFirstName = "Anonymized";

    /// <summary>The last name left after the erasure.</summary>
    public const string AnonymizedLastName = "Candidate";

    /// <inheritdoc/>
    public Task<CandidateApplicationDto> Handle(AnonymizeCandidateApplicationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CandidateApplicationDto> HandleCoreAsync(AnonymizeCandidateApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = await finder.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (application.AnonymizedAt is not null)
        {
            return await loader.DetailAsync(application, cancellationToken).ConfigureAwait(false);
        }

        if (application.HiredEmployeeId is not null || string.Equals(application.Stage, ApplicationStages.Hired, StringComparison.Ordinal))
        {
            throw CandidateErrors.AlreadyHired();
        }

        var storageKey = application.CvStorageKey;
        application.FirstName = AnonymizedFirstName;
        application.LastName = AnonymizedLastName;
        application.Email = null;
        application.Phone = null;
        application.CoverLetter = null;
        application.Notes = null;
        application.RejectionNote = null;
        application.CvStorageKey = null;
        application.CvOriginalName = null;
        application.CvMimeType = null;
        application.CvSizeBytes = null;
        application.CvParseStatus = CvParseStatuses.NotProvided;
        application.Skills = "[]";
        application.AnonymizedAt = clock.GetUtcNow().UtcDateTime;
        applications.Update(application);
        foreach (var scorecard in await scorecards.ListAsync(x => x.CandidateApplicationId == application.Id, cancellationToken).ConfigureAwait(false))
        {
            scorecard.Notes = null;
            scorecard.CriteriaScores = ScorecardViews.Serialize([.. ScorecardViews.Criteria(scorecard.CriteriaScores).Select(x => x with { Comment = null })]);
            scorecards.Update(scorecard);
        }

        foreach (var entry in await events.ListAsync(x => x.CandidateApplicationId == application.Id && x.Note != null, cancellationToken).ConfigureAwait(false))
        {
            entry.Note = null;
            events.Update(entry);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (storageKey is not null)
        {
            await files.DeleteAsync(storageKey).ConfigureAwait(false);
        }

        return await loader.DetailAsync(application, cancellationToken).ConfigureAwait(false);
    }
}
