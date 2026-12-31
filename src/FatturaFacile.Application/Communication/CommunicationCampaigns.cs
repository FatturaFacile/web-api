// <copyright file="CommunicationCampaigns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Communication;

/// <summary>The rules of campaigns.</summary>
/// <param name="campaigns">The campaigns.</param>
/// <param name="audience">The audience rules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CommunicationCampaigns(IRepository<CommunicationCampaign> campaigns, CampaignAudience audience, IMapper mapper)
{
    /// <summary>Tells whether a campaign has not started: it is a draft or scheduled.</summary>
    /// <param name="campaign">The campaign.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsOpen(CommunicationCampaign campaign)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        return string.Equals(campaign.Status, CampaignStatuses.Draft, StringComparison.Ordinal)
            || string.Equals(campaign.Status, CampaignStatuses.Scheduled, StringComparison.Ordinal);
    }

    /// <summary>Gets a tracked campaign.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The campaign.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The campaign does not exist.</exception>
    public async Task<CommunicationCampaign> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await campaigns.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return row is { IsDeleted: false } ? row : throw CommunicationErrors.CampaignNotFound();
    }

    /// <summary>Gets a tracked campaign that may still be changed or sent.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The campaign.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The campaign is locked.</exception>
    public async Task<CommunicationCampaign> RequireEditableAsync(Guid id, CancellationToken cancellationToken)
    {
        var campaign = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return IsOpen(campaign) ? campaign : throw CommunicationErrors.CampaignLocked();
    }

    /// <summary>Copies the sent members to a campaign.</summary>
    /// <param name="campaign">The campaign.</param>
    /// <param name="input">The validated members.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The segment does not exist.</exception>
    public Task ApplyAsync(CommunicationCampaign campaign, CampaignInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        ArgumentNullException.ThrowIfNull(input);
        return ApplyCoreAsync(campaign, input, cancellationToken);
    }

    /// <summary>Shows a campaign.</summary>
    /// <param name="campaign">The campaign.</param>
    /// <returns>The representation.</returns>
    public CampaignDto Present(CommunicationCampaign campaign) => mapper.Map<CampaignDto>(campaign);

    private async Task ApplyCoreAsync(CommunicationCampaign campaign, CampaignInput input, CancellationToken cancellationToken)
    {
        if (string.Equals(campaign.AudienceSource, CampaignAudienceSources.List, StringComparison.Ordinal))
        {
            if (input.SegmentId is not null)
            {
                throw CommunicationErrors.CampaignHasList();
            }

            if (input.HasChannel && !string.Equals(input.Channel, CommunicationChannelCodes.Email, StringComparison.Ordinal))
            {
                throw CommunicationErrors.ListEmailOnly();
            }
        }

        if (input.SegmentId is { } segment && !await audience.HasSegmentAsync(segment, cancellationToken).ConfigureAwait(false))
        {
            throw CommunicationErrors.SegmentNotFound();
        }

        campaign.Name = input.HasName ? input.Name! : campaign.Name;
        campaign.Channel = input.HasChannel ? input.Channel! : campaign.Channel;
        campaign.Purpose = input.HasPurpose ? input.Purpose! : campaign.Purpose;
        campaign.SegmentId = input.HasSegmentId ? input.SegmentId : campaign.SegmentId;
        campaign.Subject = input.HasSubject ? input.Subject : campaign.Subject;
        campaign.Body = input.HasBody ? input.Body! : campaign.Body;
    }
}
