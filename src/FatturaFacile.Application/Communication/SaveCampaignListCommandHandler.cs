// <copyright file="SaveCampaignListCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="SaveCampaignListCommand"/>.</summary>
/// <param name="rules">The campaign rules.</param>
/// <param name="lists">The recipient lists.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCampaignListCommandHandler(CommunicationCampaigns rules, CampaignLists lists, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCampaignListCommand, CampaignListDto>
{
    /// <inheritdoc/>
    public Task<CampaignListDto> Handle(SaveCampaignListCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CampaignListDto> HandleCoreAsync(SaveCampaignListCommand request, CancellationToken cancellationToken)
    {
        var campaign = await rules.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(campaign.Channel, CommunicationChannelCodes.Email, StringComparison.Ordinal))
        {
            throw CommunicationErrors.ListEmailOnly();
        }

        var list = CampaignListParser.Parse(request.Input.Text!, request.Input.EmailColumn);
        if (list.Rows.Count == 0)
        {
            throw CommunicationErrors.ListInvalid();
        }

        await lists.ReplaceAsync(campaign.Id, list, cancellationToken).ConfigureAwait(false);
        campaign.AudienceSource = CampaignAudienceSources.List;
        campaign.SegmentId = null;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CampaignListDto.From(list);
    }
}
