// <copyright file="CampaignListMessages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;

namespace FatturaFacile.Application.Communication;

/// <summary>Writes the message of one recipient of a list campaign.</summary>
/// <param name="lists">The recipient lists.</param>
/// <param name="audience">The audience rules.</param>
/// <param name="clock">The clock.</param>
public sealed class CampaignListMessages(CampaignLists lists, CampaignAudience audience, TimeProvider clock)
{
    /// <summary>Writes a message.</summary>
    /// <param name="campaign">The campaign.</param>
    /// <param name="position">The position of the recipient, from zero.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The message.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no recipient at that position.</exception>
    public Task<CampaignMessageDto> WriteAsync(CommunicationCampaign campaign, int position, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        return WriteCoreAsync(campaign, position, cancellationToken);
    }

    private async Task<CampaignMessageDto> WriteCoreAsync(CommunicationCampaign campaign, int position, CancellationToken cancellationToken)
    {
        var content = await lists.RequireAsync(campaign, cancellationToken).ConfigureAwait(false);
        CampaignMessage.EnsurePlaceholders(campaign, content.Columns);
        var members = await audience.MembersAsync(campaign, cancellationToken).ConfigureAwait(false);
        if (position < 0 || position >= members.Count)
        {
            throw CommunicationErrors.ListRecipientNotFound();
        }

        var member = members[position];
        var (subject, body) = CampaignMessage.Render(campaign, member, clock.GetUtcNow().UtcDateTime);
        var empty = CommunicationText.Placeholders(campaign.Subject, campaign.Body)
            .Where(name => member.Fields!.TryGetValue(name, out var value) && value.Length == 0)
            .ToList();
        return new CampaignMessageDto(position, members.Count, member.Address ?? string.Empty, subject, body, member.SuppressionReason, empty);
    }
}
