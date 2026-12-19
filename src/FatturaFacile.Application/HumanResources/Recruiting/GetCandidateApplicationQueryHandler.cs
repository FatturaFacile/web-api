// <copyright file="GetCandidateApplicationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="GetCandidateApplicationQuery"/>.</summary>
/// <param name="finder">Finds the application.</param>
/// <param name="loader">Shows the application.</param>
public sealed class GetCandidateApplicationQueryHandler(CandidateFinder finder, CandidateLoader loader) : IRequestHandler<GetCandidateApplicationQuery, CandidateApplicationDto>
{
    /// <inheritdoc/>
    public Task<CandidateApplicationDto> Handle(GetCandidateApplicationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CandidateApplicationDto> HandleCoreAsync(GetCandidateApplicationQuery request, CancellationToken cancellationToken) =>
        await loader.DetailAsync(await finder.FindAsync(request.Id, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
}
