// <copyright file="ClearCampaignListCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="ClearCampaignListCommand"/>.</summary>
/// <param name="rules">The campaign rules.</param>
/// <param name="lists">The recipient lists.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ClearCampaignListCommandHandler(CommunicationCampaigns rules, CampaignLists lists, IUnitOfWork unitOfWork)
    : IRequestHandler<ClearCampaignListCommand, CampaignDto>
{
    /// <inheritdoc/>
    public Task<CampaignDto> Handle(ClearCampaignListCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<CampaignDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var campaign = await rules.RequireEditableAsync(id, cancellationToken).ConfigureAwait(false);
        await lists.ClearAsync(campaign.Id, cancellationToken).ConfigureAwait(false);
        campaign.AudienceSource = CampaignAudienceSources.Segment;

        // Without a recipient list nothing is left to send at the scheduled time.
        if (string.Equals(campaign.Status, CampaignStatuses.Scheduled, StringComparison.Ordinal))
        {
            campaign.Status = CampaignStatuses.Draft;
            campaign.ScheduledAt = null;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return rules.Present(campaign);
    }
}
