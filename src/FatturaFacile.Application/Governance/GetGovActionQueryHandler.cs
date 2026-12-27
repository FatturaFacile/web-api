// <copyright file="GetGovActionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="GetGovActionQuery"/>.</summary>
/// <param name="rules">The action rules.</param>
public sealed class GetGovActionQueryHandler(GovernanceActions rules) : IRequestHandler<GetGovActionQuery, GovActionDto>
{
    /// <inheritdoc/>
    public Task<GovActionDto> Handle(GetGovActionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovActionDto> HandleCoreAsync(GetGovActionQuery request, CancellationToken cancellationToken)
    {
        var action = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(action, cancellationToken).ConfigureAwait(false);
    }
}
