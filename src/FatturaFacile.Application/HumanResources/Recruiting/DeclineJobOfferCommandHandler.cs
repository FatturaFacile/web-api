// <copyright file="DeclineJobOfferCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="DeclineJobOfferCommand"/>: declining an offer that was declined already changes nothing.</summary>
/// <param name="offers">The job offers.</param>
/// <param name="finder">Finds the application of the offer.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeclineJobOfferCommandHandler(IRepository<JobOffer> offers, CandidateFinder finder, TimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<DeclineJobOfferCommand, JobOfferDto>
{
    /// <inheritdoc/>
    public Task<JobOfferDto> Handle(DeclineJobOfferCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobOfferDto> HandleCoreAsync(DeclineJobOfferCommand request, CancellationToken cancellationToken)
    {
        var offer = await offers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RecruitingOpeningErrors.OfferNotFound();
        _ = await finder.FindEditableAsync(offer.ApplicationId, cancellationToken).ConfigureAwait(false);
        if (string.Equals(offer.Status, OfferStatuses.Declined, StringComparison.Ordinal))
        {
            return JobOfferViews.OfferOf(offer);
        }

        if (!string.Equals(offer.Status, OfferStatuses.Draft, StringComparison.Ordinal) && !string.Equals(offer.Status, OfferStatuses.Sent, StringComparison.Ordinal))
        {
            throw CandidateErrors.OfferNotDeclinable(offer.Status);
        }

        offer.Status = OfferStatuses.Declined;
        offer.SignatureStatus = SignatureStatuses.Declined;
        offer.DeclinedAt = clock.GetUtcNow().UtcDateTime;
        offer.DeclineNote = request.Note.Or(fallback: null);
        offers.Update(offer);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return JobOfferViews.OfferOf(offer);
    }
}
