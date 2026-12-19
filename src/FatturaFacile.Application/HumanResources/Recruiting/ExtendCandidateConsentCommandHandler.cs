// <copyright file="ExtendCandidateConsentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="ExtendCandidateConsentCommand"/>: a consent that ran out cannot be extended any more.</summary>
/// <param name="finder">Finds the application.</param>
/// <param name="applications">The candidate applications.</param>
/// <param name="loader">Shows the application.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExtendCandidateConsentCommandHandler(CandidateFinder finder, IRepository<CandidateApplication> applications, CandidateLoader loader, TimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<ExtendCandidateConsentCommand, CandidateApplicationDto>
{
    /// <inheritdoc/>
    public Task<CandidateApplicationDto> Handle(ExtendCandidateConsentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CandidateApplicationDto> HandleCoreAsync(ExtendCandidateConsentCommand request, CancellationToken cancellationToken)
    {
        var application = await finder.FindEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        if (application.PrivacyConsentExpiresAt is { } expires && expires <= now)
        {
            throw CandidateErrors.ConsentExpired();
        }

        var months = request.Months.Value!.Value;
        application.RetentionMonths = months;
        application.ConsentExtendedAt = now;
        application.PrivacyConsentExpiresAt = now.AddMonths(months);
        applications.Update(application);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await loader.DetailAsync(application, cancellationToken).ConfigureAwait(false);
    }
}
