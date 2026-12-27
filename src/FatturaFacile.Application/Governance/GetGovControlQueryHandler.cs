// <copyright file="GetGovControlQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="GetGovControlQuery"/>.</summary>
/// <param name="rules">The control rules.</param>
public sealed class GetGovControlQueryHandler(GovernanceControls rules) : IRequestHandler<GetGovControlQuery, GovControlDto>
{
    /// <inheritdoc/>
    public Task<GovControlDto> Handle(GetGovControlQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovControlDto> HandleCoreAsync(GetGovControlQuery request, CancellationToken cancellationToken)
    {
        var control = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(control, withRisks: true, cancellationToken).ConfigureAwait(false);
    }
}
