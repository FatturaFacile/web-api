// <copyright file="GetCampaignListQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="GetCampaignListQuery"/>.</summary>
/// <param name="rules">The campaign rules.</param>
/// <param name="lists">The recipient lists.</param>
public sealed class GetCampaignListQueryHandler(CommunicationCampaigns rules, CampaignLists lists) : IRequestHandler<GetCampaignListQuery, CampaignListDto>
{
    /// <inheritdoc/>
    public Task<CampaignListDto> Handle(GetCampaignListQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<CampaignListDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var campaign = await rules.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return CampaignListDto.From(await lists.RequireAsync(campaign, cancellationToken).ConfigureAwait(false));
    }
}
