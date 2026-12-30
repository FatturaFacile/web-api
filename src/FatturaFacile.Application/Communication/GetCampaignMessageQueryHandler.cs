// <copyright file="GetCampaignMessageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="GetCampaignMessageQuery"/>.</summary>
/// <param name="rules">The campaign rules.</param>
/// <param name="messages">Writes the messages of a list.</param>
public sealed class GetCampaignMessageQueryHandler(CommunicationCampaigns rules, CampaignListMessages messages)
    : IRequestHandler<GetCampaignMessageQuery, CampaignMessageDto>
{
    /// <inheritdoc/>
    public Task<CampaignMessageDto> Handle(GetCampaignMessageQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CampaignMessageDto> HandleCoreAsync(GetCampaignMessageQuery request, CancellationToken cancellationToken)
    {
        var campaign = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await messages.WriteAsync(campaign, request.Position, cancellationToken).ConfigureAwait(false);
    }
}
