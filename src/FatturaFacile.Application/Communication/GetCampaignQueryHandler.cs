// <copyright file="GetCampaignQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="GetCampaignQuery"/>.</summary>
/// <param name="rules">The campaign rules.</param>
public sealed class GetCampaignQueryHandler(CommunicationCampaigns rules) : IRequestHandler<GetCampaignQuery, CampaignDto>
{
    /// <inheritdoc/>
    public Task<CampaignDto> Handle(GetCampaignQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<CampaignDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken) =>
        rules.Present(await rules.RequireAsync(id, cancellationToken).ConfigureAwait(false));
}
