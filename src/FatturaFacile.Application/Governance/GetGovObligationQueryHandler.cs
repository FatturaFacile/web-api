// <copyright file="GetGovObligationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="GetGovObligationQuery"/>.</summary>
/// <param name="rules">The obligation rules.</param>
public sealed class GetGovObligationQueryHandler(GovernanceObligations rules) : IRequestHandler<GetGovObligationQuery, GovObligationDto>
{
    /// <inheritdoc/>
    public Task<GovObligationDto> Handle(GetGovObligationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovObligationDto> HandleCoreAsync(GetGovObligationQuery request, CancellationToken cancellationToken)
    {
        var obligation = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(obligation, cancellationToken).ConfigureAwait(false);
    }
}
