// <copyright file="GetCandidateOfferQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="GetCandidateOfferQuery"/>.</summary>
/// <param name="finder">Finds the application.</param>
/// <param name="loader">Loads the offers.</param>
public sealed class GetCandidateOfferQueryHandler(CandidateFinder finder, CandidateLoader loader) : IRequestHandler<GetCandidateOfferQuery, JobOfferDto?>
{
    /// <inheritdoc/>
    public Task<JobOfferDto?> Handle(GetCandidateOfferQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobOfferDto?> HandleCoreAsync(GetCandidateOfferQuery request, CancellationToken cancellationToken)
    {
        var application = await finder.FindAsync(request.ApplicationId, cancellationToken).ConfigureAwait(false);
        var offer = await loader.CurrentOfferAsync(application.Id, cancellationToken).ConfigureAwait(false);
        return offer is null ? null : JobOfferViews.OfferOf(offer);
    }
}
