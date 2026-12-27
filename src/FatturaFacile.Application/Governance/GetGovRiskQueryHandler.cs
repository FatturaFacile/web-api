// <copyright file="GetGovRiskQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="GetGovRiskQuery"/>.</summary>
/// <param name="rules">The risk rules.</param>
public sealed class GetGovRiskQueryHandler(GovernanceRisks rules) : IRequestHandler<GetGovRiskQuery, GovRiskDto>
{
    /// <inheritdoc/>
    public Task<GovRiskDto> Handle(GetGovRiskQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovRiskDto> HandleCoreAsync(GetGovRiskQuery request, CancellationToken cancellationToken)
    {
        var risk = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(risk, withControls: true, cancellationToken).ConfigureAwait(false);
    }
}
