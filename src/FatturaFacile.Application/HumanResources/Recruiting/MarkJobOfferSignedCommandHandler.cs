// <copyright file="MarkJobOfferSignedCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="MarkJobOfferSignedCommand"/>: signing an offer that is signed already changes nothing.</summary>
/// <param name="offers">The offers.</param>
/// <param name="applications">The candidate applications.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MarkJobOfferSignedCommandHandler(IRepository<JobOffer> offers, IRepository<CandidateApplication> applications, TimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<MarkJobOfferSignedCommand, JobOfferDto>
{
    /// <inheritdoc/>
    public Task<JobOfferDto> Handle(MarkJobOfferSignedCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobOfferDto> HandleCoreAsync(MarkJobOfferSignedCommand request, CancellationToken cancellationToken)
    {
        var offer = await offers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RecruitingOpeningErrors.OfferNotFound();
        var application = await applications.GetByIdAsync(offer.ApplicationId, cancellationToken).ConfigureAwait(false) ?? throw RecruitingErrors.ApplicationNotFound();
        if (application.AnonymizedAt is not null)
        {
            throw RecruitingOpeningErrors.CandidateAnonymized();
        }

        if (string.Equals(offer.Status, OfferStatuses.SignedByCandidate, StringComparison.Ordinal))
        {
            return JobOfferViews.OfferOf(offer);
        }

        if (string.Equals(application.Stage, ApplicationStages.Rejected, StringComparison.Ordinal))
        {
            throw RecruitingOpeningErrors.OfferOfRejectedApplication();
        }

        if (!string.Equals(offer.Status, OfferStatuses.Draft, StringComparison.Ordinal) && !string.Equals(offer.Status, OfferStatuses.Sent, StringComparison.Ordinal))
        {
            throw RecruitingOpeningErrors.OfferNotSignable(offer.Status);
        }

        var now = clock.GetUtcNow().UtcDateTime;
        offer.Status = OfferStatuses.SignedByCandidate;
        offer.SignatureStatus = SignatureStatuses.SignedByCandidate;
        offer.SignedAt = request.SignedAt.Or(fallback: null) ?? now;
        offer.SentAt ??= now;
        offers.Update(offer);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return JobOfferViews.OfferOf(offer);
    }
}
